using Auth.Core.Entities;
using Microsoft.EntityFrameworkCore;
using SharedKernel.EntityFramework.Extensions.Persistences;

namespace Auth.EntityFramework.EntityFramework
{
    /// <summary>
    /// Database context file of the Authentication module
    /// </summary>
    public sealed class AuthAppDbContext : DbContext
    {
        public AuthAppDbContext(DbContextOptions<AuthAppDbContext> options) : base(options)
        {

        }
        public DbSet<AppUser> AppUsers { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AuthAppDbContext).Assembly);

            modelBuilder.ValidatePrimaryKeyTypes();
        }
    }
}
