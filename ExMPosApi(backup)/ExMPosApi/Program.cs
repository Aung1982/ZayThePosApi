using ExMPosApi;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register CORS services
builder.Services.AddCors();
// Existing service
builder.Services.AddSingleton<FileContentService>();
var app = builder.Build();
//New
// Local debugging အတွက် ယာယီထည့်ပါ။
// Published server မှာ ဒီလို အမြဲမဖွင့်ထားပါနှင့်။
app.UseDeveloperExceptionPage();
// Preserve existing startup initialization
using (var scope = app.Services.CreateScope())
{
    var fileService =
        scope.ServiceProvider.GetRequiredService<FileContentService>();
}
// Swagger
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("./v1/swagger.json","ZayThe POS API V1"
    );
    options.RoutePrefix = "swagger";
});

//End New

app.UseWebSockets();
app.UseRouting();
app.UseCors();
app.UseAuthorization();
// Browser မှာ base URL ဖွင့်ရင် Swagger သို့သွားမယ်
// "/" route ရှိပြီးသားဆို ဒီ line ကို မထည့်ပါနှင့်။
app.MapGet("/", () => Results.Redirect("swagger"))   .ExcludeFromDescription();
app.MapControllers();
app.Run();

