using IPReport.Application.Shared.DTOs.IPForensicsReports.Inputs;
using IPReport.Application.Shared.DTOs.IPForensicsReports.Outputs;

namespace IPReport.Application.Shared.Abstracts.Commands.IPForensics
{
    public partial interface IIPForensicsReportCommandAppService
    {
        Task<OutputIPForensicsReportDto?> GenerateReport(InputGenerateIPForensicsReportDto inputGenerateIPForensicsReportDto, CancellationToken cancellationToken);
    }
}
