using IPReport.Application.Shared.DTOs.ExternalServices.AbuseAPIDB;

namespace IPReport.Application.Shared.Abstracts.ExternalServices.AbuseAPIDB
{
    /// <summary>
    /// Defines the external service contract for retrieving IP abuse data from AbuseIPDB.
    /// </summary>
    public interface IAbuseAPIDBClient
    {
        /// <summary>
        /// Requests an IP abuse report from AbuseIPDB by the provided IP address and maximum age in days.
        /// </summary>
        /// <param name="ipAddress"></param>
        /// <param name="maxAgeInDays"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<OutputAbuseReportResultDto?> GetAbuseReportAsync(string ipAddress, int maxAgeInDays, CancellationToken cancellationToken);
    }
}
