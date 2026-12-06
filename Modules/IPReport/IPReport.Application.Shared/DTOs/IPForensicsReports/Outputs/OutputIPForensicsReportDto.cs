namespace IPReport.Application.Shared.DTOs.IPForensicsReports.Outputs
{
    /// <summary>
    /// Output data transfer object which contains the combined IPForensicsReport data returned from the application layer.
    /// </summary>
    public sealed record OutputIPForensicsReportDto
    {
        public long Id { get; set; }
        public string? IPAddress { get; init; } = string.Empty;
        public byte? AbuseConfidenceScore { get; init; }
        public long? TotalReports { get; init; }
        public DateTime? LastReportedDate { get; init; }
        public string? Continent { get; init; } = string.Empty;
        public string? Country { get; init; } = string.Empty;
        public string? Region { get; init; } = string.Empty;
        public string? City { get; init; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public bool? IsHosting { get; init; }
        public bool? IsMobile { get; init; }
        public bool? IsProxy { get; init; }
        public bool? IsTor { get; init; }
    }
}
