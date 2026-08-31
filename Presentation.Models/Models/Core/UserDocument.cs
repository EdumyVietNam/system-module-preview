using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Tài liệu của người dùng (CV, bằng cấp, chứng chỉ)
    /// <para>Mỗi người dùng có thể có nhiều tài liệu hoặc không có</para>
    /// <para>Dùng để xét duyệt giảng viên</para>
    /// UserDocuments
    /// </summary>
    [Table("UserDocuments")]
    public class UserDocument : BaseEntity
    {
        /// <summary>
        /// FK đến người dùng sở hữu tài liệu
        /// </summary>
        [Column(TypeName = "varchar(36)")]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Người dùng sở hữu tài liệu
        /// </summary>
        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }

        /// <summary>
        /// FK đến danh mục yêu cầu đăng ký giảng viên (loại tài liệu yêu cầu)
        /// </summary>
        public int ApplicationTypeId { get; set; }

        /// <summary>
        /// Loại tài liệu yêu cầu (CV, bằng cấp)
        /// </summary>
        [ForeignKey(nameof(ApplicationTypeId))]
        public virtual CAT_InstructorApplicationRequirement? ApplicationType { get; set; }

        /// <summary>
        /// URL file tài liệu đã upload lên storage
        /// </summary>
        [Column(TypeName = "varchar(1000)")]
        public string? FileUrl { get; set; }

        /// <summary>
        /// Tên file gốc khi upload
        /// </summary>
        [Column(TypeName = "varchar(255)")]
        public string? FileName { get; set; }

        /// <summary>
        /// Thời gian upload tài liệu
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}
