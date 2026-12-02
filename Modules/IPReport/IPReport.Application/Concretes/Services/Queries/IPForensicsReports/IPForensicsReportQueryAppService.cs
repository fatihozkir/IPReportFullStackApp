using IPReport.Application.Abstracts.Managers.IPForensicsReports;
using IPReport.Application.Shared.Abstracts.Queries.IPForensics;
using IPReport.Application.Shared.DTOs.IPForensicsReports.Outputs;
using SharedKernel.Security.Services.Data.Abstract;
using System.Text.Json;

namespace IPReport.Application.Concretes.Services.Queries.IPForensicsReports
{
    public partial class IPForensicsReportQueryAppService : IIPForensicsReportQueryAppService
    {
        private readonly IIPForensicsReportManager _ipForensicsReportManager;
        private readonly IDataSecurityService _dataSecurityService;

        public IPForensicsReportQueryAppService(IIPForensicsReportManager ipForensicsReportManager, IDataSecurityService dataSecurityService)
        {
            _ipForensicsReportManager = ipForensicsReportManager;
            _dataSecurityService = dataSecurityService;
        }

        public async Task<OutputIPForensicsReportDto?> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            if (id <= 0) throw new ArgumentException($"{nameof(id)} cannot be lower than or equal to 0!");

            var report = await _ipForensicsReportManager.GetByIdAsync(id, cancellationToken);
            if (report == null) return null;

            var decryptedReport = _dataSecurityService.Decrypt(report.EncryptedReport, report.EncryptionContextId.ToString());
            var mappedResult = JsonSerializer.Deserialize<OutputIPForensicsReportDto>(decryptedReport);
            if (mappedResult == null) return null;

            mappedResult.Id = report.Id;
            mappedResult.CreatedDate = report.CreatedDate;

            return mappedResult;
        }

        public async Task<List<OutputIPForensicsReportDto>> GetPaginatedReportsAsync(int skip = 0, int take = 20, CancellationToken cancellationToken = default)
        {
            if (take <= 0) throw new ArgumentException($"{nameof(take)} cannot be lower than or equal to 0!");
            if (skip < 0) throw new ArgumentException($"{nameof(skip)} cannot be lower than 0!");

            var reports = await _ipForensicsReportManager.GetPaginatedListAsync(skip, take, cancellationToken);

            var decryptedList = new List<OutputIPForensicsReportDto>();
            foreach (var item in reports)
            {
                var decryptedResult = _dataSecurityService.Decrypt(item.EncryptedReport, item.EncryptionContextId.ToString());
                var mappedResult = JsonSerializer.Deserialize<OutputIPForensicsReportDto>(decryptedResult);
                if (mappedResult == null) continue;

                mappedResult.Id = item.Id;
                mappedResult.CreatedDate = item.CreatedDate;

                decryptedList.Add(mappedResult);
            }

            return decryptedList;

        }
    }
}
