namespace SharedKernel.Security.Options.Security
{
    internal sealed class DataSecurityOption
    {
        public const string SectionName = "Security:DataEncryption";
        public required string KeyBase64 { get; init; }
    }
}
