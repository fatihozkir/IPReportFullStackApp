using IPReport.Core.Entities.IPForensicsReports;
using IPReport.EntityFramework.EntityFramework;
using IPReport.EntityFramework.Repositories.IpReports;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Core.Repositories.Abstracts;

namespace IPReport.EntityFramework.Extensions;

/// <summary>
/// IPReport module's IServiceCollection extension
/// </summary>
public static class IpReportAppDbContextExtension
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Adds the IPReport database context dependency to the service collection
        /// </summary>
        /// <param name="connectionString"></param>
        /// <returns>The configured service collection.</returns>
        public IServiceCollection AddIPReportDbContext(string connectionString)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

            services.AddDbContext<IpReportAppDbContext>(options => options.UseMySQL(connectionString));

            return services;
        }

        /// <summary>
        /// Adds the IPReport repository dependencies to the service collection.
        /// </summary>
        /// <returns>The configured service collection.</returns>
        public IServiceCollection AddIPReportRepositoryDependencies()
        {
            services.AddScoped(typeof(IRepositoryBase<IPForensicsReport, long>), typeof(IPForensicsReportRepository));
            return services;
        }
    }

}
