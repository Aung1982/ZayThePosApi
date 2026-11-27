using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;

namespace ExMPosApi
{
    public sealed class FileContentService
    {
        public FileContentService(IConfiguration config)
        {
            string host = config["AppSettings:SrvDbHost"]?.Trim() ?? "";
            int port = config.GetValue("AppSettings:SrvDbPort", 1433);
            string user = config["AppSettings:SrvDbUser"]?.Trim() ?? "";
            string password = config["AppSettings:SrvDbPwd"] ?? "";
            bool integrated = config.GetValue("AppSettings:UseWindowsAuthentication", false);
            bool trustCertificate = config.GetValue("AppSettings:TrustServerCertificate", false);
            if (string.IsNullOrWhiteSpace(host) || port < 1 || port > 65535)
                throw new InvalidOperationException("Configure AppSettings:SrvDbHost and SrvDbPort.");
            if (integrated && !OperatingSystem.IsWindows())
                throw new InvalidOperationException("Use SQL authentication on this Ubuntu deployment.");
            if (!integrated && (string.IsNullOrWhiteSpace(user) || string.IsNullOrEmpty(password)))
                throw new InvalidOperationException("Configure SQL login and password before startup.");

            var builder = new SqlConnectionStringBuilder
            {
                DataSource = $"tcp:{host},{port}",
                IntegratedSecurity = integrated,
                Encrypt = true,
                TrustServerCertificate = trustCertificate,
                ConnectTimeout = 15,
                Pooling = true,
                PersistSecurityInfo = false,
                ApplicationName = "ZayThePosApi"
            };
            if (!integrated)
            {
                builder.UserID = user;
                builder.Password = password;
            }
            // SQL Server permissions control access to newly provisioned databases.
            GlobalClass.ConfigureSql(builder.ConnectionString);
        }
    }
}
