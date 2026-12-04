export interface InputPaginationRequestDto {
  pageIndex: number;
  pageSize: number;
}

export interface OutputPaginationResponseDto<T> {
  items: T[];
  totalCount: number;
  pageIndex: number;
  pageSize: number;
  totalPages: number;
}
