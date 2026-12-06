using IPReport.Application.Abstracts.Managers.IPForensicsReports;
using IPReport.Core.Entities.IPForensicsReports;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Application.DTOs.Paginations.Input;
using SharedKernel.Application.DTOs.Paginations.Outputs;
using SharedKernel.Application.Managers.Concretes;
using SharedKernel.Core.Repositories.Abstracts;

namespace IPReport.Application.Concretes.Managers.IPForensicsReports
{
    /// <summary>
    /// The concrete class which implements the application level operations for querying and managing IPForensicsReport type
    /// </summary>
    public partial class IPForensicsReportManager : ManagerBase<IPForensicsReport, long>, IIPForensicsReportManager
    {
        /// <summary>
        /// Constructs the GenericRepository for the IPForensicsReport domain entity and the provided primary key.
        /// </summary>
        /// <param name="repository"></param>
        public IPForensicsReportManager(IRepositoryBase<IPForensicsReport, long> repository) : base(repository)
        {
        }

        /// <summary>
        /// Queries the paginated IPForensicsReport list by the provided pagination input.
        /// </summary>
        /// <param name="paginationRequestDto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task<OutputPaginatedResultDto<IPForensicsReport>> GetPaginatedListAsync(InputPaginationRequestDto paginationRequestDto, CancellationToken cancellationToken = default)
        {
            if (paginationRequestDto.PageSize <= 0) throw new ArgumentException($"{nameof(paginationRequestDto.PageSize)} cannot be lower than or equal to 0!");
            if (paginationRequestDto.PageIndex < 0) throw new ArgumentException($"{nameof(paginationRequestDto.PageIndex)} cannot be lower than 0!");

            var query = GetQuery().AsNoTracking();
            var totalCount = await query.CountAsync();
            var skip = paginationRequestDto.PageIndex * paginationRequestDto.PageSize;

            var queryResult = await query.OrderByDescending(x => x.CreatedDate).Skip(skip).Take(paginationRequestDto.PageSize).ToListAsync(cancellationToken);
            var result = new OutputPaginatedResultDto<IPForensicsReport>()
            {
                Items = queryResult,
                PageSize = paginationRequestDto.PageSize,
                PageIndex = paginationRequestDto.PageIndex,
                TotalCount = totalCount
            };

            return result;
        }
    }
}
