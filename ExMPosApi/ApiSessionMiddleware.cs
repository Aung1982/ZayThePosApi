using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace ExMPosApi
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public sealed class RequirePosSessionAttribute : Attribute { }

    public sealed class ApiSessionMiddleware
    {
        private readonly RequestDelegate _next;
        public ApiSessionMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext context, ApiSessionManager sessions, PosSessionPolicy policy)
        {
            System.Diagnostics.Debug.WriteLine($"{GetType().Name} | {context.TraceIdentifier} | {context.Request.Method} {context.Request.Path}");
            System.Diagnostics.Debug.WriteLine($"{GetType().Name} | {context.TraceIdentifier} | {context.Request.Method} {context.Request.Path}");
            if (HttpMethods.IsOptions(context.Request.Method))
            {
                await _next(context);
                return;
            }
            var endpoint = context.GetEndpoint();
            var action = endpoint?.Metadata.GetMetadata<ControllerActionDescriptor>();
            bool isApi = action != null || context.Request.Path.StartsWithSegments("/api", StringComparison.OrdinalIgnoreCase);
            bool restricted = policy.RestrictApi && isApi;
            
            var kind = PosApiAccess.Classify(action, policy.FullBusinessApis);

            if (restricted && kind == PosApiKind.Login && HttpMethods.IsPost(context.Request.Method))
            {
                await _next(context);
                return;
            }

            bool requiresSession = restricted || endpoint?.Metadata.GetMetadata<RequirePosSessionAttribute>() != null;
            if (!requiresSession)
            {
                await _next(context);
                return;
            }

            context.Response.Headers["Cache-Control"] = "no-store";
            if (!context.Request.Headers.TryGetValue(ApiSessionManager.HeaderName, out var values) ||
                values.Count != 1 || !sessions.TryGetSession(values[0], out var session) || session == null)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new { std = 1, message = "Invalid or expired session." });
                return;
            }

            //if (restricted && (kind == PosApiKind.Blocked || kind == PosApiKind.Login ||
            //    (kind == PosApiKind.LegacyRead && !HttpMethods.IsGet(context.Request.Method)) ||
            //    (kind == PosApiKind.JsonRead && !HttpMethods.IsPost(context.Request.Method))))
            //{
            //    context.Response.StatusCode = StatusCodes.Status403Forbidden;
            //    await context.Response.WriteAsJsonAsync(new { std = 1, message = "API not enabled for session access." });
            //    return;
            //}
            if (restricted && (
    kind == PosApiKind.Blocked ||
    kind == PosApiKind.Login ||
    (kind == PosApiKind.LegacyRead &&
        !HttpMethods.IsGet(context.Request.Method)) ||
    (kind == PosApiKind.JsonRead &&
        !HttpMethods.IsPost(context.Request.Method)) ||
    (kind == PosApiKind.SplashJsonRead &&
        !HttpMethods.IsGet(context.Request.Method))))
            {
                context.Response.StatusCode =
                    StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(new
                {
                    std = 1,
                    message = "API not enabled for session access."
                });

                return;
            }
            if (policy.PublicSessions && !policy.IsPilotAllowed(session.RegKey, session.UserId))
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(new { std = 1, message = "Account not enabled for public access." });
                return;
            }

            context.Items[typeof(ApiSession)] = session;
            await _next(context);
        }
    }
}
