using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Danh mục yêu cầu đăng ký giảng viên
    /// ví dụ yêu cầu cv, bằng cấp, ....
    /// CAT_InstructorApplicationRequirements
    /// </summary>
    [Table("CAT_InstructorApplicationRequirements")]
    public class CAT_InstructorApplicationRequirement : BaseEntity
    {
    }
}
