namespace SharedKernel.Security.DTOs.Tokens
{
    /// <summary>
    /// Result data transfer object which contains the generated refresh token, its hash and its expiration date.
    /// </summary>
    /// <param name="Token"></param>
    /// <param name="TokenHash"></param>
    /// <param name="ExpiresAtUtc"></param>
    public sealed record RefreshTokenResult(string Token, string TokenHash, DateTimeOffset ExpiresAtUtc);
}
