using Asp.Versioning;
using IPReport.Application.Shared.Abstracts.Commands.IPForensics;
using IPReport.Application.Shared.Abstracts.Queries.IPForensics;
using IPReport.Application.Shared.DTOs.IPForensicsReports.Inputs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SharedKernel.Application.DTOs.Paginations.Input;

namespace IPReport.Web.Core.Controllers
{
    /// <summary>
    /// API controller which exposes the IP forensics report endpoints
    /// </summary>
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

        /// <summary>
        /// Generates and saves an IP forensics report for the current user
        /// </summary>
        /// <param name="inputGenerateIPForensicsReportDto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GenerateReport(InputGenerateIPForensicsReportDto inputGenerateIPForensicsReportDto, CancellationToken cancellationToken)
        {
            var result = await _ipForensicsReportCommandService.GenerateReport(inputGenerateIPForensicsReportDto, cancellationToken);
            if (result == null) return Problem(detail: "Report could not be generated", statusCode: StatusCodes.Status500InternalServerError);

            return Ok(result);
        }

        /// <summary>
        /// Gets the paginated reports of the current user
        /// </summary>
        /// <param name="inputPaginationRequestDto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetPaginatedReports([FromQuery] InputPaginationRequestDto inputPaginationRequestDto, CancellationToken cancellationToken = default)
        {
            var result = await _ipForensicsReportQueryAppService.GetPaginatedReportsAsync(inputPaginationRequestDto, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Gets a report of the current user by its identifier
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetReportById(long id, CancellationToken cancellationToken)
        {
            if (id <= 0) return Problem(detail: $"{nameof(id)} cannot be lower than or equal to 0!", title: "One or more validation error occurred", statusCode: StatusCodes.Status422UnprocessableEntity);

            var result = await _ipForensicsReportQueryAppService.GetByIdAsync(id, cancellationToken);
            if (result == null) return NotFound();

            return Ok(result);
        }
    }
}
