namespace Auth.Application.Shared.DTOs.AppUsers.Outputs.Delegates
{
    public sealed partial record LoginResultDto(long UserId, string FirstName, string LastName, string AccessToken, DateTimeOffset AccessTokenExpiresAtUtc);
}
