namespace Presentation.Context.DTOs.CourseEssayAssignment;

/// <summary>Thông tin tạo đề tự luận.</summary>
public sealed record CourseEssayAssignmentCreate(int CourseId, string Name, string? Description);

/// <summary>Thông tin sửa đề tự luận.</summary>
public sealed record CourseEssayAssignmentUpdate(string Name, string? Description);
