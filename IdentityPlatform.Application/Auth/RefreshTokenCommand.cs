using System;
using System.Collections.Generic;
using System.Text;

namespace IdentityPlatform.Application.Auth
{
    public record RefreshTokenCommand(string RefreshToken);
}
