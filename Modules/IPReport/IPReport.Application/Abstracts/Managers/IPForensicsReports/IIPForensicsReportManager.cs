using IPReport.Core.Entities.IPForensicsReports;
using SharedKernel.Application.DTOs.Paginations.Input;
using SharedKernel.Application.DTOs.Paginations.Outputs;
using SharedKernel.Application.Managers.Abstracts;

namespace IPReport.Application.Abstracts.Managers.IPForensicsReports
{
    /// <summary>
    /// The contract which defines application level operations for querying and managing IPForensicsReport type
    /// </summary>
    public partial interface IIPForensicsReportManager : IManagerBase<IPForensicsReport, long>
    {
        /// <summary>
        /// Queries the paginated IPForensicsReport list by the provided pagination input.
        /// </summary>
        /// <param name="paginationRequestDto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<OutputPaginatedResultDto<IPForensicsReport>> GetPaginatedListAsync(InputPaginationRequestDto paginationRequestDto, CancellationToken cancellationToken = default);

    }
}
