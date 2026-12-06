using IPReport.Core.Entities.IPForensicsReports;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Application.Security.Users;
using SharedKernel.EntityFramework.Extensions.Persistences;

namespace IPReport.EntityFramework.EntityFramework
{
    /// <summary>
    /// Database context file of the IPReport module which applies the current user ownership and query filtering
    /// </summary>
    public sealed class IpReportAppDbContext : DbContext
    {
        private readonly ICurrentUser _currentUser;
        public IpReportAppDbContext(DbContextOptions<IpReportAppDbContext> options, ICurrentUser currentUser) : base(options)
        {
            ArgumentNullException.ThrowIfNull(currentUser);
            _currentUser = currentUser;
        }
        private long CurrentUserId => _currentUser.IsAuthenticated ? _currentUser.UserId : 0;
        public DbSet<IPForensicsReport> IPForensicsReports { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(IpReportAppDbContext).Assembly);

            modelBuilder.Entity<IPForensicsReport>().HasQueryFilter(x => x.AppUser_FK == CurrentUserId);
            modelBuilder.ValidatePrimaryKeyTypes();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ApplyCurrentUserOwnership();

            return base.SaveChangesAsync(cancellationToken);
        }

        private void ApplyCurrentUserOwnership()
        {
            if (!_currentUser.IsAuthenticated)
            {
                throw new UnauthorizedAccessException("An authenticated user is required to modify report data");
            }

            var reportEntries = ChangeTracker.Entries<IPForensicsReport>();

            foreach (var entry in reportEntries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.AppUser_FK = CurrentUserId;
                    entry.Entity.CreatedDate = DateTime.UtcNow;
                    continue;
                }

                if (entry.State == EntityState.Modified || entry.State == EntityState.Deleted)
                {
                    if (entry.Entity.AppUser_FK != CurrentUserId)
                    {
                        throw new UnauthorizedAccessException($"The current user does not own this report.");
                    }

                    entry.Property(x => x.AppUser_FK).IsModified = false;
                }
            }
        }
    }
}
