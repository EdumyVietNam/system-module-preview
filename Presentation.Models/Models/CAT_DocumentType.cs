using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Danh mục loại tài liệu
    /// ví dụ như: pdf, video, excel,word,...
    /// CAT_DocumentTypes
    /// </summary>
    [Table("CAT_DocumentTypes")]
    public class CAT_DocumentType : BaseEntity
    {
    }
}
