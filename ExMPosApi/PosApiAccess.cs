using Microsoft.AspNetCore.Mvc.Controllers;
using System;
using System.Text.RegularExpressions;
using System.Threading;

namespace ExMPosApi
{
    internal enum PosApiKind { Blocked, Login, Session, LegacyRead, JsonRead, Business, SplashJsonRead }

    internal static class PosApiAccess
    {
        // Existing legacy fixed SELECTs concatenate rKey. Only these reviewed
        // actions are allowed, with EXACT tenant comparison and a strict safe
        // identifier format. This is not a general SQL sanitizer.
        public static bool IsSafeRegKey(string? value) =>
            value != null && Regex.IsMatch(value, @"\A[A-Za-z0-9_-]{1,128}\z");

        public static PosApiKind Classify(    ControllerActionDescriptor? action,    bool fullBusinessApis = false)
        //public static PosApiKind Classify(ControllerActionDescriptor? action, bool fullBusinessApis = false)
        {
            if (action == null) return PosApiKind.Blocked;
            var kind = (action.ControllerName, action.ActionName) switch
            {
                //("Auth", "Login") => PosApiKind.Login,
                ("Auth", "Startup") => PosApiKind.Login,
                ("Auth", "GetSession") => PosApiKind.Session,
                ("Auth", "Logout") => PosApiKind.Session,
                ("Auth", "GetStores") => PosApiKind.Session,
                ("Global", "getAppSetting") => PosApiKind.LegacyRead,
                ("Global", "getAppSettingV6") => PosApiKind.LegacyRead,
                ("Global", "getAppSettingV72") => PosApiKind.LegacyRead,
                ("Global", "getAppSettingPro") => PosApiKind.LegacyRead,
                ("Global", "loadNitification") => PosApiKind.LegacyRead,
                ("Global", "get_AboutTitle") => PosApiKind.LegacyRead,
                ("Global", "get_AboutTitleOut") => PosApiKind.LegacyRead,
                ("SpleshData", "getStore") => PosApiKind.LegacyRead,
                ("SpleshData", "getServices") => PosApiKind.LegacyRead,
                ("SpleshData", "getCatg") => PosApiKind.LegacyRead,
                ("SpleshData", "getCurrency") => PosApiKind.LegacyRead,
                ("SpleshData", "getUnit") => PosApiKind.LegacyRead,
                ("SpleshData", "getUnit_v58") => PosApiKind.LegacyRead,
                ("SpleshData", "getCounter") => PosApiKind.LegacyRead,
                ("SpleshData", "getPump") => PosApiKind.LegacyRead,
                ("SpleshData", "getSPName") => PosApiKind.LegacyRead,
                ("Setting", "GetLoadExpTitle") => PosApiKind.JsonRead,
                ("Setting", "GetLogTitle") => PosApiKind.JsonRead,
                ("Updated", "get_AboutTitle") => PosApiKind.JsonRead,
                ("Updated", "get_AboutTitleOut") => PosApiKind.JsonRead,
                ("Updated", "Get_SpleshData_Json") => PosApiKind.SplashJsonRead,
                _ => PosApiKind.Blocked
            };
            // Full compatibility mode is restricted to the original POS controllers.
            if (fullBusinessApis && kind == PosApiKind.Blocked && action.ControllerName is
                ("Global" or "SpleshData" or "Shop" or "Setting" or "Sale" or "Purchase" or
                 "Return" or "InOut" or "Report" or "RptData" or "Updated"))
                return PosApiKind.Business;
            // Refuse an overload/new signature even if its action name matches.
            if (kind == PosApiKind.LegacyRead)
            {
                var args = action.MethodInfo.GetParameters();
                if (args.Length != 4 || args[0].Name != "SrvName" || args[1].Name != "SrvPwd" ||
                    args[2].Name != "dbName" || args[3].Name != "rkey" ||
                    Array.Exists(args, x => x.ParameterType != typeof(string))) return PosApiKind.Blocked;
            }
            if (kind == PosApiKind.JsonRead)
            {
                var args = action.MethodInfo.GetParameters();
                if (args.Length != 2 || args[0].Name != "db" || args[0].ParameterType != typeof(string) ||
                    args[1].Name != "data" || args[1].ParameterType != typeof(System.Text.Json.JsonElement))
                    return PosApiKind.Blocked;
            }
            if (kind == PosApiKind.SplashJsonRead)
            {
                var args = action.MethodInfo.GetParameters();
                if (args.Length != 3 ||
                    args[0].Name != "db" ||
                    args[0].ParameterType != typeof(string) ||
                    args[1].Name != "rkey" ||
                    args[1].ParameterType != typeof(string) ||
                    args[2].ParameterType != typeof(CancellationToken))
                {
                    return PosApiKind.Blocked;
                }
            }
            return kind;
        }
    }
}
