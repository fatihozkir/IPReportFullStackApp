namespace IPReport.ExternalServices.Responses.IPAPI
{
    internal sealed record IPGeoLocationResult
    {
        public string? Status { get; init; }
        public string? Message { get; init; }
        public string? Continent { get; init; }
        public string? Country { get; init; }
        public string? RegionName { get; init; }
        public string? City { get; init; }
        public bool? Mobile { get; init; }
        public bool? Proxy { get; init; }
        public bool? Hosting { get; init; }

    }
}
