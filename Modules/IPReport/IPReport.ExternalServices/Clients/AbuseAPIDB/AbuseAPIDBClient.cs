using IPReport.Application.Shared.Abstracts.ExternalServices.AbuseAPIDB;
using IPReport.Application.Shared.DTOs.ExternalServices.AbuseAPIDB;
using IPReport.ExternalServices.Exceptions;
using IPReport.ExternalServices.Responses.AbuseAPIDB;
using Microsoft.Extensions.Logging;
using SharedKernel.Application.Utils.Validations;
using System.Net.Http.Json;
using System.Text.Json;

namespace IPReport.ExternalServices.Clients.AbuseAPIDB
{
    /// <summary>
    /// The external service client which uses HttpClient to retrieve IP abuse data from the AbuseIPDB API.
    /// </summary>
    public class AbuseAPIDBClient : IAbuseAPIDBClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<AbuseAPIDBClient> _logger;
        private const string GENERIC_FAIL_MESSAGE = "Abuse API DB API request failed";
        public AbuseAPIDBClient(HttpClient httpClient, ILogger<AbuseAPIDBClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        /// <summary>
        /// Sends an HTTP request to AbuseIPDB for the provided IP address and maximum age in days.
        /// </summary>
        /// <param name="ipAddress"></param>
        /// <param name="maxAgeInDays"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        /// <exception cref="ExternalServiceException"></exception>
        public async Task<OutputAbuseReportResultDto?> GetAbuseReportAsync(string ipAddress, int maxAgeInDays, CancellationToken cancellationToken)
        {
            if (!ValidationRules.IsValidIpAddress(ipAddress)) throw new ArgumentException($"{nameof(ipAddress)} parameter is not a valid IP Address");
            if (maxAgeInDays <= 0 || maxAgeInDays > 365) throw new ArgumentOutOfRangeException($"{nameof(maxAgeInDays)} cannot be lower than 1 or greater than 365");

            var path = $"check?ipAddress={ipAddress}&maxAgeInDays={maxAgeInDays}";

            using var response = await _httpClient.GetAsync(path, cancellationToken);

            var apiRequestSource = $"AbuseAPIDBClient GetAbuseReportAsync";
            if (!response.IsSuccessStatusCode)
            {
                var contentDetail = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogError($"External API Request failed: {apiRequestSource}. Status: {response.StatusCode}");
                throw new ExternalServiceException(GENERIC_FAIL_MESSAGE, apiRequestSource, response.StatusCode, contentDetail);
            }

            try
            {
                var contentResult = await response.Content.ReadFromJsonAsync<AbuseAPIDBReportResult>(new JsonSerializerOptions() { PropertyNameCaseInsensitive = true }, cancellationToken);

                if (contentResult == null || contentResult.Data == null)
                {
                    _logger.LogError($"External API Request failed: {apiRequestSource}. Status: {response.StatusCode}. Reponse Content is null");
                    throw new ExternalServiceException(GENERIC_FAIL_MESSAGE, apiRequestSource, response.StatusCode);
                }

                return new OutputAbuseReportResultDto()
                {
                    IPAddress = contentResult?.Data?.IpAddress,
                    AbuseConfidenceScore = contentResult?.Data?.AbuseConfidenceScore,
                    IsTor = contentResult?.Data?.IsTor,
                    LastReportedDate = contentResult?.Data?.LastReportedAt,
                    TotalReports = contentResult?.Data?.TotalReports

                };
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogError($"External API Request failed: {apiRequestSource}. Exception:{JsonSerializer.Serialize(ex)}");
                throw;
            }
        }
    }
}
