using System;
using System.Collections.Generic;
using System.Text;

namespace IdentityPlatform.Application.Users
{
    public record LoginCommand(
        Guid TenantId,
        string Email,
        string Password
    );
}
