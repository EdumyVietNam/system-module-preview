using System.ComponentModel.DataAnnotations;

namespace Presentation.Context.DTOs.AI;

/// <summary>
/// Yêu cầu người học gửi tới trợ lý AI để hỏi đáp về một khóa học.
/// Danh tính người dùng được lấy từ JWT, không truyền trong body.
/// </summary>
public sealed class AiAssistantRequest
{
    /// <summary>
    /// Câu hỏi của người học.
    /// Bắt buộc, tối đa 2.000 ký tự và được trim trước khi gửi AIModule.
    /// </summary>
    [Required]
    [StringLength(2000, MinimumLength = 1)]
    public string Question { get; set; } = string.Empty;

    /// <summary>
    /// Mã phiên canonical của user trong khóa học do lần trả lời trước cấp.
    /// Để null ở lượt hỏi đầu tiên; AIModule tự lấy hoặc tạo phiên theo user/course.
    /// </summary>
    public Guid? SessionId { get; set; }
}

/// <summary>
/// Phản hồi của trợ lý AI cho một câu hỏi.
/// Gồm câu trả lời và các nguồn giáo trình được trích dẫn.
/// Khi trả về HTTP, DTO được bọc trong envelope chung của API.
/// </summary>
public sealed class AiAssistantResponse
{
    /// <summary>
    /// Mã khóa học mà câu trả lời thuộc về.
    /// </summary>
    public int CourseId { get; set; }

    /// <summary>
    /// Mã phiên canonical duy nhất của user trong khóa học.
    /// </summary>
    public Guid SessionId { get; set; }

    /// <summary>
    /// Cho biết mã phiên client gửi không khớp phiên canonical và đã được thay thế.
    /// </summary>
    public bool SessionReset { get; set; }

    /// <summary>
    /// Nội dung câu trả lời đầy đủ dành cho người học.
    /// </summary>
    public string Answer { get; set; } = string.Empty;

    /// <summary>
    /// Căn cứ của câu trả lời.
    /// Một trong các giá trị: course, model_knowledge, course_and_model_knowledge hoặc out_of_scope.
    /// </summary>
    public string AnswerBasis { get; set; } = string.Empty;

    /// <summary>
    /// Các nguồn giáo trình thực sự được câu trả lời trích dẫn.
    /// </summary>
    public List<AiAssistantSource> Sources { get; set; } = new();
}

/// <summary>
/// Lịch sử tối đa 100 cặp hỏi–đáp của user trong một khóa học.
/// </summary>
public sealed class AiAssistantHistoryResponse
{
    public int CourseId { get; set; }
    public Guid SessionId { get; set; }
    public List<AiAssistantHistoryItem> Items { get; set; } = new();
}

