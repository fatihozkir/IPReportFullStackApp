using IPReport.Application.Shared.Abstracts.ExternalServices.AbuseAPIDB;
using IPReport.ExternalServices.Clients.AbuseAPIDB;
using IPReport.ExternalServices.Options.AbuseAPIDB;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SharedKernel.Application.Utils.Validations;
using System.Net.Http.Headers;

namespace IPReport.ExternalServices.Extensions
{
    /// <summary>
    /// IServiceCollection extension which registers the AbuseIPDB external service client and configuration
    /// </summary>
    public static partial class IPReportExternalServiceExtension
    {
        extension(IServiceCollection services)
        {
            private IServiceCollection AddAbuseAPIDBExternalServiceConfigurations(IConfiguration configuration)
            {
                services.AddAbuseAPIDBExternalServiceConfig(configuration);
                services.ConfigureAbuseAPIDBClient();
                return services;
            }
            private IServiceCollection AddAbuseAPIDBExternalServiceConfig(IConfiguration configuration)
            {
                services.AddOptions<AbuseAPIDBOption>()
                    .Bind(configuration.GetRequiredSection(AbuseAPIDBOption.SectionName))
                     .Validate(opt => ValidationRules.IsValidUrl(opt.BaseUrl), $"BaseUrl is not a valid url")
                      .Validate(opt => !string.IsNullOrWhiteSpace(opt.Version), $"Version cannot be null empty or whitespace!")
                      .Validate(opt => !string.IsNullOrWhiteSpace(opt.ApiKey), $"ApiKey cannot be null empty or whitespace!")
                      .ValidateOnStart();
                return services;
            }

            private IServiceCollection ConfigureAbuseAPIDBClient()
            {
                services.AddHttpClient<IAbuseAPIDBClient, AbuseAPIDBClient>((serviceProvider, httpClient) =>
                {
                    var options = serviceProvider.GetRequiredService<IOptions<AbuseAPIDBOption>>().Value;
                    if (options == null) throw new NullReferenceException($"{nameof(AbuseAPIDBOption)} could not be found.");

                    httpClient.BaseAddress = new Uri($"{options.BaseUrl}/{options.Version}/", UriKind.Absolute);
                   
                    httpClient.DefaultRequestHeaders.Add("Key", options.ApiKey);
                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    httpClient.Timeout = TimeSpan.FromSeconds(15);
                });
                return services;
            }
        }
    }
}
