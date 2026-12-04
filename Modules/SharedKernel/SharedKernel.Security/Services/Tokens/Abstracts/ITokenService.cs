
using SharedKernel.Security.DTOs.Tokens;

namespace SharedKernel.Security.Services.Tokens.Abstracts
{
    public interface ITokenService
    {
        AccessTokenResult GenerateAccessToken(string subject, string email);
        RefreshTokenResult GenerateRefreshToken();
        string HashRefreshToken(string refreshToken);
    }
}
