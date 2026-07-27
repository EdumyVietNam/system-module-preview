using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Common.Constants;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Tài nguyên video của bài học (quan hệ 1-1 với Lesson)
    /// <para>
    /// Hỗ trợ 2 chế độ:
    ///   1. YouTube embed — HasStorage = false, Url chứa link YouTube, YoutubeEmbed chứa iframe HTML.
    ///   2. Storage (sau khi encode) — HasStorage = true, Url chứa CDN public URL, StoragePath chứa path gốc.
    /// </para>
    /// <para>
    /// Khi upload video để encode, hệ thống tạo record, chạy FFmpeg pipeline,
    /// cập nhật metadata (duration, codec, fps,...) và set Url = CDN URL sau khi hoàn tất.
    /// </para>
    /// </summary>
    [Table("Videos")]
    public class Video : BaseEntity
    {
        /// <summary>
        /// Có storage hay không (true = storage, false = YouTube embed)
        /// </summary>
        public bool? HasStorage { get; set; } = false;

        /// <summary>
        /// FK đến bài học (quan hệ 1-1)
        /// </summary>
        public int LessonId { get; set; }

        /// <summary>
        /// Bài học chứa video này
        /// </summary>
        [ForeignKey(nameof(LessonId))]
        public virtual Lesson? Lesson { get; set; }

        /// <summary>
        /// URL hiển thị — có thể là CDN URL (nếu HasStorage = true) hoặc YouTube URL.
        /// Được set sau khi encode hoàn tất hoặc khi nhúng YouTube.
        /// </summary>
        [Column(TypeName = "varchar(1000)")]
        public string? Url { get; set; } = string.Empty;

        /// <summary>
        /// Thẻ iframe HTML của YouTube (chỉ dùng khi HasStorage = false)
        /// </summary>
        [Column(TypeName = "varchar(1000)")]
        public string? YoutubeEmbed { get; set; } = string.Empty;

        /// <summary>
        /// Tiêu đề video
        /// </summary>
        [Column(TypeName = "varchar(255)")]
        public string Title { get; set; } = string.Empty;

        // === Processing / Encode fields ===

        /// <summary>
        /// Tên file gốc người dùng upload (vd: "bai_giang_1.mp4")
        /// </summary>
        [Column(TypeName = "varchar(500)")]
        public string? OriginalFileName { get; set; }

        /// <summary>
        /// Dung lượng file gốc (byte)
        /// </summary>
        public long? OriginalFileSize { get; set; }

        /// <summary>
        /// Đường dẫn file tạm trên đĩa — sẽ bị xoá sau khi encode xong
        /// </summary>
        [Column(TypeName = "varchar(1000)")]
        public string? TempFilePath { get; set; }

        /// <summary>
        /// Tên file đã encode (vd: "abc123_balanced.webm")
        /// </summary>
        [Column(TypeName = "varchar(500)")]
        public string? EncodedFileName { get; set; }

        /// <summary>
        /// Dung lượng sau khi encode (byte) — so sánh với OriginalFileSize để biết tỉ lệ nén
        /// </summary>
        public long? EncodedFileSize { get; set; }

        /// <summary>
        /// Đường dẫn nội bộ trên storage (vd: "videos/abc123.webm") — dùng để xoá/quản lý
        /// </summary>
        [Column(TypeName = "varchar(1000)")]
        public string? StoragePath { get; set; }

        /// <summary>
        /// Thời lượng video (giây), lấy từ FFprobe
        /// </summary>
        public double? Duration { get; set; }

        /// <summary>
        /// Chiều rộng video gốc (px)
        /// </summary>
        public int? Width { get; set; }

        /// <summary>
        /// Chiều cao video gốc (px)
        /// </summary>
        public int? Height { get; set; }

        /// <summary>
        /// Codec video (vd: "h264", "av1")
        /// </summary>
        [Column(TypeName = "varchar(50)")]
        public string? Codec { get; set; }

        /// <summary>
        /// Frame rate (fps)
        /// </summary>
        public double? FPS { get; set; }

        /// <summary>
        /// Overall bitrate (bps)
        /// </summary>
        public long? Bitrate { get; set; }

        /// <summary>
        /// Codec audio (vd: "aac", "opus")
        /// </summary>
        [Column(TypeName = "varchar(50)")]
        public string? AudioCodec { get; set; }

        /// <summary>
        /// Bitrate audio (bps)
        /// </summary>
        public int? AudioBitrate { get; set; }

        /// <summary>
        /// Trạng thái xử lý: Pending → Processing → Ready / Failed
        /// </summary>
        public VideoStatus VideoStatus { get; set; } = VideoStatus.Pending;

        /// <summary>
        /// Thông báo lỗi nếu processing thất bại
        /// </summary>
        [Column(TypeName = "varchar(2000)")]
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// Số lần đã retry
        /// </summary>
        public int RetryCount { get; set; }

        /// <summary>
        /// Số lần retry tối đa trước khi đánh dấu Failed vĩnh viễn
        /// </summary>
        public int MaxRetries { get; set; } = 3;

        /// <summary>
        /// JobId tương ứng trong queue (dùng để trace)
        /// </summary>
        [Column(TypeName = "varchar(100)")]
        public string? JobId { get; set; }

        /// <summary>
        /// Preset encode đã dùng: fast / balanced / maximum
        /// </summary>
        [Column(TypeName = "varchar(50)")]
        public string? EncoderPreset { get; set; }
    }
}
