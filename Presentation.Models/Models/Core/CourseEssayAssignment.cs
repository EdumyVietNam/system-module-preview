using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models;

/// <summary>
/// Đề tự luận của khóa học dùng để xét cấp chứng chỉ.
/// </summary>
[Table("CourseEssayAssignments")]
public class CourseEssayAssignment : BaseEntity
{
    /// <summary>
    /// Mã khóa học chứa đề tự luận.
    /// </summary>
    public int CourseId { get; set; }

    /// <summary>
    /// Khóa học chứa đề tự luận.
    /// </summary>
    public Course? Course { get; set; }

    /// <summary>
    /// URL công khai của tài liệu đề tự luận.
    /// </summary>
    [Column(TypeName = "varchar(1000)")]
    public string? PublicUrl { get; set; }

    /// <summary>
    /// Đường dẫn tệp đề trong Supabase Storage.
    /// </summary>
    [Column(TypeName = "varchar(1000)")]
    public string? StoragePath { get; set; }

    /// <summary>
    /// Các bài nộp cho đề tự luận.
    /// </summary>
    public ICollection<CourseEssaySubmission> Submissions { get; set; } = new List<CourseEssaySubmission>();
}
