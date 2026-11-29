namespace IPReport.ExternalServices.Responses.AbuseAPIDB
{
    internal sealed record AbuseAPIDBReportResult
    {
        public ReportData? Data { get; set; }

        internal sealed record ReportData
        {
            public string? IpAddress { get; init; }
            public byte? AbuseConfidenceScore { get; init; }
            public bool? IsTor { get; init; }
            public int? TotalReports { get; init; }
            public DateTime? LastReportedAt { get; init; }

        }
    }
}
