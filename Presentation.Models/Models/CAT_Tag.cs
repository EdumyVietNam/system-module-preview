using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Danh mục thẻ tag, danh sách phẳng, không có cấu trúc cây và không hỗ trợ mặc định
    /// CAT_Tags
    /// </summary>
    [Table("CAT_Tags")]
    public class CAT_Tag : BaseEntity
    {
    }
}
