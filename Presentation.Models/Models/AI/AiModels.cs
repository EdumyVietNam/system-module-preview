using Pgvector;

namespace Presentation.Models;

public enum AiIndexStatus { Building, Ready, Failed, Interrupted }
public enum AiReindexJobStatus { Queued, Running, Completed, Failed, Interrupted }
public enum AiSourceType { CourseMetadata, SectionMetadata, LessonMetadata, Article }

/// <summary>
/// Chỉ mục khóa học theo từng phiên bản, độc lập với dữ liệu người học.
/// </summary>
public sealed class AiCourseIndex
{
    /// <summary>
    /// Mã khóa học được lập chỉ mục.
    /// </summary>
    public int CourseId { get; set; }
    /// <summary>
    /// Mã định danh phiên bản chỉ mục, dùng để phân biệt các lần xây dựng chỉ mục của khóa học.
    /// </summary>
    public Guid GenerationId { get; set; } = Guid.NewGuid();
    /// <summary>
    /// Trạng thái xây dựng và khả năng sử dụng của phiên bản chỉ mục.
    /// </summary>
    public AiIndexStatus Status { get; set; } = AiIndexStatus.Building;
    /// <summary>
    /// Cho biết phiên bản chỉ mục đang được sử dụng để truy xuất cho khóa học.
    /// </summary>
    public bool IsActive { get; set; }
    /// <summary>
    /// Dấu vân tay của dữ liệu nguồn, dùng để phát hiện thay đổi cần lập lại chỉ mục.
    /// </summary>
    public string SourceFingerprint { get; set; } = string.Empty;
    /// <summary>
    /// Tên mô hình được sử dụng để tạo vector nhúng.
    /// </summary>
    public string EmbeddingModel { get; set; } = string.Empty;
    /// <summary>
    /// Mã băm định danh bản mô hình nhúng, dùng để kiểm tra tính tương thích giữa các vector.
    /// </summary>
    public string EmbeddingDigest { get; set; } = string.Empty;
    /// <summary>
    /// Số chiều của vector nhúng, được quy định là 768 chiều.
    /// </summary>
    public int EmbeddingDimension { get; set; } = 768;
    /// <summary>
    /// Phiên bản quy tắc chuẩn hóa nội dung trước khi lập chỉ mục.
    /// </summary>
    public string NormalizationVersion { get; set; } = string.Empty;
    /// <summary>
    /// Phiên bản quy tắc chia nội dung nguồn thành các đoạn.
    /// </summary>
    public string ChunkingVersion { get; set; } = string.Empty;
    /// <summary>
    /// Phiên bản quy tắc thêm tiền tố cho nội dung đầu vào của mô hình nhúng.
    /// </summary>
    public string PrefixVersion { get; set; } = string.Empty;
    /// <summary>
    /// Thời điểm tạo phiên bản chỉ mục theo UTC.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    /// <summary>
    /// Thời điểm cập nhật phiên bản chỉ mục gần nhất theo UTC.
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    /// <summary>
    /// Danh sách các đoạn nội dung thuộc phiên bản chỉ mục này.
    /// </summary>
    public ICollection<AiChunk> Chunks { get; set; } = new List<AiChunk>();
    /// <summary>
    /// Danh sách các tác vụ lập lại chỉ mục gắn với phiên bản chỉ mục này.
    /// </summary>
    public ICollection<AiReindexJob> Jobs { get; set; } = new List<AiReindexJob>();
}

