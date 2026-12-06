namespace SharedKernel.Security.Options.Security
{
    /// <summary>
    /// Configuration options required by the data encryption service
    /// </summary>
    internal sealed class DataSecurityOption
    {
        public const string SectionName = "Security:DataEncryption";
        public required string KeyBase64 { get; init; }
    }
}
