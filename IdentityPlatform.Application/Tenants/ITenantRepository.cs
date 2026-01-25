using IdentityPlatform.Domain.Tenants;

namespace IdentityPlatform.Application.Tenants
{
    public interface ITenantRepository
    {
        Task AddAsync(Tenant tenant);
        Task<Tenant?> GetByIdAsync(Guid id);
        Task<List<Tenant>> GetAllAsync();
    }
}
