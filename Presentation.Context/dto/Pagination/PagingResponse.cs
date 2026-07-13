namespace Presentation.Context.DTOs.Pagination
{
    public class PagingResponse<T>
    {
        /// <summary>Tổng số bản ghi trong trang hiện tại</summary>
        public int numberOfRecord { get; set; }
        /// <summary>Số trang hiện tại</summary>
        public int PageNumber { get; set; } = 1;
        /// <summary>Danh sách bản ghi</summary>
        public List<T>? Records { get; set; } = null;
    }
}