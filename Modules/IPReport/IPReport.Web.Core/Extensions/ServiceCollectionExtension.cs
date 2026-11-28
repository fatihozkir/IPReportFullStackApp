using IPReport.EntityFramework.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace IPReport.Web.Core.Extensions
{
    public static class ServiceCollectionExtension
    {
        extension(IServiceCollection services)
        {
            public IServiceCollection AddIPReportModuleDependencies(string connectionString)
            {
                services.AddIPReportDbConfig(connectionString);
                services.AddRepositoryDependencies();
                services.AddIPReportServiceDependencies();
                services.AddIPReportControllers();

                return services;
            }

            private IServiceCollection AddIPReportControllers()
            {

                return services;
            }

            private IServiceCollection AddIPReportDbConfig(string connectionString)
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

                services.AddDbConfig(connectionString);
                return services;
            }

            private IServiceCollection AddIPReportServiceDependencies()
            {
                return services;
            }

           
        }
    }
}
