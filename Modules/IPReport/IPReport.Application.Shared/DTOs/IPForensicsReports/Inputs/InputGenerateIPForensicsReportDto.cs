using System.ComponentModel.DataAnnotations;

namespace IPReport.Application.Shared.DTOs.IPForensicsReports.Inputs
{
    public sealed record InputGenerateIPForensicsReportDto
    {
        [Required]
        [MaxLength(45)]
        public string IPAddress { get; init; } = string.Empty;

        [Range(1, 365)]
        public int MaxAgeInDays { get; init; } = 90;
    }
}
