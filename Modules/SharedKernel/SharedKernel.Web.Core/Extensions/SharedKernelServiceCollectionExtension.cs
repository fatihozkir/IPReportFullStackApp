using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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
                services.ConfigureValidationErrorResultHandling();
                services.AddSharedKernelApiVersioning();
                services.AddSharedKernelSecurityConfigurations(configuration);

                return services;
            }

            private IServiceCollection ConfigureValidationErrorResultHandling()
            {
                services.PostConfigure<ApiBehaviorOptions>(options =>
                {
                    options.InvalidModelStateResponseFactory = context =>
                    {
                        var problemDetails = new ValidationProblemDetails(context.ModelState)
                        {
                            Status = StatusCodes.Status422UnprocessableEntity,
                            Title = "One or more validation error occurred"
                        };

                        return new UnprocessableEntityObjectResult(problemDetails)
                        {
                            ContentTypes = { "application/problem+json" }
                        };
                    };
                });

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
