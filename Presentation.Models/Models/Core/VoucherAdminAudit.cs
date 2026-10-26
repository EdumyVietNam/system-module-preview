using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Presentation.Models
{
    /// <summary>
    /// Nhật ký thao tác quản trị voucher phục vụ đối soát và truy vết.
    /// </summary>
    [Table("VoucherAdminAudits")]
    public class VoucherAdminAudit
    {
        /// <summary>
        /// Khóa chính tự tăng của bản ghi audit.
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        /// <summary>
        /// Người thực hiện thao tác quản trị.
        /// </summary>
        [Column(TypeName = "varchar(36)")]
        public string ActorUserId { get; set; } = string.Empty;

        /// <summary>
        /// Mã thao tác đã thực hiện.
        /// </summary>
        [Column(TypeName = "varchar(100)")]
        public string Action { get; set; } = string.Empty;

        /// <summary>
        /// Loại entity bị tác động.
        /// </summary>
        [Column(TypeName = "varchar(100)")]
        public string EntityType { get; set; } = string.Empty;

        /// <summary>
        /// ID entity bị tác động nếu entity có ID đơn.
        /// </summary>
        public int? EntityId { get; set; }

        /// <summary>
        /// Thời điểm ghi nhận thao tác.
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Lý do nghiệp vụ do actor cung cấp.
        /// </summary>
        [Column(TypeName = "text")]
        public string? Reason { get; set; }

        /// <summary>
        /// Dữ liệu thay đổi tối thiểu phục vụ đối soát.
        /// </summary>
        [Column(TypeName = "jsonb")]
        public string? ChangesJson { get; set; }
    }
}
