using IPReport.Core.Entities.IPForensicsReports;
using SharedKernel.Application.DTOs.Paginations.Input;
using SharedKernel.Application.DTOs.Paginations.Outputs;
using SharedKernel.Application.Managers.Abstracts;

namespace IPReport.Application.Abstracts.Managers.IPForensicsReports
{
    public partial interface IIPForensicsReportManager : IManagerBase<IPForensicsReport, long>
    {
        Task<OutputPaginatedResultDto<IPForensicsReport>> GetPaginatedListAsync(InputPaginationRequestDto paginationRequestDto, CancellationToken cancellationToken = default);

    }
}
