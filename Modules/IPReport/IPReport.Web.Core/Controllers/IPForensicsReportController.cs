using Asp.Versioning;
using IPReport.Application.Shared.Abstracts.Commands.IPForensics;
using IPReport.Application.Shared.Abstracts.Queries.IPForensics;
using IPReport.Application.Shared.DTOs.IPForensicsReports.Inputs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace IPReport.Web.Core.Controllers
{
    [ApiController]
    [ApiVersion(1.0)]
    [Route("api/v{version:apiVersion}/[controller]/[action]")]
    public class IPForensicsReportController : ControllerBase
    {
        private readonly IIPForensicsReportCommandAppService _ipForensicsReportCommandService;
        private readonly IIPForensicsReportQueryAppService _ipForensicsReportQueryAppService;

        public IPForensicsReportController(IIPForensicsReportCommandAppService ipForensicsReportCommandService, IIPForensicsReportQueryAppService ipForensicsReportQueryAppService)
        {
            _ipForensicsReportCommandService = ipForensicsReportCommandService;
            _ipForensicsReportQueryAppService = ipForensicsReportQueryAppService;
        }

        [HttpPost]
        public async Task<IActionResult> GenerateReport(InputGenerateIPForensicsReportDto inputGenerateIPForensicsReportDto, CancellationToken cancellationToken)
        {
            var result = await _ipForensicsReportCommandService.GenerateReport(inputGenerateIPForensicsReportDto, cancellationToken);
            if (result == null) return Problem(detail: "Report could not be generated", statusCode: StatusCodes.Status500InternalServerError);

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetPaginatedResults([FromQuery] InputGetPaginatedIPForensicsReportDto inputGetPaginatedIPForensicsReportDto, CancellationToken cancellationToken = default)
        {
            var result = await _ipForensicsReportQueryAppService.GetPaginatedReportsAsync(inputGetPaginatedIPForensicsReportDto.Skip, inputGetPaginatedIPForensicsReportDto.Take, cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetReportById(long id, CancellationToken cancellationToken)
        {
            if (id <= 0) return UnprocessableEntity($"{nameof(id)} cannot be lower than or equal to 0!");

            var result = await _ipForensicsReportQueryAppService.GetByIdAsync(id, cancellationToken);
            if (result == null) return NotFound();

            return Ok(result);
        }
    }
}
