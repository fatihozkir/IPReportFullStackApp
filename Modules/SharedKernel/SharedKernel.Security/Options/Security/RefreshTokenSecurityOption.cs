namespace SharedKernel.Security.Options.Security
{
    public sealed class RefreshTokenSecurityOption
    {
        public const string SectionName = "Security:RefreshToken";

        public int LifetimeInDays { get; set; } = 7;
    }
}
