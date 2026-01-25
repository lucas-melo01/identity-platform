using System;
using System.Collections.Generic;
using System.Text;

namespace IdentityPlatform.Domain.Auth
{
    public interface IRefreshTokenCache
    {
        Task SetAsync(RefreshToken token);
        Task<RefreshToken?> GetAsync(string refreshToken);
        Task RemoveAsync(string refreshToken);
    }
}
