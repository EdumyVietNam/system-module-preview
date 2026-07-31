using Presentation.Models;

namespace Presentation.Services.Interfaces
{
    public interface IEnrollmentService
    {
        /// <summary>
        /// Kiểm tra xem khóa học có học viên nào đang ở trạng thái Active không
        /// </summary>
        Task<bool> HasActiveStudentsAsync(int courseId);
    }
}