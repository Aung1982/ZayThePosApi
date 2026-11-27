using System;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace ExMPosApi
{
    public sealed class PosSessionPolicy
    {
        public bool PublicSessions { get; }
        public bool PrivateTesting { get; }
        public bool PrivateSwagger { get; }
        public bool SessionOnlyTesting { get; }
        public bool RestrictApi => PublicSessions || SessionOnlyTesting;
        // All existing business actions, without rewriting their SQL.
        public bool FullBusinessApis { get; }
        public bool LoginEnabled { get; }
        public string PilotRegKey { get; }
        public string PilotUserId { get; }

        public PosSessionPolicy(IConfiguration config, IWebHostEnvironment env)
        {
            bool development = env.IsDevelopment();
            PublicSessions = !development && config.GetValue("LegacyApi:EnablePublicSessions", false);
            PrivateTesting = !development && config.GetValue("LegacyApi:EnablePrivateTesting", false);
            PrivateSwagger = !development && config.GetValue("LegacyApi:EnablePrivateSwagger", true);
            SessionOnlyTesting = development && config.GetValue("LegacyApi:SessionOnlyTesting", true);
            LoginEnabled = development || PublicSessions;
 
            FullBusinessApis = config.GetValue("LegacyApi:EnableAllBusinessApis", false);
            if (FullBusinessApis && !RestrictApi)
                throw new InvalidOperationException("Full API mode requires session validation.");
            PilotRegKey = config["PublicSessions:PilotRegKey"] ?? "";
            PilotUserId = config["PublicSessions:PilotUserId"] ?? "";
            if (PublicSessions && PrivateTesting)
                throw new InvalidOperationException("Public sessions and private testing cannot be enabled together.");
            if (!string.IsNullOrEmpty(PilotUserId) && string.IsNullOrEmpty(PilotRegKey))
                throw new InvalidOperationException("PilotUserId requires PilotRegKey.");
        }

        // Optional pilot restriction, not a per-customer configuration requirement.
        public bool IsPilotAllowed(string regKey, string? userId = null) =>
            (string.IsNullOrEmpty(PilotRegKey) || string.Equals(regKey, PilotRegKey, StringComparison.Ordinal)) &&
            (userId == null || string.IsNullOrEmpty(PilotUserId) || string.Equals(userId, PilotUserId, StringComparison.Ordinal));
    }
}
