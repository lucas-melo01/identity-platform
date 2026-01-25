

using IdentityPlatform.Application.Auth;
using IdentityPlatform.Domain.Auth;
using IdentityPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace IdentityPlatform.Infrastructure.Security
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {

        private readonly IdentityDbContext _context;

        public RefreshTokenRepository(IdentityDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(RefreshToken token)
        {
            _context.Set<RefreshToken>().Add(token);
            await _context.SaveChangesAsync();
        }

        public async Task<RefreshToken?> GetAsync(string token)
        {
            return await _context.Set<RefreshToken>()
                .FirstOrDefaultAsync(t => t.Token == token && !t.Revoked);
        }

        public async Task RevokeAsync(RefreshToken token)
        {
            token.Revoke();
            await _context.SaveChangesAsync();
        }

        public async Task<RefreshToken?> GetByTokenAsync(string token)
        {
            return await _context.RefreshTokens
                .FirstOrDefaultAsync(x => x.Token == token);
        }

        public async Task UpdateAsync(RefreshToken token)
        {
            _context.RefreshTokens.Update(token);
            await _context.SaveChangesAsync();
        }
    }
}