/// <summary>
/// Đoạn nội dung nguồn và vector nhúng thuộc một phiên bản chỉ mục bất biến.
/// </summary>
public sealed class AiChunk
{
    /// <summary>
    /// Mã định danh duy nhất của đoạn nội dung.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();
    /// <summary>
    /// Mã khóa học chứa đoạn nội dung được lập chỉ mục.
    /// </summary>
    public int CourseId { get; set; }
    /// <summary>
    /// Mã phiên bản chỉ mục chứa đoạn nội dung, kết hợp với mã khóa học để xác định chỉ mục liên kết.
    /// </summary>
    public Guid GenerationId { get; set; }
    /// <summary>
    /// Loại nguồn cung cấp nội dung của đoạn, như thông tin khóa học, chương, bài học hoặc bài viết.
    /// </summary>
    public AiSourceType SourceType { get; set; }
    /// <summary>
    /// Mã bản ghi nguồn tương ứng với loại nguồn của đoạn nội dung.
    /// </summary>
    public int SourceId { get; set; }
    /// <summary>
    /// Mã chương liên quan đến đoạn nội dung, nếu có.
    /// </summary>
    public int? SectionId { get; set; }
    /// <summary>
    /// Mã bài học liên quan đến đoạn nội dung, nếu có.
    /// </summary>
    public int? LessonId { get; set; }
    /// <summary>
    /// Vị trí của đoạn trong nội dung nguồn, bắt đầu từ 0.
    /// </summary>
    public int ChunkIndex { get; set; }
    /// <summary>
    /// Tiêu đề khóa học được lưu cùng đoạn nội dung để cung cấp ngữ cảnh truy xuất.
    /// </summary>
    public string CourseTitle { get; set; } = string.Empty;
    /// <summary>
    /// Tiêu đề chương liên quan được lưu cùng đoạn nội dung, nếu có.
    /// </summary>
    public string? SectionTitle { get; set; }
    /// <summary>
    /// Tiêu đề bài học liên quan được lưu cùng đoạn nội dung, nếu có.
    /// </summary>
    public string? LessonTitle { get; set; }
    /// <summary>
    /// Tiêu đề mục của đoạn nội dung, nếu có.
    /// </summary>
    public string? Heading { get; set; }
    /// <summary>
    /// Nội dung văn bản của đoạn được lập chỉ mục.
    /// </summary>
    public string Content { get; set; } = string.Empty;
    /// <summary>
    /// Mã băm nội dung của đoạn, dùng để nhận diện và đối chiếu thay đổi nội dung.
    /// </summary>
    public string ContentHash { get; set; } = string.Empty;
    /// <summary>
    /// Vector nhúng 768 chiều biểu diễn ngữ nghĩa của đoạn nội dung để tìm kiếm tương đồng.
    /// </summary>
    public Vector Embedding { get; set; } = null!;
    /// <summary>
    /// Thời điểm tạo đoạn nội dung theo UTC.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    /// <summary>
    /// Phiên bản chỉ mục khóa học chứa đoạn nội dung này.
    /// </summary>
    public AiCourseIndex CourseIndex { get; set; } = null!;
}

/// <summary>
/// Thông tin vận hành của tác vụ lập lại chỉ mục, không lưu lời nhắc hoặc danh tính người học.
/// </summary>
public sealed class AiReindexJob
{
    /// <summary>
    /// Mã định danh duy nhất của tác vụ lập lại chỉ mục.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();
    /// <summary>
    /// Mã khóa học được tác vụ lập lại chỉ mục.
    /// </summary>
    public int CourseId { get; set; }
    /// <summary>
    /// Mã phiên bản chỉ mục được tác vụ xây dựng, kết hợp với mã khóa học để xác định chỉ mục liên kết.
    /// </summary>
    public Guid GenerationId { get; set; }
    /// <summary>
    /// Trạng thái thực thi hiện tại của tác vụ lập lại chỉ mục.
    /// </summary>
    public AiReindexJobStatus Status { get; set; } = AiReindexJobStatus.Queued;
    /// <summary>
    /// Số lượng bản ghi nguồn được ghi nhận trong tác vụ lập lại chỉ mục.
    /// </summary>
    public int SourceCount { get; set; }
    /// <summary>
    /// Số lượng đoạn nội dung được ghi nhận trong tác vụ lập lại chỉ mục.
    /// </summary>
    public int ChunkCount { get; set; }
    /// <summary>
    /// Thời điểm tạo tác vụ lập lại chỉ mục theo UTC.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    /// <summary>
    /// Thời điểm bắt đầu thực thi tác vụ theo UTC, nếu đã bắt đầu.
    /// </summary>
    public DateTime? StartedAt { get; set; }
    /// <summary>
    /// Thời điểm kết thúc thực thi tác vụ theo UTC, nếu đã kết thúc.
    /// </summary>
    public DateTime? FinishedAt { get; set; }
    /// <summary>
    /// Mã lỗi đã được làm sạch để ghi nhận lỗi vận hành của tác vụ, nếu có.
    /// </summary>
    public string? ErrorCode { get; set; }
    /// <summary>
    /// Phiên bản chỉ mục khóa học được tác vụ lập lại chỉ mục.
    /// </summary>
    public AiCourseIndex CourseIndex { get; set; } = null!;
}

/// <summary>
/// Phiên trợ lý AI duy nhất của một user trong một khóa học.
/// </summary>
public sealed class AiChatSession
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string UserId { get; set; } = string.Empty;
    public int CourseId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<AiChatHistory> History { get; set; } = new List<AiChatHistory>();
}

/// <summary>
/// Một cặp hỏi–đáp được lưu trong lịch sử trợ lý AI.
/// </summary>
public sealed class AiChatHistory
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SessionId { get; set; }
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public string AnswerBasis { get; set; } = string.Empty;
    public string Sources { get; set; } = "[]";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public AiChatSession Session { get; set; } = null!;
}
