using System.ComponentModel.DataAnnotations;

namespace SharedKernel.Application.DTOs.Paginations.Input
{
    /// <summary>
    /// Input data transfer object which contains the pagination parameters required for a paginated query.
    /// </summary>
    public sealed record InputPaginationRequestDto
    {
        /// <summary>
        /// Gets and sets the PageIndex value.
        /// Range(0,int.MaxValue), Default(0)
        /// </summary>
        [Range(0, int.MaxValue)]
        public int PageIndex { get; init; } = 0;

        /// <summary>
        /// Gets and sets the PageSize value.
        /// Range(1,int.MaxValue), Default(20)
        /// </summary>
        [Range(1, int.MaxValue)]
        public int PageSize { get; init; } = 20;
    }
}
