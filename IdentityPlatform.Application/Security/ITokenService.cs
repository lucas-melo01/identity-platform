using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace IdentityPlatform.Application.Security
{
    public interface ITokenService
    {
        string GenerateAccessToken(IEnumerable<Claim> claims);
    }
}
