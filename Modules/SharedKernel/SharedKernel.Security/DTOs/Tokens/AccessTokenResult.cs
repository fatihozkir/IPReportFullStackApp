namespace SharedKernel.Security.DTOs.Tokens
{
    public sealed record AccessTokenResult(string Token, DateTimeOffset ExpiresAtUtc);
}
