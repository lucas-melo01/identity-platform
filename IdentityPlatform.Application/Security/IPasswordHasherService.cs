using System;
using System.Collections.Generic;
using System.Text;

namespace IdentityPlatform.Application.Security
{
    public interface IPasswordHasherService
    {
        string Hash(string password);
        bool Verify(string hash, string password);
    }
}
