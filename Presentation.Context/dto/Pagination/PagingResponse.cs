namespace Presentation.Context.DTOs.Pagination
{
    public class PagingResponse<T>
    {
        /// <summary>Số trang hiện tại</summary>
        public int PageNumber { get; set; } = 1;
        /// <summary>Tổng số bản ghi </summary>
        public int TotalRecords { get; set; }
        /// <summary>Danh sách bản ghi</summary>
        public List<T>? Records { get; set; } = null;
    }
}