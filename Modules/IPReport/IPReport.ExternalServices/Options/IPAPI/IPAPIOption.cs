namespace IPReport.ExternalServices.Options.IPAPI
{
    /// <summary>
    /// Configuration options required by the IP-API external service client
    /// </summary>
    internal sealed class IPAPIOption
    {
        public const string SectionName = "ExternalServices:IPAPI";
        public required string BaseUrl { get; init; }
        public required string DataFormat { get; init; }
    }
}
