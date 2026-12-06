using System.ComponentModel.DataAnnotations;

namespace IPReport.Application.Shared.DTOs.IPForensicsReports.Inputs
{
    /// <summary>
    /// Input data transfer object which contains the required fields to generate an IPForensicsReport.
    /// </summary>
    public sealed record InputGenerateIPForensicsReportDto
    {
        /// <summary>
        /// Gets and sets the IPAddress value.
        /// Required, MaxLength(45)
        /// </summary>
        [Required]
        [MaxLength(45)]
        public string IPAddress { get; init; } = string.Empty;

        /// <summary>
        /// Gets and sets the MaxAgeInDays value.
        /// Range(1,365), Default(90)
        /// </summary>
        [Range(1, 365)]
        public int MaxAgeInDays { get; init; } = 90;
    }
}
