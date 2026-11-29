using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IPReport.ExternalServices.Extensions
{
    public static partial class IPReportExternalServiceExtension
    {
        extension(IServiceCollection services)
        {
            public IServiceCollection AddIPReportExternalServiceConfigurations(IConfiguration configuration)
            {
                services.AddIPAPIExternalServiceConfigurations(configuration);
                services.AddAbuseAPIDBExternalServiceConfigurations(configuration);
                return services;
            }

        }
    }
}
