namespace Presentation.Context.ViewModels;

/// <summary>Thông tin đề tự luận trả về cho người dùng.</summary>
public sealed class CourseEssayAssignmentVM
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? PublicUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
