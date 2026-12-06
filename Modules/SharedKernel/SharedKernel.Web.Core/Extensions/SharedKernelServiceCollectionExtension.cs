using Asp.Versioning;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using SharedKernel.Application.Security.Users;
using SharedKernel.Security.Extensions;
using SharedKernel.Security.Options.Security;
using SharedKernel.Web.Core.ExceptionHandling;
using SharedKernel.Web.Core.Security.Users;
using System.Text;

namespace SharedKernel.Web.Core.Extensions
{
    /// <summary>
    /// IServiceCollection extension which registers the shared web API dependencies
    /// </summary>
    public static partial class SharedKernelServiceCollectionExtension
    {
        extension(IServiceCollection services)
        {
            /// <summary>
            /// Adds exception handling, validation, API versioning, authentication and current user dependencies
            /// </summary>
            /// <param name="configuration"></param>
            /// <returns>The configured service collection.</returns>
            public IServiceCollection AddSharedKernelWebCoreConfigurations(IConfiguration configuration)
            {
                services.AddProblemDetails();
                services.AddExceptionHandler<GlobalExceptionHandler>();

                services.ConfigureValidationErrorResultHandling();
                services.AddSharedKernelApiVersioning();
                services.AddSharedKernelSecurityConfigurations(configuration);
                services.AddSharedKernelJwtAuthentication();
                services.AddCurrentUser();
                return services;
            }

            private IServiceCollection AddSharedKernelJwtAuthentication()
            {
                services
                    .AddAuthorization()
                    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                    .AddJwtBearer();

                services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
                    .Configure<IOptions<JwtSecurityOption>>((bearerOptions, jwtOptionsAccessor) =>
                        {
                            var jwtOptions = jwtOptionsAccessor.Value;

                            var signingKeyBytes = Convert.FromBase64String(jwtOptions.SigningKeyBase64);

                            bearerOptions.MapInboundClaims = false;

                            bearerOptions.TokenValidationParameters = new TokenValidationParameters
                            {
                                ValidateIssuer = true,
                                ValidIssuer = jwtOptions.Issuer,

                                ValidateAudience = true,
                                ValidAudience = jwtOptions.Audience,

                                ValidateIssuerSigningKey = true,
                                IssuerSigningKey = new SymmetricSecurityKey(signingKeyBytes),

                                ValidateLifetime = true,
                                RequireExpirationTime = true,
                                RequireSignedTokens = true,

                                ValidAlgorithms = [SecurityAlgorithms.HmacSha256],

                                ClockSkew = TimeSpan.FromSeconds(30),

                                NameClaimType = JwtRegisteredClaimNames.Sub
                            };
                        });

                services.AddAuthorizationBuilder()
                        .SetFallbackPolicy(new AuthorizationPolicyBuilder()
                        .RequireAuthenticatedUser()
                        .RequireClaim(JwtRegisteredClaimNames.Sub)
                        .Build());

                return services;
            }

            private IServiceCollection AddCurrentUser()
            {
                services.AddHttpContextAccessor();

                services.AddScoped<ICurrentUser, HttpCurrentUser>();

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
                }).AddOpenApi(options =>
                {
                    options.Document.AddScalarTransformers();

                    options.Document.AddDocumentTransformer(
                        (document, context, cancellationToken) =>
                        {
                            document.Components ??= new OpenApiComponents();
                            document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();

                            document.Components.SecuritySchemes[JwtBearerDefaults.AuthenticationScheme] = new OpenApiSecurityScheme
                            {
                                Type = SecuritySchemeType.Http,
                                Scheme = "bearer",
                                BearerFormat = "JWT",
                                In = ParameterLocation.Header
                            };

                            return Task.CompletedTask;
                        });

                    options.Document.AddOperationTransformer(
                        (operation, context, cancellationToken) =>
                        {
                            var allowsAnonymous = context.Description
                                .ActionDescriptor
                                .EndpointMetadata
                                .OfType<IAllowAnonymous>()
                                .Any();

                            if (allowsAnonymous || context.Document == null)
                            {
                                return Task.CompletedTask;
                            }

                            operation.Security ??= [];

                            operation.Security.Add(new OpenApiSecurityRequirement
                            {
                                [new OpenApiSecuritySchemeReference(JwtBearerDefaults.AuthenticationScheme, context.Document)] = []
                            });

                            return Task.CompletedTask;
                        });
                });
                return services;
            }
        }
    }
}
