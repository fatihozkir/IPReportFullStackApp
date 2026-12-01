namespace Auth.Application.Shared.DTOs.AppUsers.Outputs
{
    public sealed partial record OutputLoginResultDto(string AccessToken, DateTimeOffset AccessTokenExpiresAtUtc);
}
