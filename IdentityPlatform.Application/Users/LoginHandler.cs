using IdentityPlatform.Application.Security;
using IdentityPlatform.Application.Auth;
using IdentityPlatform.Application.Tenants;
using IdentityPlatform.Domain.Auth;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace IdentityPlatform.Application.Users
{
    public class LoginHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasherService _passwordHasher;
        private readonly ITokenService _tokenService;
        private readonly IRefreshTokenService _refreshTokenService;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IRefreshTokenCache _refreshTokenCache;
        private readonly ITenantRepository _tenantRepository;

        public LoginHandler(
            IUserRepository userRepository,
            IPasswordHasherService passwordHasher,
            ITokenService tokenService,
            IRefreshTokenService refreshTokenService,
            IRefreshTokenRepository refreshTokenRepository,
            IRefreshTokenCache refreshTokenCache,
            ITenantRepository tenantRepository)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
            _refreshTokenService = refreshTokenService;
            _refreshTokenRepository = refreshTokenRepository;
            _refreshTokenCache = refreshTokenCache;
            _tenantRepository = tenantRepository;
        }

        public async Task<LoginResult> HandleAsync(LoginCommand command)
        {
            // Verifica se o tenant existe e está ativo
            var tenant = await _tenantRepository.GetByIdAsync(command.TenantId);
            if (tenant is null || !tenant.IsActive)
                throw new UnauthorizedAccessException("Invalid credentials");

            var user = await _userRepository
                .GetByEmailAsync(command.TenantId, command.Email);

            if (user is null || !user.IsActive)
                throw new UnauthorizedAccessException("Invalid credentials");

            if (!_passwordHasher.Verify(user.PasswordHash, command.Password))
                throw new UnauthorizedAccessException("Invalid credentials");

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new("tenant_id", user.TenantId.ToString()),
                new(JwtRegisteredClaimNames.Email, user.Email),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var accessToken = _tokenService.GenerateAccessToken(claims);
            var accessTokenExpiresAt = DateTime.UtcNow.AddMinutes(15);

            var refreshTokenValue = _refreshTokenService.Generate();
            var refreshTokenExpiresAt = _refreshTokenService.GetExpiration();

            var refreshToken = new RefreshToken(
                user.Id,
                user.TenantId,
                refreshTokenValue,
                refreshTokenExpiresAt
            );

            await _refreshTokenRepository.AddAsync(refreshToken);

            await _refreshTokenCache.SetAsync(refreshToken);

            return new LoginResult(
                accessToken,
                refreshTokenValue,
                accessTokenExpiresAt
            );
        }
    }
}
