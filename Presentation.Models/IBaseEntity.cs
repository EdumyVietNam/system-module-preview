namespace Presentation.Model.Interfaces
{
    /// <summary>
    /// Interface định nghĩa các trường audit cho entity
    /// </summary>
    public interface IBaseEntity
    {
        /// <summary>
        /// Thời gian tạo bản ghi
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Người tạo bản ghi (UserId hoặc Email)
        /// </summary>
        public string? CreatedBy { get; set; }
    }
}
