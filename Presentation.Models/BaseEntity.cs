using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Common.Constants;

namespace Presentation.Model.Interfaces
{
    /// <summary>
    /// Base entity cho tất cả entity trong hệ thống
    /// Cung cấp các trường audit (CreatedAt, CreatedBy), soft delete (Status)
    /// và các trường danh mục dùng chung (Name, Description, SortOrder, IsDefault)
    /// </summary>
    public class BaseEntity : IBaseEntity
    {
        /// <summary>
        /// Khóa chính, tự động tăng
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// Mã duy nhất của bản ghi
        /// </summary>
        [Column(TypeName = "varchar(50)")]
        public string? Code { get; set; } = string.Empty;

        /// <summary>
        /// Tên hiển thị của danh mục
        /// </summary>
        [Column(TypeName = "varchar(255)")]
        public string? Name { get; set; } = string.Empty;

        /// <summary>
        /// Mô tả chi tiết danh mục
        /// </summary>
        [Column(TypeName = "text")]
        public string? Description { get; set; }

        /// <summary>
        /// Là danh mục mặc định (chỉ 1 bản ghi được set mặc định trong mỗi catalog)
        /// </summary>
        [Column(TypeName = "boolean")]
        public bool? IsDefault { get; set; } = false;

        /// <summary>
        /// Thứ tự sắp xếp (tăng dần)
        /// </summary>
        public int? SortOrder { get; set; } = 0;

        /// <summary>
        /// Thời gian tạo bản ghi
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Người tạo bản ghi (UserId hoặc Email)
        /// </summary>
        [Column(TypeName = "varchar(255)")]
        public string? CreatedBy { get; set; } = "";

        /// <summary>
        /// Thời gian tạo bản ghi
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Trạng thái bản ghi: Deleted = -1, InActive = 0, Active = 1
        /// </summary>
        public GeneralStatus Status { get; set; } = GeneralStatus.Active;
    }
}
