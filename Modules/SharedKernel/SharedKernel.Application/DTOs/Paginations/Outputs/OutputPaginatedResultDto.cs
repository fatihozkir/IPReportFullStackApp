namespace SharedKernel.Application.DTOs.Paginations.Outputs
{
    /// <summary>
    /// Output data transfer object which contains a paginated list and its pagination information.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public sealed record OutputPaginatedResultDto<T>
    {
        public required List<T> Items { get; init; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
}
