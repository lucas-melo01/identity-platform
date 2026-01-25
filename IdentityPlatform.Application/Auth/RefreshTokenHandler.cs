using IdentityPlatform.Application.Security;
using IdentityPlatform.Application.Users;
using IdentityPlatform.Domain.Auth;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace IdentityPlatform.Application.Auth
{
    public class RefreshTokenHandler
    {
        private readonly IRefreshTokenRepository _repository;
        private readonly IRefreshTokenCache _cache;
        private readonly ITokenService _tokenService;
        private readonly IRefreshTokenService _refreshTokenService;

        public RefreshTokenHandler(
            IRefreshTokenRepository repository,
            IRefreshTokenCache cache,
            ITokenService tokenService,
            IRefreshTokenService refreshTokenService)
        {
            _repository = repository;
            _cache = cache;
            _tokenService = tokenService;
            _refreshTokenService = refreshTokenService;
        }

        public async Task<LoginResult> HandleAsync(RefreshTokenCommand command)
        {
            // 1️⃣ Tenta Redis primeiro
            var storedToken = await _cache.GetAsync(command.RefreshToken);

            // 2️⃣ Se não achou, busca no SQL
            if (storedToken is null)
                storedToken = await _repository.GetByTokenAsync(command.RefreshToken);

            if (storedToken is null ||
                storedToken.Revoked ||
                storedToken.ExpiresAt < DateTime.UtcNow)
            {
                throw new UnauthorizedAccessException("Invalid refresh token");
            }

            // 3️⃣ Revoga o token antigo
            storedToken.Revoke();
            await _repository.UpdateAsync(storedToken);
            await _cache.RemoveAsync(command.RefreshToken);

            // 4️⃣ Gera novo refresh token (rotação)
            var newRefreshValue = _refreshTokenService.Generate();
            var newRefreshExpires = _refreshTokenService.GetExpiration();

            var newRefreshToken = new RefreshToken(
                storedToken.UserId,
                storedToken.TenantId,
                newRefreshValue,
                newRefreshExpires
            );

            await _repository.AddAsync(newRefreshToken);
            await _cache.SetAsync(newRefreshToken);

            // 5️⃣ Novo access token
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, storedToken.UserId.ToString()),
                new("tenant_id", storedToken.TenantId.ToString()),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var accessToken = _tokenService.GenerateAccessToken(claims);

            return new LoginResult(
                accessToken,
                newRefreshValue,
                DateTime.UtcNow.AddMinutes(15)
            );
        }
    }
}
