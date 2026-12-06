using IPReport.Application.Shared.DTOs.IPForensicsReports.Outputs;
using SharedKernel.Application.DTOs.Paginations.Input;
using SharedKernel.Application.DTOs.Paginations.Outputs;

namespace IPReport.Application.Shared.Abstracts.Queries.IPForensics
{
    /// <summary>
    /// The contract which defines the application level query orchestration for the IPForensicsReport type
    /// </summary>
    public partial interface IIPForensicsReportQueryAppService
    {
        /// <summary>
        /// Contract for querying the paginated IPForensicsReport list by the provided pagination input.
        /// </summary>
        /// <param name="inputPaginationRequestDto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<OutputPaginatedResultDto<OutputIPForensicsReportDto>> GetPaginatedReportsAsync(InputPaginationRequestDto inputPaginationRequestDto, CancellationToken cancellationToken = default);

        /// <summary>
        /// Contract for querying the IPForensicsReport by the provided IPForensicsReport id.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<OutputIPForensicsReportDto?> GetByIdAsync(long id, CancellationToken cancellationToken);
    }
}
