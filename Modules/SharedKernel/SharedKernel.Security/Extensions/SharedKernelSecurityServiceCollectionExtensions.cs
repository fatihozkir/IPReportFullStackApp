using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Security.Services.Data.Abstract;
using SharedKernel.Security.Services.Data.Concretes;
using SharedKernel.Security.Services.Passwords.Abstract;
using SharedKernel.Security.Services.Passwords.Concretes;

namespace SharedKernel.Security.Extensions
{
    public static class SharedKernelSecurityServiceCollectionExtensions
    {
        extension(IServiceCollection services)
        {
            public IServiceCollection AddSharedKernelSecurityConfigurations()
            {
                services.AddSharedKernelSecurityServicDependencies();
                return services;
            }

            private IServiceCollection AddSharedKernelSecurityServicDependencies()
            {
                services.AddTransient<IDataSecurityService, DataSecurityService>();
                services.AddTransient<IPasswordSecurityService, PasswordSecurityService>();
                return services;
            }
        }
    }
}
