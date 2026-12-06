namespace SharedKernel.Security.Options.Security
{
    /// <summary>
    /// Configuration options required for creating and validating JWT access tokens
    /// </summary>
    public sealed class JwtSecurityOption
    {
        public const string SectionName = "Security:Jwt";
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public string SigningKeyBase64 { get; set; } = string.Empty;
        public int AccessTokenLifetimeInMinutes  { get; set; } = 120;

    }
}
