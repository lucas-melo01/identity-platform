using System;
using System.Collections.Generic;
using System.Text;

namespace IdentityPlatform.Application.Security
{
    public interface IRefreshTokenService
    {
        string Generate();
        DateTime GetExpiration();
    }
}
