using Asp.Versioning;
using IPReport.Application.Shared.Abstracts.ExternalServices.AbuseAPIDB;
using IPReport.Application.Shared.Abstracts.ExternalServices.IPAPI;
using IPReport.Application.Shared.Abstracts.Queries;
using IPReport.ExternalServices.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace IPReport.Web.Core.Controllers.AppUsers.v1
{
    [ApiController]
    [ApiVersion(1.0)]
    [Route("api/v{version:apiVersion}/[controller]/[action]")]
    public class AppUserQueryController : ControllerBase
    {
        private readonly IAppUserQueryAppService _appUserQueryAppService;
        private readonly IIPAPIClient _ipClientService;
        private readonly IAbuseAPIDBClient _abuseAPIDBClient;

        public AppUserQueryController(IAppUserQueryAppService appUserQueryAppService, IIPAPIClient ipClientService, IAbuseAPIDBClient abuseAPIDBClient)
        {
            _appUserQueryAppService = appUserQueryAppService;
            _ipClientService = ipClientService;
            _abuseAPIDBClient = abuseAPIDBClient;
        }

        [HttpGet]
        public async Task<IActionResult> Login(string email, string password, CancellationToken cancellationToken)
        {
            var result = await _appUserQueryAppService.GetByCredentialsAsync(email, password, cancellationToken);
            if (result == null) return NotFound();

            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> Test(string ipAddress, CancellationToken cancellationToken)
        {
            try
            {
                var requestGeoLocation = _ipClientService.GetGeoLocationAsync(ipAddress, cancellationToken);
                var requestAbuseReport = _abuseAPIDBClient.GetAbuseReportAsync(ipAddress, 90, cancellationToken);
                await Task.WhenAll(requestGeoLocation, requestAbuseReport);

                var geoLocationResult = await requestGeoLocation;
                var abuseReportResult = await requestAbuseReport;

                return Ok(new { geoLocationResult, abuseReportResult });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
