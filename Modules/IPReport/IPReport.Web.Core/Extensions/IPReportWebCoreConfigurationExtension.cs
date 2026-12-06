using IPReport.Application.Abstracts.Managers.IPForensicsReports;
using IPReport.Application.Concretes.Managers.IPForensicsReports;
using IPReport.Application.Concretes.Services.Commands.IPForensicsReports;
using IPReport.Application.Concretes.Services.Queries.IPForensicsReports;
using IPReport.Application.Shared.Abstracts.Commands.IPForensics;
using IPReport.Application.Shared.Abstracts.Queries.IPForensics;
using IPReport.EntityFramework.Extensions;
using IPReport.ExternalServices.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IPReport.Web.Core.Extensions
{
    /// <summary>
    /// IServiceCollection extension which registers the IPReport module dependencies
    /// </summary>
    public static class IPReportWebCoreConfigurationExtension
    {
        extension(IServiceCollection services)
        {
            /// <summary>
            /// Adds the IPReport database, repository, application service, external service and controller dependencies
            /// </summary>
            /// <param name="configuration"></param>
            /// <param name="connectionString"></param>
            /// <returns>The configured service collection.</returns>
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
                services.AddScoped<IIPForensicsReportManager, IPForensicsReportManager>();
                return services;
            }

            private IServiceCollection AddQueryServices()
            {
                services.AddScoped<IIPForensicsReportQueryAppService, IPForensicsReportQueryAppService>();
                return services;
            }

            private IServiceCollection AddCommandServices()
            {
                services.AddScoped<IIPForensicsReportCommandAppService, IPForensicsReportCommandAppService>();
                return services;
            }

           


        }
    }

}
