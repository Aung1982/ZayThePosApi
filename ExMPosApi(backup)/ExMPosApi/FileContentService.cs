
using Microsoft.Extensions.Configuration;
using System.Linq;
using System.Net;

namespace ExMPosApi
{
    public class FileContentService
    {
        private readonly IConfiguration _config;

        public FileContentService(IConfiguration config)
        {
            _config = config;
            LoadConfig();
        }

        private void LoadConfig()
        {
            string pwd = _config["AppSettings:SrvDbPwd"];

            if (!string.IsNullOrEmpty(pwd))
            {
                GlobalClass.mySrvDbPwd =   pwd; // ✅ ဒီလို assign လုပ်မှ connection string မှန်မယ်

                string hostName = Dns.GetHostName();
                string? ipAddress = Dns.GetHostAddresses(hostName)
                    .FirstOrDefault(ip => ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)?
                    .ToString();
                GlobalClass.mySrvHostName = hostName;
                GlobalClass.mySrvIpAdd = ipAddress;
            }
            else
            {
                GlobalClass.mySrvDbPwd = "";
                GlobalClass.SqlConnectionString = "";
            }
        }
    }
}
