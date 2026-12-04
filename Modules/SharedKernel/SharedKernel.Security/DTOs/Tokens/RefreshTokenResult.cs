namespace SharedKernel.Security.DTOs.Tokens
{
    public sealed record RefreshTokenResult(string Token, string TokenHash, DateTimeOffset ExpiresAtUtc);
}
