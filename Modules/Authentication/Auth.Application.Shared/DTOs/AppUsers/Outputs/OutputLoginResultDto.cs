namespace Auth.Application.Shared.DTOs.AppUsers.Outputs
{
    public partial record OutputLoginResultDto(string AccessToken, DateTime AccessTokenExpiresAt, string RefreshToken, DateTime RefreshTokenExpiresAt);


}
