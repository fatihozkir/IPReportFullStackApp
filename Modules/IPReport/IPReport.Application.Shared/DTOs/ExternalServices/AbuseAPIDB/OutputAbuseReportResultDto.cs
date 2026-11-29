namespace IPReport.Application.Shared.DTOs.ExternalServices.AbuseAPIDB
{
    public partial record OutputAbuseReportResultDto
    {
        public string? IPAddress { get; init; }
        public byte? AbuseConfidenceScore { get; init; }
        public bool? IsTor { get; init; }
        public int? TotalReports { get; init; }
        public DateTime? LastReportedDate { get; init; }
    }
}
