using IPReport.Core.Entities.IPForensicsReports;
using IPReport.EntityFramework.EntityFramework;
using SharedKernel.EntityFramework.Repositories.Concretes;

namespace IPReport.EntityFramework.Repositories.IpReports
{
    /// <summary>
    /// The concrete Entity Framework repository which manages IPForensicsReport persistence through the IpReportAppDbContext.
    /// </summary>
    public partial class IPForensicsReportRepository : RepositoryBase<IPForensicsReport, long, IpReportAppDbContext>
    {
        /// <summary>
        /// Constructs the repository for the IPForensicsReport entity with the provided IpReportAppDbContext.
        /// </summary>
        /// <param name="dbContext"></param>
        public IPForensicsReportRepository(IpReportAppDbContext dbContext) : base(dbContext)
        {
        }
    }
}
