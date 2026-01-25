using System;
using System.Collections.Generic;
using System.Text;

namespace IdentityPlatform.Domain.Users
{
    public class User
    {
        public Guid Id { get; private set; }
        public Guid TenantId { get; private set; }

        public string Email { get; private set; }
        public string PasswordHash { get; private set; }

        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; }

        protected User() { }

        public User(Guid tenantId, string email, string passwordHash)
        {
            Id = Guid.NewGuid();
            TenantId = tenantId;
            Email = email.ToLowerInvariant();
            PasswordHash = passwordHash;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}
