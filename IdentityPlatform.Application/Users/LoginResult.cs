using System;
using System.Collections.Generic;
using System.Text;

namespace IdentityPlatform.Application.Users
{
    public record LoginResult(
        string AccessToken,
        string RefreshToken,
        DateTime AccessTokenExpiresAt
    );
}
