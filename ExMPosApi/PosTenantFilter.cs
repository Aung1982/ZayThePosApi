using System;
using System.Data;
using System.Text.Json;
using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ExMPosApi
{
    // Global action filter runs AFTER model binding; validates the exact values
    // that existing methods will receive, without changing their signatures.
    public sealed class PosTenantFilter : IActionFilter
    {
        private readonly PosSessionPolicy _policy;
        public PosTenantFilter(PosSessionPolicy policy) => _policy = policy;
        public void OnActionExecuting(ActionExecutingContext context)
        {
            //System.Diagnostics.Debug.WriteLine($"{GetType().Name} | {context.TraceIdentifier} | {context.Request.Method} {context.Request.Path}");
            if (!_policy.RestrictApi) return;
            var action = context.ActionDescriptor as ControllerActionDescriptor;
            var kind = PosApiAccess.Classify(action, _policy.FullBusinessApis);
            if (kind != PosApiKind.LegacyRead && kind != PosApiKind.JsonRead && kind != PosApiKind.Business) return;
            if (context.HttpContext.Items[typeof(ApiSession)] is not ApiSession session)
            {
                context.Result = new UnauthorizedObjectResult(new { std = 1, message = "Invalid or expired session." });
                return;
            }
            if (!PosApiAccess.IsSafeRegKey(session.RegKey))
            {
                Deny(context);
                return;
            }
            if (kind == PosApiKind.Business)
            {
                // Keep the old TestApi URL and JSON shape, without listing other databases.
                if (action?.ControllerName == "SpleshData" && action.ActionName == "TestApi")
                {
                    var table = new DataTable();
                    table.Columns.Add("name", typeof(string));
                    table.Rows.Add(session.DbName);
                    context.Result = new OkObjectResult(GlobalClass.DataTableToJSONWithJSONNet(table));
                    return;
                }       

                if (!ValidateBusinessArguments(context, session)) Deny(context);
                return;
            }
            if (kind == PosApiKind.JsonRead)
            {
                // Preserve the original, case-sensitive JSON field RegKey.
                new RequirePosTenantAttribute().OnActionExecuting(context);
                return;
            }
            if (!context.ActionArguments.TryGetValue("dbName", out var db) || db is not string encodedDb ||
                !context.ActionArguments.TryGetValue("rkey", out var rkey) || rkey is not string regKey ||
                !PosApiAccess.IsSafeRegKey(regKey) || encodedDb.Length > 256)
            {
                Deny(context);
                return;
            }
            string decodedDb = GlobalClass.UnHideKey(encodedDb).Replace("£", "/");
            if (!GlobalClass.IsSessionTenant(session, decodedDb, regKey)) Deny(context);
        }
        // Match the bound route/query arguments and top-level JSON/model values.
        // Raw SQL strings are deliberately not parsed or changed. Shared SQL login does not isolate SQL statements across databases.
        private static bool ValidateBusinessArguments(ActionExecutingContext context, ApiSession session)
        {
            bool foundDb = false;
            foreach (var argument in context.ActionArguments)
            {
                if (IsDbName(argument.Key) || IsRegKey(argument.Key))
                {
                    if (!ValidateField(argument.Key, argument.Value as string, session, ref foundDb)) return false;
                }
                else if (argument.Value is JsonElement json)
                {
                    if (json.ValueKind != JsonValueKind.Object) return false;
                    foreach (var property in json.EnumerateObject())
                    {
                        if (!IsDbName(property.Name) && !IsRegKey(property.Name)) continue;
                        if (property.Value.ValueKind != JsonValueKind.String ||
                            !ValidateField(property.Name, property.Value.GetString(), session, ref foundDb)) return false;
                    }
                }
                else if (argument.Key == "req" && argument.Value != null)
                {
                    // Both existing chk_Rtn_qty_std request models carry encoded DbName and rKey.
                    foreach (var property in argument.Value.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
                    {
                        if (!IsDbName(property.Name) && !IsRegKey(property.Name)) continue;
                        if (!ValidateField(property.Name, property.GetValue(argument.Value) as string, session, ref foundDb)) return false;
                    }
                }
            }
            // Some legacy raw SQL requests do not carry a separate rKey; keep their original contract.
            // Every request must still identify the session database.
            return foundDb;
        }

        private static bool IsDbName(string name) =>
            name.Equals("db", StringComparison.OrdinalIgnoreCase) || name.Equals("dbName", StringComparison.OrdinalIgnoreCase);
        private static bool IsRegKey(string name) =>
            name.Equals("rkey", StringComparison.OrdinalIgnoreCase) || name.Equals("regkey", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("_regKey", StringComparison.OrdinalIgnoreCase);

        private static bool ValidateField(string name, string? value, ApiSession session, ref bool foundDb)
        {
            if (string.IsNullOrWhiteSpace(value)) return false;
            if (IsRegKey(name))
                return PosApiAccess.IsSafeRegKey(value) && string.Equals(value, session.RegKey, StringComparison.Ordinal);
            if (value.Length > 256) return false;
            // db is plain; the existing dbName/DbName parameters are encoded.
            string db = name.Equals("dbName", StringComparison.OrdinalIgnoreCase)
                ? GlobalClass.UnHideKey(value).Replace("£", "/") : value;
            if (!GlobalClass.IsSessionTenant(session, db, session.RegKey)) return false;
            foundDb = true;
            return true;
        }

        public void OnActionExecuted(ActionExecutedContext context) { }
        private static void Deny(ActionExecutingContext context) =>
            context.Result = new ObjectResult(new { std = 1, message = "Customer access denied." }) { StatusCode = 403 };
    }
}
