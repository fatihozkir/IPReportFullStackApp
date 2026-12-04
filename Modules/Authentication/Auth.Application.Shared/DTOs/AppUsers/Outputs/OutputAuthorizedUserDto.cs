namespace Auth.Application.Shared.DTOs.AppUsers.Outputs
{
    public sealed record OutputAuthorizedUserDto(OutputUserDto User, string AccessToken, DateTimeOffset AccessTokenExpiresAtUtc, string RefreshToken, DateTimeOffset RefreshTokenExpiresAtUtc);

}
