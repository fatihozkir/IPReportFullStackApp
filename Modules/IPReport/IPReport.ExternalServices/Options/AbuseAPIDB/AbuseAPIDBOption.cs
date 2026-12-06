namespace IPReport.ExternalServices.Options.AbuseAPIDB
{
    /// <summary>
    /// Configuration options required by the AbuseIPDB external service client
    /// </summary>
    internal sealed class AbuseAPIDBOption
    {
        public const string SectionName = "ExternalServices:AbuseIPDB";
        public required string BaseUrl { get; init; }
        public required string Version { get; init; }
        public required string ApiKey { get; init; }
    }

}
