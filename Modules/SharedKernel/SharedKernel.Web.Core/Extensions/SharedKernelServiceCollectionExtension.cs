using Asp.Versioning;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Scalar.AspNetCore;
using SharedKernel.Security.Extensions;

namespace SharedKernel.Web.Core.Extensions
{
    public static class SharedKernelServiceCollectionExtension
    {
        extension(IServiceCollection services)
        {
            public IServiceCollection AddSharedKernelWebCoreConfigurations(IConfiguration configuration)
            {
                services.AddSharedKernelApiVersioning();
                services.AddSharedKernelSecurityConfigurations(configuration);
                return services;
            }
            private IServiceCollection AddSharedKernelApiVersioning()
            {
                services.AddApiVersioning(cfg =>
                {
                    cfg.ReportApiVersions = true;
                    cfg.ApiVersionReader = new UrlSegmentApiVersionReader();
                }).AddMvc().AddApiExplorer(cfg =>
                {
                    cfg.GroupNameFormat = "'v'VVV";
                    cfg.SubstituteApiVersionInUrl = true;
                }).AddOpenApi(opt =>
                {
                    opt.Document.AddScalarTransformers();
                });
                return services;
            }
        }
    }
}
