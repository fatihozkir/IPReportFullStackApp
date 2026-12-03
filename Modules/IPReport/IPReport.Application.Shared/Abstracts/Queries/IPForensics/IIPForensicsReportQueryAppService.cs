using IPReport.Application.Shared.DTOs.IPForensicsReports.Outputs;
using SharedKernel.Application.DTOs.Paginations.Input;
using SharedKernel.Application.DTOs.Paginations.Outputs;

namespace IPReport.Application.Shared.Abstracts.Queries.IPForensics
{
    public partial interface IIPForensicsReportQueryAppService
    {
        Task<OutputPaginatedResultDto<OutputIPForensicsReportDto>> GetPaginatedReportsAsync(InputPaginationRequestDto inputPaginationRequestDto, CancellationToken cancellationToken = default);
        Task<OutputIPForensicsReportDto?> GetByIdAsync(long id, CancellationToken cancellationToken);
    }
}
