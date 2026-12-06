using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Scalar.AspNetCore;

namespace SharedKernel.Web.Core.Extensions
{
    /// <summary>
    /// WebApplication extension which configures the shared web API middleware and development documentation
    /// </summary>
    public static class SharedKernelWebAppConfigurationExtension
    {
        extension(WebApplication app)
        {
            /// <summary>
            /// Configures global exception handling and the development OpenAPI endpoints
            /// </summary>
            /// <returns>The configured web application.</returns>
            public WebApplication SharedKernelConfigureWebAPI()
            {
                app.UseExceptionHandler();

                if (app.Environment.IsDevelopment())
                {
                    app.MapOpenApi().WithDocumentPerVersion().AllowAnonymous();
                    app.MapScalarApiReference(opt =>
                    {
                        opt.AddPreferredSecuritySchemes(JwtBearerDefaults.AuthenticationScheme);

                        var descriptions = app.DescribeApiVersions();
                        var count = descriptions.Count;

                        for (int i = 0; i < count; i++)
                        {
                            var description = descriptions[i];
                            var groupName = description.GroupName;
                            opt.AddDocument(documentName: groupName, title: groupName, isDefault: i == count - 1);
                        }
                    }).AllowAnonymous();
                }

                return app;
            }
        }
    }
}
