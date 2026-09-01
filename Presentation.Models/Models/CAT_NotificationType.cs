using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Danh mục loại thông báo
    /// CAT_NotificationTypes
    /// </summary>
    [Table("CAT_NotificationTypes")]
    public class CAT_NotificationType : BaseEntity
    {
        /// <summary>
        /// Icon hiển thị (Material Icon name hoặc CSS class)
        /// </summary>
        [Column(TypeName = "varchar(50)")]
        public string? Icon { get; set; }

        /// <summary>
        /// Màu chủ đạo của thông báo (hex hoặc color name)
        /// </summary>
        [Column(TypeName = "varchar(50)")]
        public string? Color { get; set; }

        /// <summary>Danh sách thông báo thuộc loại này</summary>
        [InverseProperty(nameof(Notification.NotificationType))]
        public virtual ICollection<Notification> Notifications { get; set; }
            = new List<Notification>();
    }
}
