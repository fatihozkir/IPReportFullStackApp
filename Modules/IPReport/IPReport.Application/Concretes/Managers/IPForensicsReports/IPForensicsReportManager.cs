using IPReport.Application.Abstracts.Managers.IPForensicsReports;
using IPReport.Core.Entities.IPForensicsReports;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Application.Managers.Concretes;
using SharedKernel.Core.Repositories.Abstracts;

namespace IPReport.Application.Concretes.Managers.IPForensicsReports
{
    public partial class IPForensicsReportManager : ManagerBase<IPForensicsReport, long>, IIPForensicsReportManager
    {
        public IPForensicsReportManager(IRepositoryBase<IPForensicsReport, long> repository) : base(repository)
        {
        }

        public async Task<List<IPForensicsReport>> GetPaginatedListAsync(int skip = 0, int take = 20, CancellationToken cancellationToken = default)
        {
            if (take <= 0) throw new ArgumentException($"{nameof(take)} cannot be lower than or equal to 0!");
            if (skip < 0) throw new ArgumentException($"{nameof(skip)} cannot be lower than 0!");

            var query = GetQuery();
            var result = await query.OrderByDescending(x => x.CreatedDate).Skip(skip).Take(take).ToListAsync(cancellationToken);

            return result;
        }
    }
}
