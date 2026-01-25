using System;
using System.Collections.Generic;
using System.Text;

namespace IdentityPlatform.Domain.Auth
{
    public class RefreshToken
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public Guid UserId { get; private set; }
        public Guid TenantId { get; private set; }
        public string Token { get; private set; } = default!;
        public DateTime ExpiresAt { get; private set; }
        public bool Revoked { get; private set; }

        private RefreshToken() { }

        public RefreshToken(Guid userId, Guid tenantId, string token, DateTime expiresAt)
        {
            UserId = userId;
            TenantId = tenantId;
            Token = token;
            ExpiresAt = expiresAt;
        }

        public void Revoke()
        {
            Revoked = true;
        }
    }
}

