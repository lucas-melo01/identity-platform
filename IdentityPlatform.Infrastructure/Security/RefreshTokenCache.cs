using IdentityPlatform.Domain.Auth;
using Microsoft.Extensions.Caching.Distributed;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace IdentityPlatform.Infrastructure.Security
{
    public class RefreshTokenCache : IRefreshTokenCache
    {
        private readonly IDistributedCache _cache;

        public RefreshTokenCache(IDistributedCache cache)
        {
            _cache = cache;
        }

        public async Task SetAsync(RefreshToken token)
        {
            var json = JsonSerializer.Serialize(token);

            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpiration = token.ExpiresAt
            };

            await _cache.SetStringAsync(
                CacheKey(token.Token),
                json,
                options
            );
        }

        public async Task<RefreshToken?> GetAsync(string refreshToken)
        {
            var json = await _cache.GetStringAsync(CacheKey(refreshToken));

            if (json is null)
                return null;

            return JsonSerializer.Deserialize<RefreshToken>(json);
        }

        public async Task RemoveAsync(string refreshToken)
        {
            await _cache.RemoveAsync(CacheKey(refreshToken));
        }

        private static string CacheKey(string token)
            => $"refresh_token:{token}";
    }
}
