using IPReport.Application.Concretes.Managers;
using IPReport.Application.Concretes.Services.Commands;
using IPReport.Application.Concretes.Services.Queries;
using IPReport.Application.Shared.Abstracts.Commands;
using IPReport.Application.Shared.Abstracts.Managers;
using IPReport.Application.Shared.Abstracts.Queries;
using IPReport.EntityFramework.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace IPReport.Web.Core.Extensions
{
    public static class IPReportWebCoreConfigurationExtension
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
                services.AddControllers().AddApplicationPart(typeof(ServiceCollection).Assembly);
                return services;
            }

            private IServiceCollection AddIPReportDbConfig(string connectionString)
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

                services.AddDbConfig(connectionString);
                return services;
            }

            private IServiceCollection AddQueryServices()
            {
                services.AddScoped<IAppUserQueryAppService, AppUserQueryAppService>();

                return services;
            }

            private IServiceCollection AddCommandServices()
            {
                services.AddScoped<IAppUserCommandAppService, AppUserCommandAppService>();
                return services;
            }

            private IServiceCollection AddManagers()
            {
                services.AddScoped<IAppUserManager, AppUserManager>();
                return services;
            }

            private IServiceCollection AddIPReportServiceDependencies()
            {
                services.AddManagers();
                services.AddCommandServices();
                services.AddQueryServices();
                return services;
            }


        }
    }

}
