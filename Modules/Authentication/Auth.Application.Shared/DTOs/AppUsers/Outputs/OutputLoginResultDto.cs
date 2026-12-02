namespace Auth.Application.Shared.DTOs.AppUsers.Outputs
{
    public sealed partial record OutputLoginResultDto(long UserId, string FirstName, string LastName, string AccessToken, DateTimeOffset AccessTokenExpiresAtUtc);
}
