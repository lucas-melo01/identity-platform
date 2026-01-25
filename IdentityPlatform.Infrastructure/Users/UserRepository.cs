using IdentityPlatform.Application.Users;
using IdentityPlatform.Domain.Users;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace IdentityPlatform.Infrastructure.Users
{
    public class UserRepository : IUserRepository
    {
        private readonly Persistence.IdentityDbContext _context;

        public UserRepository(Persistence.IdentityDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task<User?> GetByEmailAsync(Guid tenantId, string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.TenantId == tenantId &&
                    u.Email == email.ToLower());
        }

        public async Task<User?> GetByIdAsync(Guid id)
            => await _context.Users.FindAsync(id);
    }
}
