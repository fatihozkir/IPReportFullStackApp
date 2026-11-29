using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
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
                services.TryAddTransient<IDataSecurityService, DataSecurityService>();

                services.TryAddTransient(typeof(IPasswordHasher<>), typeof(PasswordHasher<>));
                services.TryAddTransient(typeof(IPasswordSecurityService<>), typeof(PasswordSecurityService<>));
                return services;
            }
        }
    }
}
