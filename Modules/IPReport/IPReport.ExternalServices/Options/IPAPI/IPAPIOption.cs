namespace IPReport.ExternalServices.Options.IPAPI
{
    internal sealed class IPAPIOption
    {
        public const string SectionName = "ExternalServices:IPAPI";
        public required string BaseUrl { get; init; }
        public required string DataFormat { get; init; }
        public string[] QueryFields { get; init; } = [];
    }
}
