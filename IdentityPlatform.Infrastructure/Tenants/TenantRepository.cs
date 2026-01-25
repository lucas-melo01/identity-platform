using IdentityPlatform.Application.Tenants;
using IdentityPlatform.Domain.Tenants;
using IdentityPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace IdentityPlatform.Infrastructure.Tenants
{
    public class TenantRepository : ITenantRepository
    {

        private readonly IdentityDbContext _context;

        public TenantRepository(IdentityDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Tenant tenant)
        {
            _context.Tenants.Add(tenant);
            await _context.SaveChangesAsync();
        }

        public async Task<Tenant?> GetByIdAsync(Guid id)
            => await _context.Tenants.FindAsync(id);

        public async Task<List<Tenant>> GetAllAsync()
            => await _context.Tenants.ToListAsync();
    }
}
