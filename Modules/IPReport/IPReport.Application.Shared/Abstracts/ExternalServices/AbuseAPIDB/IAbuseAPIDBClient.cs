using IPReport.Application.Shared.DTOs.ExternalServices.AbuseAPIDB;

namespace IPReport.Application.Shared.Abstracts.ExternalServices.AbuseAPIDB
{
    public interface IAbuseAPIDBClient
    {
        Task<OutputAbuseReportResultDto?> GetAbuseReportAsync(string ipAddress, int maxAgeInDays, CancellationToken cancellationToken);
    }
}
