using IPReport.Core.Entities;
using IPReport.Core.Entities.IPForensicsReports;
using Microsoft.EntityFrameworkCore;
using SharedKernel.EntityFramework.Extensions.Persistences;

namespace IPReport.EntityFramework.EntityFramework
{
    public sealed class IpReportAppDbContext : DbContext
    {
        public IpReportAppDbContext(DbContextOptions<IpReportAppDbContext> options) : base(options)
        {

        }
       
        public DbSet<IPForensicsReport> IPForensicsReports { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(IpReportAppDbContext).Assembly);

            //modelBuilder.Entity<IPForensicsReport>()
            //   .HasQueryFilter(
            //       "AppUserOwnershipFilter",
            //       report => report.AppUser_FK == CurrentAppUserId);

            modelBuilder.ValidatePrimaryKeyTypes();
        }
    }
}
