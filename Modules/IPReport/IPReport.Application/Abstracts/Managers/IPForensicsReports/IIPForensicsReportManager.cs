using IPReport.Core.Entities.IPForensicsReports;
using SharedKernel.Application.Managers.Abstracts;

namespace IPReport.Application.Abstracts.Managers.IPForensicsReports
{
    public partial interface IIPForensicsReportManager : IManagerBase<IPForensicsReport, long>
    {
        Task<List<IPForensicsReport>> GetPaginatedListAsync(int skip = 0, int take = 20, CancellationToken cancellationToken = default);

    }
}
