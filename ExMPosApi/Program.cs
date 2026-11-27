using ExMPosApi;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi;
using System;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.RateLimiting;

const string PosCorsPolicy = "PosPublicCors";

var builder = WebApplication.CreateBuilder(args);
var policy = new PosSessionPolicy(builder.Configuration, builder.Environment);

builder.Services.AddSingleton(policy);
builder.Services.AddControllers(options =>
    options.Filters.Add<PosTenantFilter>()
);
builder.Services.AddSingleton<ApiSessionManager>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<ControlRegistry>();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    string schemeId = policy.PrivateTesting
        ? "PrivateTestKey"
        : "PosAccessKey";
    string header = policy.PrivateTesting
        ? "X-Zaythe-Test-Key"
        : ApiSessionManager.HeaderName;

    options.AddSecurityDefinition(
        schemeId,
        new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.ApiKey,
            Name = header,
            In = ParameterLocation.Header,
            Description = policy.PrivateTesting
                ? "Private testing key, never the SQL login password."
                : "Access key returned by Auth/Startup. Startup itself does not require a key."
        }
    );

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(schemeId, document)] = []
        }
    );
});

/*
 * The POS frontend can be hosted on a different domain, VPS or development
 * port. CORS therefore cannot depend on a hard-coded frontend origin.
 *
 * Authentication is enforced by the short-lived POS access key, not by CORS.
 * The frontend uses credentials: "omit", so AllowAnyOrigin is valid here and
 * must never be combined with AllowCredentials.
 */
builder.Services.AddCors(options =>
{
    options.AddPolicy(PosCorsPolicy, cors =>
    {
        cors
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

builder.Services.AddSingleton<FileContentService>();
builder.Services.AddSingleton<LegacyReportExport>();

// Shared process-level limit for login only, not sales/report traffic.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddFixedWindowLimiter("pos-login", limiter =>
    {
        limiter.PermitLimit = 60;
        limiter.Window = TimeSpan.FromMinutes(1);
        limiter.QueueLimit = 0;
        limiter.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        limiter.AutoReplenishment = true;
    });
});

var app = builder.Build();

GlobalClass.ConfigureRequestContext(
    app.Services.GetRequiredService<IHttpContextAccessor>()
);
_ = app.Services.GetRequiredService<FileContentService>();
_ = app.Services.GetRequiredService<ControlRegistry>();

if (app.Environment.IsDevelopment())
{
    // Local legacy compatibility testing (SessionOnlyTesting=false) must
    // never become a public bypass.
    app.Use(async (context, next) =>
    {
        if (!policy.SessionOnlyTesting &&
            (context.Connection.RemoteIpAddress == null ||
             !IPAddress.IsLoopback(context.Connection.RemoteIpAddress) ||
             context.Request.Headers.ContainsKey("X-Forwarded-For")))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        await next(context);
    });

    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "./v1/swagger.json",
            "ZayThe POS API V1"
        );
        options.RoutePrefix = "swagger";
    });

    app.MapGet(
            "/",
            () => Results.Redirect("swagger")
        )
        .ExcludeFromDescription();
}
else
{
    string key = app.Configuration["LegacyApi:TestAccessKey"] ?? "";
    if (policy.PrivateTesting && key.Length < 32)
    {
        throw new InvalidOperationException(
            "Private testing requires a random TestAccessKey " +
            "(at least 32 characters)."
        );
    }

    app.UseExceptionHandler(errorApp =>
        errorApp.Run(async context =>
        {
            context.Response.StatusCode =
                StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(
                new { message = "Server error." }
            );
        })
    );

    app.Use(async (context, next) =>
    {
        if (context.Request.Path.StartsWithSegments(
                "/swagger",
                StringComparison.OrdinalIgnoreCase
            ))
        {
            var remoteIp = context.Connection.RemoteIpAddress;
            bool directLoopback =
                remoteIp != null &&
                IPAddress.IsLoopback(remoteIp) &&
                !context.Request.Headers.ContainsKey("X-Forwarded-For");
            bool readOnly =
                HttpMethods.IsGet(context.Request.Method) ||
                HttpMethods.IsHead(context.Request.Method);

            if (!(policy.PublicSessions || policy.PrivateTesting) ||
                !policy.PrivateSwagger ||
                !directLoopback ||
                !readOnly)
            {
                context.Response.StatusCode =
                    StatusCodes.Status404NotFound;
                return;
            }

            await next(context);
            return;
        }

        if (context.Request.Path == "/health/live")
        {
            await next(context);
            return;
        }

        if (policy.PublicSessions)
        {
            // Public HTTPS endpoint, but not unrestricted access. The session
            // middleware below still validates protected API actions.
            if (!context.Request.Path.StartsWithSegments(
                    "/api",
                    StringComparison.OrdinalIgnoreCase
                ))
            {
                context.Response.StatusCode =
                    StatusCodes.Status404NotFound;
                return;
            }

            await next(context);
            return;
        }

        // Existing fixed-key private testing mode. Never active together with
        // public sessions.
        if (!policy.PrivateTesting)
        {
            context.Response.StatusCode =
                StatusCodes.Status503ServiceUnavailable;
            await context.Response.WriteAsJsonAsync(
                new { message = "API is not enabled." }
            );
            return;
        }

        // Legacy testing with a fixed key is accessible only through a direct
        // local connection / SSH tunnel.
        if (context.Connection.RemoteIpAddress == null ||
            !IPAddress.IsLoopback(context.Connection.RemoteIpAddress) ||
            context.Request.Headers.ContainsKey("X-Forwarded-For"))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        if (!context.Request.Headers.TryGetValue(
                "X-Zaythe-Test-Key",
                out var headers
            ) ||
            headers.Count != 1 ||
            !CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(key),
                Encoding.UTF8.GetBytes(headers[0] ?? "")
            ))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(
                new { message = "Unauthorized." }
            );
            return;
        }

        await next(context);
    });

    if ((policy.PublicSessions || policy.PrivateTesting) &&
        policy.PrivateSwagger)
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint(
                "./v1/swagger.json",
                "ZayThe POS API V1 - Private Swagger"
            );
            options.RoutePrefix = "swagger";
        });
    }

    app.MapGet(
            "/",
            () => Results.Ok(new { service = "ZayThePosApi" })
        )
        .ExcludeFromDescription();
}

