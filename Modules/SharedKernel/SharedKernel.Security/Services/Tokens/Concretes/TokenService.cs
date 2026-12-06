using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SharedKernel.Security.DTOs.Tokens;
using SharedKernel.Security.Options.Security;
using SharedKernel.Security.Services.Tokens.Abstracts;
using System.Security.Cryptography;
using System.Text;

namespace SharedKernel.Security.Services.Tokens.Concretes
{
    /// <summary>
    /// The concrete class which implements the access and refresh token operations
    /// </summary>
    internal sealed class TokenService : ITokenService
    {
        private readonly JwtSecurityOption _jwtOptions;
        private readonly RefreshTokenSecurityOption _refreshTokenOptions;

        public TokenService(IOptions<JwtSecurityOption> jwtOptions, IOptions<RefreshTokenSecurityOption> refreshTokenOptions)
        {
            ArgumentNullException.ThrowIfNull(jwtOptions);
            ArgumentNullException.ThrowIfNull(refreshTokenOptions);

            _jwtOptions = jwtOptions.Value;
            _refreshTokenOptions = refreshTokenOptions.Value;
        }

        /// <summary>
        /// Generates an access token by the provided subject and email address.
        /// </summary>
        /// <param name="subject"></param>
        /// <param name="email"></param>
        /// <returns></returns>
        public AccessTokenResult GenerateAccessToken(string subject, string email)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(subject);
            ArgumentException.ThrowIfNullOrWhiteSpace(email);

            var issuedAtUtc = DateTimeOffset.UtcNow;

            var expiresAtUtc = issuedAtUtc.AddMinutes(_jwtOptions.AccessTokenLifetimeInMinutes);

            var signingKeyBytes = Convert.FromBase64String(_jwtOptions.SigningKeyBase64);

            var signingKey = new SymmetricSecurityKey(signingKeyBytes);

            var signingCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Issuer = _jwtOptions.Issuer,
                Audience = _jwtOptions.Audience,

                IssuedAt = issuedAtUtc.UtcDateTime,
                NotBefore = issuedAtUtc.UtcDateTime,
                Expires = expiresAtUtc.UtcDateTime,

                SigningCredentials = signingCredentials,

                Claims = new Dictionary<string, object>
                {
                    [JwtRegisteredClaimNames.Sub] = subject,
                    [JwtRegisteredClaimNames.Email] = email,
                    [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString("N")
                }
            };

            var tokenHandler = new JsonWebTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return new AccessTokenResult(token, expiresAtUtc);
        }

        /// <summary>
        /// Generates a refresh token.
        /// </summary>
        /// <returns></returns>
        public RefreshTokenResult GenerateRefreshToken()
        {
            var randomBytes = RandomNumberGenerator.GetBytes(32);
            var token = Base64UrlEncoder.Encode(randomBytes);

            var tokenHash = HashRefreshToken(token);

            var expiresAtUtc = DateTimeOffset.UtcNow.AddDays(_refreshTokenOptions.LifetimeInDays);

            return new RefreshTokenResult(token, tokenHash, expiresAtUtc);
        }

        /// <summary>
        /// Hashes the provided refresh token.
        /// </summary>
        /// <param name="refreshToken"></param>
        /// <returns></returns>
        public string HashRefreshToken(string refreshToken)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(refreshToken);

            var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken));

            return Convert.ToHexString(hashBytes);
        }
    }
}
