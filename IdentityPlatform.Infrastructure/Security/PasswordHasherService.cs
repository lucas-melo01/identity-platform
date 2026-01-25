using IdentityPlatform.Application.Security;
using Microsoft.AspNetCore.Identity;

namespace IdentityPlatform.Infrastructure.Security
{
    public class PasswordHasherService : IPasswordHasherService
    {

        private readonly PasswordHasher<object> _hasher = new();

        public string Hash(string password) => _hasher.HashPassword(null!, password);

        public bool Verify(string hash, string password)
        {
            var result = _hasher.VerifyHashedPassword(null!, hash, password);
            return result == PasswordVerificationResult.Success;
        }
    }
}
