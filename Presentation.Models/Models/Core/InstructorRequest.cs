using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Common.Constants;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Yêu cầu trở thành giảng viên
    /// <para>Mỗi người dùng có thể có tối đa 3 yêu cầu</para>
    /// InstructorRequests
    /// </summary>
    [Table("InstructorRequests")]
    public class InstructorRequest : BaseEntity
    {
        /// <summary>
        /// FK đến người dùng gửi yêu cầu
        /// </summary>
        [Column(TypeName = "varchar(36)")]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Người dùng gửi yêu cầu
        /// </summary>
        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }

        /// <summary>
        /// Trạng thái yêu cầu: 0 = Chờ duyệt, 1 = Đã duyệt, 2 = Từ chối
        /// </summary>
        public int RequestStatus { get; set; } = 0;

        /// <summary>
        /// Ghi chú từ admin/giảng viên (lý do từ chối, yêu cầu bổ sung)
        /// </summary>
        [Column(TypeName = "longtext")]
        public string? Note { get; set; }
    }
}
