using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SharedKernel.Security.DTOs.AccessTokens;
using SharedKernel.Security.Options.Security;
using SharedKernel.Security.Services.AccessTokens.Abstracts;

namespace SharedKernel.Security.Services.AccessTokens.Concretes
{
    internal sealed class AccessTokenService : IAccessTokenService
    {
        private readonly JwtSecurityOption _jwtOptions;

        public AccessTokenService(IOptions<JwtSecurityOption> jwtOptions)
        {
            ArgumentNullException.ThrowIfNull(jwtOptions);

            _jwtOptions = jwtOptions.Value;
        }

        public AccessTokenResult Generate(string subject, string email)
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
    }
}