/// <summary>
/// Một bản ghi hỏi–đáp trong lịch sử trợ lý AI.
/// </summary>
public sealed class AiAssistantHistoryItem
{
    public Guid Id { get; set; }
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public string AnswerBasis { get; set; } = string.Empty;
    public List<AiAssistantSource> Sources { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// Thông tin một nguồn giáo trình được trích dẫn trong câu trả lời của trợ lý AI.
/// </summary>
public sealed class AiAssistantSource
{
    /// <summary>
    /// Mã tham chiếu của nguồn, dùng để khớp với citation do mô hình trả về.
    /// </summary>
    public string SourceRef { get; set; } = string.Empty;

    /// <summary>
    /// Loại nguồn.
    /// Một trong các giá trị: course_metadata, section_metadata, lesson_metadata hoặc article.
    /// </summary>
    public string SourceType { get; set; } = string.Empty;

    /// <summary>
    /// Mã bản ghi nguồn trong bảng tương ứng với SourceType.
    /// </summary>
    public int SourceId { get; set; }

    /// <summary>
    /// Tiêu đề khóa học tại thời điểm lập chỉ mục.
    /// </summary>
    public string CourseTitle { get; set; } = string.Empty;

    /// <summary>
    /// Tiêu đề chương chứa nguồn, nếu có.
    /// </summary>
    public string? SectionTitle { get; set; }

    /// <summary>
    /// Tiêu đề bài học chứa nguồn, nếu có.
    /// </summary>
    public string? LessonTitle { get; set; }

    /// <summary>
    /// Tiêu đề mục hoặc đề mục con chứa nguồn, nếu có.
    /// </summary>
    public string? Heading { get; set; }
}

/// <summary>
/// Readiness công khai của trợ lý AI theo khóa học dành cho người học đã ghi danh.
/// </summary>
public sealed class AiAssistantReadinessResponse
{
    public int CourseId { get; set; }
    public bool CanChat { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? UpdatedAt { get; set; }
}

/// <summary>
/// Yêu cầu nội bộ SystemManagement gửi sang AIModule để lấy câu trả lời.
/// </summary>
public sealed class AiModuleAnswerRequest
{
    /// <summary>
    /// Mã người dùng đã xác thực.
    /// Dùng để xác định phiên bền vững theo người dùng và khóa học.
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Câu hỏi đã được kiểm tra và trim trước khi gửi sang AIModule.
    /// </summary>
    public string Question { get; set; } = string.Empty;

    /// <summary>
    /// Mã phiên canonical của user trong khóa học.
    /// Để null ở lượt hỏi đầu tiên.
    /// </summary>
    public Guid? SessionId { get; set; }
}

/// <summary>
/// Phản hồi nội bộ của AIModule.
/// Được SystemManagement ánh xạ sang phản hồi công khai.
/// </summary>
public sealed class AiModuleAnswerResponse
{
    /// <summary>
    /// Mã khóa học mà câu trả lời thuộc về.
    /// </summary>
    public int CourseId { get; set; }

    /// <summary>
    /// Mã phiên hội thoại do AIModule cấp hoặc giữ lại.
    /// </summary>
    public Guid SessionId { get; set; }

    /// <summary>
    /// Cho biết mã phiên client gửi không khớp phiên canonical và đã được thay thế.
    /// </summary>
    public bool SessionReset { get; set; }

    /// <summary>
    /// Nội dung câu trả lời đầy đủ.
    /// </summary>
    public string Answer { get; set; } = string.Empty;

    /// <summary>
    /// Căn cứ của câu trả lời.
    /// Một trong các giá trị: course, model_knowledge, course_and_model_knowledge hoặc out_of_scope.
    /// </summary>
    public string AnswerBasis { get; set; } = string.Empty;

    /// <summary>
    /// Các nguồn giáo trình thực sự được câu trả lời trích dẫn.
    /// </summary>
    public List<AiAssistantSource> Sources { get; set; } = new();
}

/// <summary>
/// Phản hồi lịch sử nội bộ từ AIModule.
/// </summary>
public sealed class AiModuleHistoryResponse
{
    public int CourseId { get; set; }
    public Guid SessionId { get; set; }
    public List<AiModuleHistoryItem> Items { get; set; } = new();
}

/// <summary>
/// Bản ghi lịch sử nội bộ từ AIModule.
/// </summary>
public sealed class AiModuleHistoryItem
{
    public Guid Id { get; set; }
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public string AnswerBasis { get; set; } = string.Empty;
    public List<AiAssistantSource> Sources { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// Khuôn dữ liệu lỗi AIModule trả về cho các phản hồi non-2xx.
/// Client đọc để chuyển tiếp mã lỗi và thông điệp.
/// </summary>
public sealed class AiModuleErrorResponse
{
    /// <summary>
    /// Mã tương quan của request, dùng để tra cứu log.
    /// </summary>
    public string? RequestId { get; set; }

    /// <summary>
    /// Mã lỗi máy đọc được.
    /// Ví dụ: AI_UNAVAILABLE hoặc index_unavailable.
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// Thông điệp lỗi an toàn để hiển thị cho người dùng.
    /// </summary>
    public string? Message { get; set; }
}
