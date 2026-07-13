namespace Presentation.Context.DTOs.Pagination
{
    public class PagingRequest
    {
        private const int MaxPageSize = 20;
        private int _pageSize = 10;

        /// <summary>Số trang hiện tại (mặc định: 1)</summary>
        public int PageNumber { get; set; } = 1;

        /// <summary>Số lượng bản ghi trên một trang (tối đa: 20, mặc định: 10)</summary>
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = (value > MaxPageSize) ? MaxPageSize : (value < 1 ? 10 : value);
        }

        /// <summary>Tên cột để sắp xếp</summary>
        public string? SortBy { get; set; }
        /// <summary>Sắp xếp giảm dần (mặc định: false)</summary>
        public bool? IsDescending { get; set; } = false;
        /// <summary>Từ khoá tìm kiếm</summary>
        public string? Keyword { get; set; }
    }
}