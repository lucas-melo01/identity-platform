using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace IdentityPlatform.Application.Security
{
    public class RefreshTokenService : IRefreshTokenService
    {
        public string Generate()
        {
            var bytes = RandomNumberGenerator.GetBytes(64);
            return Convert.ToBase64String(bytes);
        }

        public DateTime GetExpiration()
        {
            return DateTime.UtcNow.AddDays(7);
        }
    }
}
