using IPReport.Application.Shared.Abstracts.ExternalServices.IPAPI;
using IPReport.Application.Shared.DTOs.ExternalServices.IPAPI;
using IPReport.ExternalServices.Exceptions;
using IPReport.ExternalServices.Options.IPAPI;
using IPReport.ExternalServices.Responses.IPAPI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SharedKernel.Application.Utils.Validations;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace IPReport.ExternalServices.Clients.IPAPI
{
    internal sealed class IPAPIClient : IIPAPIClient
    {
        private const string GENERIC_FAIL_MESSAGE = "IP API request failed";
        private static readonly string[] QueryFields = ["status", "continent", "country", "regionName", "city", "mobile", "proxy", "hosting"];

        private readonly HttpClient _httpClient;
        private readonly ILogger<IPAPIClient> _logger;
        private readonly string _geoLocationQueryFields;

        public IPAPIClient(HttpClient httpClient, IOptions<IPAPIOption> options, ILogger<IPAPIClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _geoLocationQueryFields = string.Join(",", QueryFields);

        }
        public async Task<OutputIPGeolocationResultDto?> GetGeoLocationAsync(string ipAddress, CancellationToken cancellationToken)
        {
            if (!ValidationRules.IsValidIpAddress(ipAddress)) throw new ArgumentException($"{nameof(ipAddress)} parameter is not a valid IP Address");
            StringBuilder path = new StringBuilder();
            path.Append($"{ipAddress}");
            if (!string.IsNullOrWhiteSpace(_geoLocationQueryFields))
            {
                path.Append($"?fields={_geoLocationQueryFields}");
            }


            using var response = await _httpClient.GetAsync(path.ToString(), cancellationToken);

            var apiRequestSource = $"IPAPIClient GetGeoLocationAsync: {response.RequestMessage?.RequestUri?.ToString()}";

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError($"External API Request failed: {apiRequestSource}. Status: {response.StatusCode}");
                throw new ExternalServiceException(GENERIC_FAIL_MESSAGE, apiRequestSource, response.StatusCode, await response.Content.ReadAsStringAsync(cancellationToken));
            }

            try
            {
                var contentResult = await response.Content.ReadFromJsonAsync<IPGeoLocationResult>(new JsonSerializerOptions() { PropertyNameCaseInsensitive = true }, cancellationToken);
                if (contentResult?.Status != "success")
                {
                    _logger.LogError($"External API Request failed: {apiRequestSource}. Status: {response.StatusCode} Status Code:{contentResult?.Status} Message:{contentResult?.Message}");
                    throw new ExternalServiceException(contentResult?.Message ?? GENERIC_FAIL_MESSAGE, apiRequestSource, response.StatusCode, JsonSerializer.Serialize(contentResult));
                }

                return new OutputIPGeolocationResultDto()
                {
                    Region = contentResult.RegionName,
                    City = contentResult.City,
                    Continent = contentResult.Continent,
                    Country = contentResult.Country,
                    IsHosting = contentResult.Hosting,
                    IsMobile = contentResult.Mobile,
                    IsProxy = contentResult.Proxy,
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
