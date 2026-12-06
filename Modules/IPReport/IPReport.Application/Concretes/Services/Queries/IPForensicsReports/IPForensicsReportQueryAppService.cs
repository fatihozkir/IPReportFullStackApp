using IPReport.Application.Abstracts.Managers.IPForensicsReports;
using IPReport.Application.Shared.Abstracts.Queries.IPForensics;
using IPReport.Application.Shared.DTOs.IPForensicsReports.Outputs;
using IPReport.Core.Entities.IPForensicsReports;
using Microsoft.Extensions.Logging;
using SharedKernel.Application.DTOs.Paginations.Input;
using SharedKernel.Application.DTOs.Paginations.Outputs;
using SharedKernel.Security.Services.Data.Abstract;
using System.Security.Cryptography;
using System.Text.Json;

namespace IPReport.Application.Concretes.Services.Queries.IPForensicsReports
{
    /// <summary>
    /// The concrete class which implements the application level query orchestration for the IPForensicsReport type
    /// </summary>
    public partial class IPForensicsReportQueryAppService : IIPForensicsReportQueryAppService
    {
        private readonly IIPForensicsReportManager _ipForensicsReportManager;
        private readonly IDataSecurityService _dataSecurityService;
        private readonly ILogger<IPForensicsReportQueryAppService> _logger;

        public IPForensicsReportQueryAppService(
            IIPForensicsReportManager ipForensicsReportManager,
            IDataSecurityService dataSecurityService,
            ILogger<IPForensicsReportQueryAppService> logger)
        {
            _ipForensicsReportManager = ipForensicsReportManager;
            _dataSecurityService = dataSecurityService;
            _logger = logger;
        }

        /// <summary>
        /// Gets the IPForensicsReport by the provided IPForensicsReport id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task<OutputIPForensicsReportDto?> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            if (id <= 0) throw new ArgumentException($"{nameof(id)} cannot be lower than or equal to 0!");

            var report = await _ipForensicsReportManager.GetByIdAsync(id, cancellationToken);
            if (report == null) return null;

            try
            {
                var decryptedReport = _dataSecurityService.Decrypt(report.EncryptedReport, report.EncryptionContextId.ToString());
                var mappedResult = JsonSerializer.Deserialize<OutputIPForensicsReportDto>(decryptedReport);
                if (mappedResult == null) return null;

                mappedResult.Id = report.Id;
                mappedResult.CreatedDate = report.CreatedDate;

                return mappedResult;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Report Id: {ReportId}'s encrypted payload is invalid.", id);
                return null;
            }
            
        }

        /// <summary>
        /// Gets the paginated IPForensicsReport list by the provided pagination input
        /// </summary>
        /// <param name="inputPaginationRequestDto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<OutputPaginatedResultDto<OutputIPForensicsReportDto>> GetPaginatedReportsAsync(InputPaginationRequestDto inputPaginationRequestDto, CancellationToken cancellationToken = default)
        {
            var reports = await _ipForensicsReportManager.GetPaginatedListAsync(inputPaginationRequestDto, cancellationToken);

            var decryptedList = new List<OutputIPForensicsReportDto>();
            foreach (var item in reports.Items)
            {
                try
                {
                    var decryptedResult = _dataSecurityService.Decrypt(item.EncryptedReport, item.EncryptionContextId.ToString());
                    var mappedResult = JsonSerializer.Deserialize<OutputIPForensicsReportDto>(decryptedResult);
                    if (mappedResult == null) continue;

                    mappedResult.Id = item.Id;
                    mappedResult.CreatedDate = item.CreatedDate;

                    decryptedList.Add(mappedResult);
                }
                catch(Exception ex)
                {
                    _logger.LogWarning(ex, "Report Id: {ReportId}'s encrypted payload is invalid.", item.Id);
                    continue;
                }
            }

            return new OutputPaginatedResultDto<OutputIPForensicsReportDto>
            {
                Items = decryptedList,
                PageIndex = reports.PageIndex,
                PageSize = reports.PageSize,
                TotalCount = reports.TotalCount,
            };

        }

    }
}
