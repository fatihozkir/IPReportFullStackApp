namespace Auth.Application.Shared.DTOs.AppUsers.Outputs
{
    /// <summary>
    /// Output data transfer object which contains the authorized AppUser and the generated access and refresh token information.
    /// </summary>
    /// <param name="User"></param>
    /// <param name="AccessToken"></param>
    /// <param name="AccessTokenExpiresAtUtc"></param>
    /// <param name="RefreshToken"></param>
    /// <param name="RefreshTokenExpiresAtUtc"></param>
    public sealed record OutputAuthorizedAppUserDto(OutputAppUserDto User, string AccessToken, DateTimeOffset AccessTokenExpiresAtUtc, string RefreshToken, DateTimeOffset RefreshTokenExpiresAtUtc);

}
