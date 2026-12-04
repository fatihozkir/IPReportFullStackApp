using System.ComponentModel.DataAnnotations;

namespace SharedKernel.Application.DTOs.Paginations.Input
{
    public sealed record InputPaginationRequestDto
    {
        [Range(0, int.MaxValue)]
        public int PageIndex { get; init; } = 0;

        [Range(1, int.MaxValue)]
        public int PageSize { get; init; } = 20;
    }
}
