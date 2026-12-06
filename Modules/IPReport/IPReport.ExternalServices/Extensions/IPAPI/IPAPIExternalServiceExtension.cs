using IPReport.Application.Shared.Abstracts.ExternalServices.IPAPI;
using IPReport.ExternalServices.Clients.IPAPI;
using IPReport.ExternalServices.Options.IPAPI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SharedKernel.Application.Utils.Validations;

namespace IPReport.ExternalServices.Extensions
{
    /// <summary>
    /// IServiceCollection extension which registers the IP-API external service client and configuration
    /// </summary>
    public static partial class IPReportExternalServiceExtension
    {
        extension(IServiceCollection services)
        {
            private IServiceCollection AddIPAPIExternalServiceConfigurations(IConfiguration configuration)
            {
                services.AddIPAPIExternalServiceConfig(configuration);
                services.ConfigureIPAPIClient();
                return services;
            }

            private IServiceCollection AddIPAPIExternalServiceConfig(IConfiguration configuration)
            {
                string[] supportedDataFormat = ["json"];

                services.AddOptions<IPAPIOption>()
                    .Bind(configuration.GetRequiredSection(IPAPIOption.SectionName))
                    .Validate(opt => ValidationRules.IsValidUrl(opt.BaseUrl), $"BaseUrl is not a valid url")
                    .Validate(opt => !string.IsNullOrWhiteSpace(opt.DataFormat), $"DataFormat cannot be null empty or whitespace!")
                    .Validate(opt => supportedDataFormat.Contains(opt.DataFormat, StringComparer.OrdinalIgnoreCase), $"Provided DataFormat is not supported. Supported formats are: {string.Join(",", supportedDataFormat)}")
                    .ValidateOnStart();
                return services;
            }

            private IServiceCollection ConfigureIPAPIClient()
            {
                services.AddHttpClient<IIPAPIClient, IPAPIClient>((serviceProvider, httpClient) =>
                {
                    var options = serviceProvider.GetRequiredService<IOptions<IPAPIOption>>().Value;
                    if (options == null) throw new NullReferenceException($"{nameof(IPAPIOption)} could not be found.");

                    httpClient.BaseAddress = new Uri($"{options.BaseUrl}/{options.DataFormat}/", UriKind.Absolute);
                    httpClient.Timeout = TimeSpan.FromSeconds(15);
                });
                return services;
            }

        }
    }
}
