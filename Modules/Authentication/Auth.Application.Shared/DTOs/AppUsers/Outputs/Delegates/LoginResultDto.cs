namespace Auth.Application.Shared.DTOs.AppUsers.Outputs.Delegates
{
    /// <summary>
    /// Output delegate data transfer object which contains the user and access token information returned after a successful login.
    /// </summary>
    /// <param name="UserId"></param>
    /// <param name="FirstName"></param>
    /// <param name="LastName"></param>
    /// <param name="AccessToken"></param>
    /// <param name="AccessTokenExpiresAtUtc"></param>
    public sealed partial record LoginResultDto(long UserId, string FirstName, string LastName, string AccessToken, DateTimeOffset AccessTokenExpiresAtUtc);
}
