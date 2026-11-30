using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SharedKernel.Security.Options.Security;
using SharedKernel.Security.Services.Data.Abstract;
using SharedKernel.Security.Services.Data.Concretes;
using SharedKernel.Security.Services.Passwords.Abstract;
using SharedKernel.Security.Services.Passwords.Concretes;

namespace SharedKernel.Security.Extensions
{
    public static class SharedKernelSecurityServiceCollectionExtensions
    {
        private static int BUFFER_SIZE = 32;
        extension(IServiceCollection services)
        {
            public IServiceCollection AddSharedKernelSecurityConfigurations(IConfiguration configuration)
            {
                services.AddDataSecurityConfig(configuration);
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

            private IServiceCollection AddDataSecurityConfig(IConfiguration configuration)
            {
                services.AddOptions<DataSecurityOption>()
                    .Bind(configuration.GetRequiredSection(DataSecurityOption.SectionName))
                    .Validate(opt => IsValidEncryptionKey(opt.KeyBase64), $"KeyBase64 Data encryption key must be a valid Base64 encoded 32 byte key")
                    .ValidateOnStart();
                return services;
            }
        }

        private static bool IsValidEncryptionKey(string? keyBase64)
        {
            if (string.IsNullOrWhiteSpace(keyBase64))
            {
                return false;
            }

            Span<byte> keyBuffer = stackalloc byte[BUFFER_SIZE];
            var isDecoded = Convert.TryFromBase64String(keyBase64, keyBuffer, out int bytesWritten);
            return isDecoded && bytesWritten == BUFFER_SIZE;

        }
    }
}
