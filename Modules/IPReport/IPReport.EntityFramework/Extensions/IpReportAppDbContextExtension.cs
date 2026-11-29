using IPReport.Core.Entities;
using IPReport.Core.Entities.IPForensicsReports;
using IPReport.EntityFramework.EntityFramework;
using IPReport.EntityFramework.Repositories.AppUsers;
using IPReport.EntityFramework.Repositories.IpReports;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Core.Repositories.Abstracts;

namespace IPReport.EntityFramework.Extensions;

public static class IpReportAppDbContextExtension
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddDbConfig(string connectionString)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

            services.AddDbContext<IpReportAppDbContext>(options => options.UseMySQL(connectionString));

            return services;
        }

        public IServiceCollection AddIPReportRepositoryDependencies()
        {
            services.AddScoped(typeof(IRepositoryBase<IPForensicsReport, long>), typeof(IPForensicsReportRepository));
            services.AddScoped(typeof(IRepositoryBase<AppUser, long>), typeof(AppUserRepository));
            return services;
        }
    }

}
