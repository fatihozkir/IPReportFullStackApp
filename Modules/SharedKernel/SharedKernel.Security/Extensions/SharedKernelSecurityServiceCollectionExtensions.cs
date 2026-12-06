using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SharedKernel.Security.Options.Security;
using SharedKernel.Security.Services.Tokens.Abstracts;
using SharedKernel.Security.Services.Tokens.Concretes;
using SharedKernel.Security.Services.Data.Abstract;
using SharedKernel.Security.Services.Data.Concretes;
using SharedKernel.Security.Services.Passwords.Abstract;
using SharedKernel.Security.Services.Passwords.Concretes;

namespace SharedKernel.Security.Extensions
{
    /// <summary>
    /// IServiceCollection extension which registers the shared security services and options
    /// </summary>
    public static class SharedKernelSecurityServiceCollectionExtensions
    {
        private const int KEY_SIZE_IN_BYTES = 32;
        extension(IServiceCollection services)
        {
            /// <summary>
            /// Adds the token, password and data security dependencies to the service collection
            /// </summary>
            /// <param name="configuration"></param>
            /// <returns>The configured service collection.</returns>
            public IServiceCollection AddSharedKernelSecurityConfigurations(IConfiguration configuration)
            {
                services.AddJwtSecurityConfig(configuration);
                services.AddRefreshTokenConfig(configuration);
                services.AddDataSecurityConfig(configuration);
                services.AddSharedKernelSecurityServicDependencies();
                return services;
            }

            private IServiceCollection AddSharedKernelSecurityServicDependencies()
            {
                services.TryAddSingleton<ITokenService, TokenService>();
                services.TryAddTransient<IDataSecurityService, DataSecurityService>();

                services.TryAddTransient(typeof(IPasswordHasher<>), typeof(PasswordHasher<>));
                services.TryAddTransient(typeof(IPasswordSecurityService<>), typeof(PasswordSecurityService<>));
                return services;
            }

            private IServiceCollection AddDataSecurityConfig(IConfiguration configuration)
            {
                services.AddOptions<DataSecurityOption>()
                    .Bind(configuration.GetRequiredSection(DataSecurityOption.SectionName))
                    .Validate(opt => IsValidBase64Key(opt.KeyBase64), $"KeyBase64 Data encryption key must be a valid Base64 encoded 32 byte key")
                    .ValidateOnStart();
                return services;
            }

            private IServiceCollection AddJwtSecurityConfig(IConfiguration configuration)
            {
                services.AddOptions<JwtSecurityOption>()
                    .Bind(configuration.GetRequiredSection(JwtSecurityOption.SectionName))
                    .Validate(option => !string.IsNullOrWhiteSpace(option.Issuer), "Jwt issuer cannot be null empty or whitespace!")
                    .Validate(option => !string.IsNullOrWhiteSpace(option.Audience), "Jwt cannot be null empty or whitespace!")
                    .Validate(option => IsValidBase64Key(option.SigningKeyBase64), "Jwt signing key must be a Base64 encoded 32 byte key.")
                    .Validate(option => option.AccessTokenLifetimeInMinutes > 0, "Access token lifetime must be greater than zero.")
                    .ValidateOnStart();


                return services;
            }

            private IServiceCollection AddRefreshTokenConfig(IConfiguration configuration)
            {
                services.AddOptions<RefreshTokenSecurityOption>()
                    .Bind(configuration.GetRequiredSection(RefreshTokenSecurityOption.SectionName))
                    .Validate(option => option.LifetimeInDays > 0, "Refresh token lifetime must be greater than zero.")
                    .ValidateOnStart();

                return services;
            }
        }

        private static bool IsValidBase64Key(string? keyBase64)
        {
            if (string.IsNullOrWhiteSpace(keyBase64))
            {
                return false;
            }

            Span<byte> keyBuffer = stackalloc byte[KEY_SIZE_IN_BYTES];
            var isDecoded = Convert.TryFromBase64String(keyBase64, keyBuffer, out int bytesWritten);
            return isDecoded && bytesWritten == KEY_SIZE_IN_BYTES;

        }
    }
}
