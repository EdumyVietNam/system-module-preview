namespace Presentation.Context.DTOs.Pagination
{
    public class PagingRequest
    {
        private const int MaxPageSize = 20;
        private int _pageSize = 10;

        public int PageNumber { get; set; } = 1;

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = (value > MaxPageSize) ? MaxPageSize : (value < 1 ? 10 : value);
        }

        public string? SortBy { get; set; }
        public bool? IsDescending { get; set; } = false;
        public string? Keyword { get; set; }
    }
}