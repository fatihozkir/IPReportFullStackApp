using IPReport.Application.Shared.DTOs.IPForensicsReports.Inputs;
using IPReport.Application.Shared.DTOs.IPForensicsReports.Outputs;

namespace IPReport.Application.Shared.Abstracts.Commands.IPForensics
{
    /// <summary>
    /// The contract which defines the application level command orchestration for the IPForensicsReport type
    /// </summary>
    public partial interface IIPForensicsReportCommandAppService
    {
        /// <summary>
        /// Contract for generating the IPForensicsReport by the provided input.
        /// </summary>
        /// <param name="inputGenerateIPForensicsReportDto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<OutputIPForensicsReportDto?> GenerateReport(InputGenerateIPForensicsReportDto inputGenerateIPForensicsReportDto, CancellationToken cancellationToken);
    }
}
