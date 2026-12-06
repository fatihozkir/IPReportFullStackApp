namespace SharedKernel.Security.Options.Security
{
    /// <summary>
    /// Configuration options required for refresh token expiration
    /// </summary>
    public sealed class RefreshTokenSecurityOption
    {
        public const string SectionName = "Security:RefreshToken";

        public int LifetimeInDays { get; set; } = 7;
    }
}
