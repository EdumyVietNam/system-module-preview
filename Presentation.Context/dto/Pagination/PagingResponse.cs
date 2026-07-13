namespace Presentation.Context.DTOs.Pagination
{
    public class PagingResponse<T>
    {
        public int numberOfRecord { get; set; }
        public int PageNumber { get; set; } = 1;
        public List<T>? Records { get; set; } = null;
    }
}