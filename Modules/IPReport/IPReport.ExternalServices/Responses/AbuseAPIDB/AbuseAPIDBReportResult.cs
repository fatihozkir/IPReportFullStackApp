namespace IPReport.ExternalServices.Responses.AbuseAPIDB
{
    /// <summary>
    /// Response model used to deserialize the IP data returned by the AbuseIPDB external service
    /// </summary>
    internal sealed record AbuseAPIDBReportResult
    {
        public ReportData? Data { get; set; }

        /// <summary>
        /// Contains the IP fields returned inside the AbuseIPDB response
        /// </summary>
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