app.UseWebSockets();
app.UseRouting();

/*
 * Named CORS must run before rate limiting, session validation and
 * authorization. It answers browser OPTIONS preflight requests without
 * requiring an access key. The real POST request is still validated normally.
 */
app.UseCors(PosCorsPolicy);

app.UseRateLimiter();
app.UseMiddleware<ApiSessionMiddleware>();
app.UseAuthorization();

app.MapGet(
        "/health/live",
        () => Results.Ok(new { status = "ok" })
    )
    .ExcludeFromDescription();

app.MapControllers();
app.Run();

//using ExMPosApi;
//using Microsoft.AspNetCore.Builder;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.RateLimiting;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using Microsoft.Extensions.Configuration;
//using System;
//using System.Net;
//using Microsoft.OpenApi;
//using System.Security.Cryptography;
//using System.Text;
//using System.Threading.RateLimiting;

//var builder = WebApplication.CreateBuilder(args);
//var policy = new PosSessionPolicy(builder.Configuration, builder.Environment);
//builder.Services.AddSingleton(policy);
//builder.Services.AddControllers(options => options.Filters.Add<PosTenantFilter>());
//builder.Services.AddSingleton<ApiSessionManager>();
//builder.Services.AddHttpContextAccessor();
//builder.Services.AddSingleton<ControlRegistry>();
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen(options =>
//{
//    string schemeId = policy.PrivateTesting ? "PrivateTestKey" : "PosAccessKey";
//    string header = policy.PrivateTesting ? "X-Zaythe-Test-Key" : ApiSessionManager.HeaderName;
//    options.AddSecurityDefinition(schemeId, new OpenApiSecurityScheme
//    {
//        Type = SecuritySchemeType.ApiKey,
//        Name = header,
//        In = ParameterLocation.Header,
//        Description = policy.PrivateTesting
//            ? "Private testing key, never the SQL login password."
//          : "Access key returned by Auth/Startup. Startup itself does not require a key."
//    });
//    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
//    {
//        [new OpenApiSecuritySchemeReference(schemeId, document)] = []
//    });
//});
//builder.Services.AddCors();
//builder.Services.AddSingleton<FileContentService>();
//builder.Services.AddSingleton<LegacyReportExport>();

//// Shared process-level limit for login only, not sales/report traffic.
//builder.Services.AddRateLimiter(options =>
//{
//    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
//    options.AddFixedWindowLimiter("pos-login", limiter =>
//    {
//        limiter.PermitLimit = 60;
//        limiter.Window = TimeSpan.FromMinutes(1);
//        limiter.QueueLimit = 0;
//        limiter.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
//        limiter.AutoReplenishment = true;
//    });
//});

//var app = builder.Build();
//GlobalClass.ConfigureRequestContext(app.Services.GetRequiredService<IHttpContextAccessor>());
//_ = app.Services.GetRequiredService<FileContentService>();
//_ = app.Services.GetRequiredService<ControlRegistry>();

//if (app.Environment.IsDevelopment())
//{
//    // Local legacy compatibility testing (SessionOnlyTesting=false) must never be a public bypass.
//    app.Use(async (context, next) =>
//    {
//        if (!policy.SessionOnlyTesting &&
//            (context.Connection.RemoteIpAddress == null || !IPAddress.IsLoopback(context.Connection.RemoteIpAddress) ||
//             context.Request.Headers.ContainsKey("X-Forwarded-For")))
//        {
//            context.Response.StatusCode = StatusCodes.Status403Forbidden;
//            return;
//        }
//        await next(context);
//    });
//    app.UseDeveloperExceptionPage();
//    app.UseSwagger();
//    app.UseSwaggerUI(options =>
//    {
//        options.SwaggerEndpoint("./v1/swagger.json", "ZayThe POS API V1");
//        options.RoutePrefix = "swagger";
//    });
//    app.MapGet("/", () => Results.Redirect("swagger")).ExcludeFromDescription();
//}
//else
//{
//    string key = app.Configuration["LegacyApi:TestAccessKey"] ?? "";
//    if (policy.PrivateTesting && key.Length < 32)
//        throw new InvalidOperationException("Private testing requires a random TestAccessKey (at least 32 characters).");

//    app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
//    {
//        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
//        await context.Response.WriteAsJsonAsync(new { message = "Server error." });
//    }));

//    app.Use(async (context, next) =>
//    {
//        if (context.Request.Path.StartsWithSegments("/swagger", StringComparison.OrdinalIgnoreCase))
//        {
//            var remoteIp = context.Connection.RemoteIpAddress;
//            bool directLoopback = remoteIp != null && IPAddress.IsLoopback(remoteIp)
//                && !context.Request.Headers.ContainsKey("X-Forwarded-For");
//            bool readOnly = HttpMethods.IsGet(context.Request.Method) || HttpMethods.IsHead(context.Request.Method);
//            if (!(policy.PublicSessions || policy.PrivateTesting) || !policy.PrivateSwagger || !directLoopback || !readOnly)
//            {
//                context.Response.StatusCode = StatusCodes.Status404NotFound;
//                return;
//            }
//            await next(context);
//            return;
//        }

//        if (context.Request.Path == "/health/live")
//        {
//            await next(context);
//            return;
//        }

//        if (policy.PublicSessions)
//        {
//            // Public HTTPS endpoint, but not unrestricted access. Middleware below is fail-closed.
//            if (!context.Request.Path.StartsWithSegments("/api", StringComparison.OrdinalIgnoreCase))
//            {
//                context.Response.StatusCode = StatusCodes.Status404NotFound;
//                return;
//            }
//            await next(context);
//            return;
//        }

//        // Existing fixed-key private testing mode. Never active together with public sessions.
//        if (!policy.PrivateTesting)
//        {
//            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
//            await context.Response.WriteAsJsonAsync(new { message = "API is not enabled." });
//            return;
//        }
//        // Legacy testing with a fixed key is accessible only through a direct local connection / SSH tunnel.
//        if (context.Connection.RemoteIpAddress == null || !IPAddress.IsLoopback(context.Connection.RemoteIpAddress) ||
//            context.Request.Headers.ContainsKey("X-Forwarded-For"))
//        {
//            context.Response.StatusCode = StatusCodes.Status403Forbidden;
//            return;
//        }
//        if (!context.Request.Headers.TryGetValue("X-Zaythe-Test-Key", out var headers) || headers.Count != 1 ||
//            !CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(key), Encoding.UTF8.GetBytes(headers[0] ?? "")))
//        {
//            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
//            await context.Response.WriteAsJsonAsync(new { message = "Unauthorized." });
//            return;
//        }
//        await next(context);
//    });

//    if ((policy.PublicSessions || policy.PrivateTesting) && policy.PrivateSwagger)
//    {
//        app.UseSwagger();
//        app.UseSwaggerUI(options =>
//        {
//            options.SwaggerEndpoint("./v1/swagger.json", "ZayThe POS API V1 - Private Swagger");
//            options.RoutePrefix = "swagger";
//        });
//    }
//    app.MapGet("/", () => Results.Ok(new { service = "ZayThePosApi" })).ExcludeFromDescription();
//}

//app.UseWebSockets();
//app.UseRouting();
//app.UseCors();
//app.UseRateLimiter();
//app.UseMiddleware<ApiSessionMiddleware>();
//app.UseAuthorization();
//app.MapGet("/health/live", () => Results.Ok(new { status = "ok" })).ExcludeFromDescription();
//app.MapControllers();
//app.Run();
