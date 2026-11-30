using IPReport.EntityFramework.Extensions;
using IPReport.ExternalServices.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IPReport.Web.Core.Extensions
{
    public static class IPReportWebCoreConfigurationExtension
    {
        extension(IServiceCollection services)
        {
            public IServiceCollection AddIPReportModuleDependencies(IConfiguration configuration, string connectionString)
            {
                services.AddIPReportDbConfig(connectionString);
                services.AddIPReportRepositoryDependencies();
                
                services.AddIPReportServiceDependencies();
                services.AddIPReportExternalServiceConfigurations(configuration);

                services.AddIPReportControllers();

                return services;
            }

            private IServiceCollection AddIPReportControllers()
            {
                services.AddControllers().AddApplicationPart(typeof(IPReportWebCoreConfigurationExtension).Assembly);
                return services;
            }

            private IServiceCollection AddIPReportDbConfig(string connectionString)
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

                services.AddIPReportDbContext(connectionString);
                return services;
            }

            private IServiceCollection AddIPReportServiceDependencies()
            {
                services.AddManagers();
                services.AddQueryServices();
                services.AddCommandServices();
                return services;
            }

            private IServiceCollection AddManagers()
            {
                return services;
            }

            private IServiceCollection AddQueryServices()
            {
                return services;
            }

            private IServiceCollection AddCommandServices()
            {
                return services;
            }

           


        }
    }

}
