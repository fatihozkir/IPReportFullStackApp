namespace SharedKernel.Security.DTOs.Tokens
{
    /// <summary>
    /// Result data transfer object which contains the generated access token and its expiration date.
    /// </summary>
    /// <param name="Token"></param>
    /// <param name="ExpiresAtUtc"></param>
    public sealed record AccessTokenResult(string Token, DateTimeOffset ExpiresAtUtc);
}
