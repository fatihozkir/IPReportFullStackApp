using IPReport.Application.Abstracts.Managers.IPForensicsReports;
using IPReport.Application.Shared.Abstracts.Commands.IPForensics;
using IPReport.Application.Shared.Abstracts.ExternalServices.AbuseAPIDB;
using IPReport.Application.Shared.Abstracts.ExternalServices.IPAPI;
using IPReport.Application.Shared.DTOs.IPForensicsReports.Inputs;
using IPReport.Application.Shared.DTOs.IPForensicsReports.Outputs;
using IPReport.Core.Entities.IPForensicsReports;
using SharedKernel.Security.Services.Data.Abstract;
using System.Text.Json;

namespace IPReport.Application.Concretes.Services.Commands.IPForensicsReports
{
    /// <summary>
    /// The concrete class which implements the application level command orchestration for the IPForensicsReport type
    /// </summary>
    public partial class IPForensicsReportCommandAppService : IIPForensicsReportCommandAppService
    {
        private readonly IIPForensicsReportManager _ipForensicsReportManager;
        private readonly IDataSecurityService _dataSecurityService;
        private readonly IAbuseAPIDBClient _abuseAPIDBClient;
        private readonly IIPAPIClient _ipAPIClient;
        private const string REPORT_GENERATION_ERROR_MESSAGE = "Report could not be created";
        public IPForensicsReportCommandAppService(IIPForensicsReportManager ipForensicsReportManager, IDataSecurityService dataSecurityService, IAbuseAPIDBClient abuseAPIDBClient, IIPAPIClient ipAPIClient)
        {
            _ipForensicsReportManager = ipForensicsReportManager;
            _dataSecurityService = dataSecurityService;
            _abuseAPIDBClient = abuseAPIDBClient;
            _ipAPIClient = ipAPIClient;
        }

        /// <summary>
        /// Generates the IPForensicsReport by the provided input.
        /// </summary>
        /// <param name="inputGenerateIPForensicsReportDto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public async Task<OutputIPForensicsReportDto?> GenerateReport(InputGenerateIPForensicsReportDto inputGenerateIPForensicsReportDto, CancellationToken cancellationToken)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(inputGenerateIPForensicsReportDto.IPAddress);
            if (inputGenerateIPForensicsReportDto.MaxAgeInDays <= 0 || inputGenerateIPForensicsReportDto.MaxAgeInDays > 365) throw new ArgumentOutOfRangeException($"{nameof(inputGenerateIPForensicsReportDto.MaxAgeInDays)} must be between 1 and 365");

            var encryptionContextId = Guid.NewGuid();

            var newReport = new IPForensicsReport()
            {
                EncryptionContextId = encryptionContextId,
            };

            var apiReportResult = await RequestClientReportsAsync(inputGenerateIPForensicsReportDto, cancellationToken);
            var serializedReport = JsonSerializer.Serialize(apiReportResult);
            if (string.IsNullOrWhiteSpace(serializedReport)) throw new InvalidOperationException(REPORT_GENERATION_ERROR_MESSAGE);

            var encryptedResult = _dataSecurityService.Encrypt(serializedReport, encryptionContextId.ToString());
            newReport.EncryptedReport = encryptedResult;

            var savedReport = await _ipForensicsReportManager.InsertAsync(newReport, cancellationToken);
            if (savedReport == null) throw new InvalidOperationException(REPORT_GENERATION_ERROR_MESSAGE);

            apiReportResult.Id = savedReport.Id;
            apiReportResult.CreatedDate = savedReport.CreatedDate;
            return apiReportResult;
        }

        private async Task<OutputIPForensicsReportDto> RequestClientReportsAsync(InputGenerateIPForensicsReportDto inputGenerateIPForensicsReportDto, CancellationToken cancellationToken)
        {
            var abuseAPIReport = _abuseAPIDBClient.GetAbuseReportAsync(inputGenerateIPForensicsReportDto.IPAddress, inputGenerateIPForensicsReportDto.MaxAgeInDays, cancellationToken);
            var ipGeoLocationReport = _ipAPIClient.GetGeoLocationAsync(inputGenerateIPForensicsReportDto.IPAddress, cancellationToken);

            try
            {
                await Task.WhenAll(abuseAPIReport, ipGeoLocationReport);

                var abuseReportResult = await abuseAPIReport;
                var ipGeolocationResult = await ipGeoLocationReport;

                return new OutputIPForensicsReportDto
                {
                    IPAddress = abuseReportResult?.IPAddress,
                    AbuseConfidenceScore = abuseReportResult?.AbuseConfidenceScore,
                    IsTor = abuseReportResult?.IsTor,
                    TotalReports = abuseReportResult?.TotalReports,
                    LastReportedDate = abuseReportResult?.LastReportedDate,

                    City = ipGeolocationResult?.City,
                    Continent = ipGeolocationResult?.Continent,
                    Country = ipGeolocationResult?.Country,
                    IsHosting = ipGeolocationResult?.IsHosting,
                    IsMobile = ipGeolocationResult?.IsMobile,
                    IsProxy = ipGeolocationResult?.IsProxy,
                    Region = ipGeolocationResult?.Region
                };
            }
            catch (Exception)
            {
                throw;
            }



        }
    }
}
