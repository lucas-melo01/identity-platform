using IdentityPlatform.Domain.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace IdentityPlatform.Application.Auth
{
    public interface IRefreshTokenRepository
    {
        Task AddAsync(RefreshToken token);
        Task<RefreshToken?> GetAsync(string token);
        Task RevokeAsync(RefreshToken token);
        Task<RefreshToken?> GetByTokenAsync(string token);
        Task UpdateAsync(RefreshToken token);

    }
}
