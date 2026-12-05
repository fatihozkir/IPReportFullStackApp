using Auth.Application.Concretes.Managers;
using Auth.Application.Concretes.Services.Commands;
using Auth.Application.Concretes.Services.Queries;
using Auth.Application.Shared.Abstracts.Commands;
using Auth.Application.Abstracts.Managers;
using Auth.Application.Shared.Abstracts.Queries;
using Auth.EntityFramework.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace Auth.Web.Core.Extensions
{
    /// <summary>
    /// IServiceCollection extension which registers the Authentication module dependencies
    /// </summary>
    public static class AuthWebCoreConfigurationExtension
    {
        extension(IServiceCollection services)
        {
            /// <summary>
            /// Adds the Authentication database, repository, application service and controller dependencies
            /// </summary>
            /// <param name="connectionString"></param>
            /// <returns>The configured service collection.</returns>
            public IServiceCollection AddAuthModuleDependencies(string connectionString)
            {
                services.AddAuthDbConfig(connectionString);
                services.AddAuthRepositoryDependencies();
                services.AddServiceDependencies();

                services.AddAuthControllers();

                return services;
            }

            private IServiceCollection AddAuthControllers()
            {
                services.AddControllers().AddApplicationPart(typeof(AuthWebCoreConfigurationExtension).Assembly);
                return services;
            }

            private IServiceCollection AddAuthDbConfig(string connectionString)
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

                services.AddAuthDbContext(connectionString);
                return services;
            }

            private IServiceCollection AddServiceDependencies()
            {
                services.AddManagers();
                services.AddQueryServices();
                services.AddCommandServices();
                return services;
            }

            private IServiceCollection AddManagers()
            {
                services.AddScoped<IAppUserManager, AppUserManager>();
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
        }
    }

}
