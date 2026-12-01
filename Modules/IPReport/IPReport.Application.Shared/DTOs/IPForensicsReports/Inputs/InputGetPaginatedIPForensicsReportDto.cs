using System.ComponentModel.DataAnnotations;

namespace IPReport.Application.Shared.DTOs.IPForensicsReports.Inputs
{
    public sealed record InputGetPaginatedIPForensicsReportDto
    {
        [Required]
        [Range(0, int.MaxValue)]
        public int Skip { get; set; } = 0;

        [Required]
        [Range(1, int.MaxValue)]
        public int Take { get; set; } = 20;
    }
}
