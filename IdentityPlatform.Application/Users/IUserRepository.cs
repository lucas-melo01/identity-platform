using IdentityPlatform.Domain.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace IdentityPlatform.Application.Users
{
    public interface IUserRepository
    {
        Task AddAsync(User user);
        Task<User?> GetByEmailAsync(Guid tenantId, string email);
        Task<User?> GetByIdAsync(Guid id);
    }
}
