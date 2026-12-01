using IPReport.Application.Shared.DTOs.IPForensicsReports.Outputs;

namespace IPReport.Application.Shared.Abstracts.Queries.IPForensics
{
    public partial interface IIPForensicsReportQueryAppService
    {
        Task<List<OutputIPForensicsReportDto>> GetPaginatedReportsAsync(int skip = 0, int take = 20, CancellationToken cancellationToken = default);
        Task<OutputIPForensicsReportDto?> GetByIdAsync(long id, CancellationToken cancellationToken);
    }
}
