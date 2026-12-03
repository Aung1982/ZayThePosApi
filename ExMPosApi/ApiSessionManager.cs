using System;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Caching.Memory;

namespace ExMPosApi
{
    public sealed record ApiSession(
        string RegKey,
        string DbName,
        string UserId,
          string? StockStore = null
    );

    public sealed class ApiSessionManager : IDisposable
    {
        public const string HeaderName =
            "X-Zaythe-Access-Key";

        private const int MaxSessions = 10000;

        private static readonly TimeSpan IdleTimeout =
            TimeSpan.FromHours(24);

        private readonly IMemoryCache _cache =
            new MemoryCache(new MemoryCacheOptions
            {
                SizeLimit = MaxSessions
            });

        // Create Access Key
        public bool TryCreateSession(
            ApiSession session,
            out string accessKey)
        {
            accessKey = string.Empty;

            if (session == null ||
                string.IsNullOrWhiteSpace(session.RegKey) ||
                string.IsNullOrWhiteSpace(session.DbName) ||
                string.IsNullOrWhiteSpace(session.UserId))
            {
                return false;
            }

            string key = Convert.ToHexString(
                RandomNumberGenerator.GetBytes(32));

            string cacheKey = GetCacheKey(key);

            var options = new MemoryCacheEntryOptions
            {
                SlidingExpiration = IdleTimeout,
                Size = 1
            };

            _cache.Set(cacheKey, session, options);

            if (!_cache.TryGetValue<ApiSession>(
                cacheKey, out var storedSession) ||
                storedSession == null)
            {
                return false;
            }

            accessKey = key;

            return true;
        }

        // Validate Access Key
        public bool TryGetSession(
            string? accessKey,
            out ApiSession? session)
        {
            session = null;

            if (string.IsNullOrEmpty(accessKey) ||
                accessKey.Length != 64)
            {
                return false;
            }

            return _cache.TryGetValue<ApiSession>(
                GetCacheKey(accessKey),
                out session)
                && session != null;
        }

        // Remove Session on Logout
        public void RemoveSession(string? accessKey)
        {
            if (string.IsNullOrEmpty(accessKey) ||
                accessKey.Length != 64)
            {
                return;
            }

            _cache.Remove(GetCacheKey(accessKey));
        }

        // Store hashed Access Key only
        private static string GetCacheKey(string accessKey)
        {
            return Convert.ToHexString(
                SHA256.HashData(
                    Encoding.UTF8.GetBytes(accessKey)));
        }

        public void Dispose()
        {
            _cache.Dispose();
        }
    }
}