using IdentityPlatform.Application.Security;
using IdentityPlatform.Domain.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace IdentityPlatform.Application.Users
{
    public class RegisterUserHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasherService _passwordHasher;

        public RegisterUserHandler(IUserRepository userRepository, IPasswordHasherService passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<Guid> HandleAsync(RegisterUserCommand command)
        {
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
