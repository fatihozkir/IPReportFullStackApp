
using Auth.Web.Core.Extensions;
using IPReport.Web.Core.Extensions;
using SharedKernel.Web.Core.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

builder.Services.AddSharedKernelWebCoreConfigurations(builder.Configuration);
builder.Services.AddAuthModuleDependencies(connectionString);
builder.Services.AddIPReportModuleDependencies(builder.Configuration, connectionString);


var app = builder.Build();

// Configure the HTTP request pipeline.
app.SharedKernelConfigureWebAPI();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
