namespace IPReport.Application.Shared.DTOs.ExternalServices.IPAPI
{
    public partial record OutputIPGeolocationResultDto
    {
        public string? Continent { get; init; }
        public string? Country { get; init; }
        public string? Region { get; init; }
        public string? City { get; init; }
        public bool? IsMobile { get; init; }
        public bool? IsProxy { get; init; }
        public bool? IsHosting { get; init; }
    }
}
