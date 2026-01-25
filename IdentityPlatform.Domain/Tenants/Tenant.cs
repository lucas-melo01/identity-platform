using System;
using System.Collections.Generic;
using System.Text;

namespace IdentityPlatform.Domain.Tenants
{
    public class Tenant
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; }

        protected Tenant() { }

        public Tenant(string name)
        {
            Id = Guid.NewGuid();
            Name = name;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}
