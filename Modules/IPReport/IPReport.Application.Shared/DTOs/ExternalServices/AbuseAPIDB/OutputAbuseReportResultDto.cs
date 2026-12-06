namespace IPReport.Application.Shared.DTOs.ExternalServices.AbuseAPIDB
{
    /// <summary>
    /// Output data transfer object which contains the IP abuse  data retrieved from the AbuseIPDB external service.
    /// </summary>
    public partial record OutputAbuseReportResultDto
    {
        public string? IPAddress { get; init; }
        public byte? AbuseConfidenceScore { get; init; }
        public bool? IsTor { get; init; }
        public int? TotalReports { get; init; }
        public DateTime? LastReportedDate { get; init; }
    }
}
