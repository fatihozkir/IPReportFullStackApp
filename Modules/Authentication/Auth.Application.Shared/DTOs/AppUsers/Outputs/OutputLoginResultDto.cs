using Auth.Application.Shared.DTOs.AppUsers.Outputs.Delegates;

namespace Auth.Application.Shared.DTOs.AppUsers.Outputs
{
    public sealed record OutputLoginResultDto(LoginResultDto LoginResult, string RefreshToken, DateTimeOffset RefreshTokenExpiresAtUtc);
}
