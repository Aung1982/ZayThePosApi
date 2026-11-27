using System;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ExMPosApi
{
    [AttributeUsage(
        AttributeTargets.Method |
        AttributeTargets.Class)]
    public sealed class RequirePosTenantAttribute
        : ActionFilterAttribute
    {
        public override void OnActionExecuting(
            ActionExecutingContext context)
        {
            // Get verified session
            if (context.HttpContext.Items[
                    typeof(ApiSession)]
                is not ApiSession session)
            {
                context.Result =
                    new UnauthorizedObjectResult(new
                    {
                        std = 1,
                        message = "Invalid session."
                    });

                return;
            }

            // Get Database Name from Route
            if (!context.ActionArguments.TryGetValue(
                    "db", out var dbValue) ||
                dbValue is not string dbName)
            {
                context.Result =
                    new BadRequestObjectResult(new
                    {
                        std = 1,
                        message = "Database is required."
                    });

                return;
            }

            // Get RegKey from JSON Body
            if (!context.ActionArguments.TryGetValue(
                    "data", out var body) ||
                body is not JsonElement data ||
                data.ValueKind != JsonValueKind.Object ||
                !data.TryGetProperty(
                    "RegKey", out var regKeyValue) ||
                regKeyValue.ValueKind != JsonValueKind.String)
            {
                context.Result =
                    new BadRequestObjectResult(new
                    {
                        std = 1,
                        message = "RegKey is required."
                    });

                return;
            }
            string regKey =                regKeyValue.GetString() ?? "";
            // Validate Database + RegKey
            if (!GlobalClass.IsSessionTenant(session, dbName, regKey))
            {
                context.Result =new ObjectResult(new
                    {
                        std = 1,
                        message = "Customer access denied."
                    })
                    {
                        StatusCode = 403
                    };

                return;
            }

            base.OnActionExecuting(context);
        }
    }
}