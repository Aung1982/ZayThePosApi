using System;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ExMPosApi
{
    // Optional registry verification at public login.
    public sealed record RegisteredTenant(string RegKey, string DbName);

    public sealed class ControlRegistry
    {
        public bool Enabled { get; }

        private readonly string _connectionString;
        private readonly Uri? _expectedHost;

        public ControlRegistry(IConfiguration config, PosSessionPolicy policy)
        {
            Enabled = config.GetValue("ControlRegistry:Enabled", true);
            _connectionString = config["ControlRegistry:ConnectionString"] ?? "";
            _expectedHost = ParseApiUrl(config["ControlRegistry:ExpectedHostApi"]);
            if (!policy.PublicSessions || !Enabled) return;

            if (string.IsNullOrWhiteSpace(_connectionString) || _expectedHost == null)
                throw new InvalidOperationException("Configure ControlRegistry before enabling public sessions.");

            var cs = new SqlConnectionStringBuilder(_connectionString);
            if (!string.Equals(cs.InitialCatalog, "DBRegExPOS", StringComparison.OrdinalIgnoreCase) ||
                cs.IntegratedSecurity || string.IsNullOrWhiteSpace(cs.UserID) ||
                string.IsNullOrWhiteSpace(cs.Password) ||
                string.Equals(cs.UserID, "sa", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(cs.UserID, config["AppSettings:SrvDbUser"], StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Use a separate least-privilege ControlRegistry SQL login for DBRegExPOS.");
        }

        public RegisteredTenant? Find(string regKey, string requestedDb)
        {
            if (!Enabled || _expectedHost == null || string.IsNullOrWhiteSpace(_connectionString))
                throw new InvalidOperationException("ControlRegistry is not configured.");

            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(@"SELECT TOP (2) RegKey, DBName, HostApi, Registed
FROM dbo.TblRegistration WHERE RegKey = @RegKey;", con);
            cmd.CommandTimeout = 10;
            cmd.Parameters.Add("@RegKey", SqlDbType.NVarChar, -1).Value = regKey;
            con.Open();
            using var rd = cmd.ExecuteReader();
            if (!rd.Read()) return null;
            string registeredKey = Convert.ToString(rd["RegKey"]) ?? "";
            string registeredDb = Convert.ToString(rd["DBName"]) ?? "";
            Uri? assignedHost = ParseApiUrl(Convert.ToString(rd["HostApi"]));
            bool registered = rd["Registed"] != DBNull.Value && Convert.ToInt32(rd["Registed"]) == 1;
            if (rd.Read()) return null;

            if (!registered || assignedHost == null || !SameApiUrl(assignedHost, _expectedHost) ||
                !string.Equals(registeredKey, regKey, StringComparison.Ordinal) ||
                !string.Equals(registeredDb, requestedDb, StringComparison.OrdinalIgnoreCase) ||
                !GlobalClass.IsDatabaseAllowed(registeredDb)) return null;
            return new RegisteredTenant(registeredKey, registeredDb);
        }

        private static Uri? ParseApiUrl(string? value)
        {
            if (!Uri.TryCreate(value?.Trim(), UriKind.Absolute, out var uri) ||
                uri.Scheme != Uri.UriSchemeHttps || uri.UserInfo.Length != 0 ||
                uri.Query.Length != 0 || uri.Fragment.Length != 0 ||
                !string.Equals(uri.AbsolutePath.TrimEnd('/'), "/api", StringComparison.Ordinal))
                return null;
            return uri;
        }

        private static bool SameApiUrl(Uri a, Uri b) =>
            string.Equals(a.IdnHost, b.IdnHost, StringComparison.OrdinalIgnoreCase) && a.Port == b.Port;
    }
}
