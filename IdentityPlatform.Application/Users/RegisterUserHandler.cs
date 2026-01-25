using IdentityPlatform.Application.Security;
using IdentityPlatform.Application.Tenants;
using IdentityPlatform.Domain.Users;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace IdentityPlatform.Application.Users
{
    public class RegisterUserHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasherService _passwordHasher;
        private readonly ITenantRepository _tenantRepository;

        public RegisterUserHandler(IUserRepository userRepository, IPasswordHasherService passwordHasher, ITenantRepository tenantRepository)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tenantRepository = tenantRepository;
        }

        public async Task<Guid> HandleAsync(RegisterUserCommand command)
        {
            // Verifica se o tenant existe e está ativo
            var tenant = await _tenantRepository.GetByIdAsync(command.TenantId);
            if (tenant is null || !tenant.IsActive)
                throw new InvalidOperationException("Tenant não encontrado ou inativo");
    
            var existingUser =
                await _userRepository.GetByEmailAsync(command.TenantId, command.Email);

            if (existingUser is not null)
                throw new InvalidOperationException("User already exists for this tenant");

            var passwordHash = _passwordHasher.Hash(command.Password);

            var user = new User(
                command.TenantId,
                command.Email,
                passwordHash);

            await _userRepository.AddAsync(user);

            return user.Id;
        }
    }
}
