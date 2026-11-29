using IPReport.Core.Entities;
using IPReport.EntityFramework.EntityFramework;
using SharedKernel.EntityFramework.Repositories.Concretes;

namespace IPReport.EntityFramework.Repositories.AppUsers
{
    public partial class AppUserRepository : RepositoryBase<AppUser, long, IpReportAppDbContext>
    {
        public AppUserRepository(IpReportAppDbContext dbContext) : base(dbContext)
        {
        }
    }
}
