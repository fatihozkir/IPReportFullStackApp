using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IPReport.ExternalServices.Extensions
{
    /// <summary>
    /// IServiceCollection extension which registers the external services used by the IPReport module
    /// </summary>
    public static partial class IPReportExternalServiceExtension
    {
        extension(IServiceCollection services)
        {
            /// <summary>
            /// Adds the IP-API and AbuseIPDB external service dependencies to the service collection
            /// </summary>
            /// <param name="configuration"></param>
            /// <returns>The configured service collection.</returns>
            public IServiceCollection AddIPReportExternalServiceConfigurations(IConfiguration configuration)
            {
                services.AddIPAPIExternalServiceConfigurations(configuration);
                services.AddAbuseAPIDBExternalServiceConfigurations(configuration);
                return services;
            }

        }
    }
}
