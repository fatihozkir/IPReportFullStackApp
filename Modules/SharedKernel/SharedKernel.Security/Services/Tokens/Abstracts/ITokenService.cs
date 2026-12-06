
using SharedKernel.Security.DTOs.Tokens;

namespace SharedKernel.Security.Services.Tokens.Abstracts
{
    /// <summary>
    /// The contract which defines the access and refresh token operations
    /// </summary>
    public interface ITokenService
    {
        /// <summary>
        /// Contract for generating an access token by the provided subject and email address.
        /// </summary>
        /// <param name="subject"></param>
        /// <param name="email"></param>
        /// <returns></returns>
        AccessTokenResult GenerateAccessToken(string subject, string email);

        /// <summary>
        /// Contract for generating a refresh token.
        /// </summary>
        /// <returns></returns>
        RefreshTokenResult GenerateRefreshToken();

        /// <summary>
        /// Contract for hashing the provided refresh token.
        /// </summary>
        /// <param name="refreshToken"></param>
        /// <returns></returns>
        string HashRefreshToken(string refreshToken);
    }
}
