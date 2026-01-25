using System;
using System.Collections.Generic;
using System.Text;

namespace IdentityPlatform.Application.Users
{
    public record RegisterUserCommand(
        Guid TenantId,
        string Email,
        string Password
    );
}
