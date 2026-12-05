using Auth.Application.Shared.DTOs.AppUsers.Outputs.Delegates;

namespace Auth.Application.Shared.DTOs.AppUsers.Outputs
{
    /// <summary>
    /// Output data transfer object which contains the login result and refresh token information used by the presentation layer.
    /// </summary>
    /// <param name="LoginResult"></param>
    /// <param name="RefreshToken"></param>
    /// <param name="RefreshTokenExpiresAtUtc"></param>
    public sealed record OutputLoginResultDto(LoginResultDto LoginResult, string RefreshToken, DateTimeOffset RefreshTokenExpiresAtUtc);
}
