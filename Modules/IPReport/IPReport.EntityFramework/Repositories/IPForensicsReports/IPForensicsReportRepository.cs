using IPReport.Core.Entities.IPForensicsReports;
using IPReport.EntityFramework.EntityFramework;
using SharedKernel.EntityFramework.Repositories.Concretes;

namespace IPReport.EntityFramework.Repositories.IpReports
{
    public partial class IPForensicsReportRepository : RepositoryBase<IPForensicsReport, long, IpReportAppDbContext>
    {
        public IPForensicsReportRepository(IpReportAppDbContext dbContext) : base(dbContext)
        {
        }
    }
}
