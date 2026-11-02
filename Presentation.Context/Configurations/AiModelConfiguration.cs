using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Presentation.Models;

namespace Presentation.Context.Configurations;

/// <summary>
/// Cấu hình ánh xạ các model AI cho PostgreSQL; các trình cung cấp cơ sở dữ liệu khác bỏ qua các model này.
/// </summary>
public static class AiModelConfiguration
{
    /// <summary>
    /// Cấu hình bảng trong schema ai, khóa, quan hệ, ràng buộc, chỉ mục và vector nhúng 768 chiều khi dùng PostgreSQL; bỏ qua các model AI nếu không dùng PostgreSQL.
    /// </summary>
    public static void Configure(ModelBuilder builder, bool postgres)
    {
        if (!postgres)
        {
            builder.Ignore<AiCourseIndex>(); builder.Ignore<AiChunk>(); builder.Ignore<AiReindexJob>();
            builder.Ignore<AiReindexOutbox>();
            builder.Ignore<AiChatSession>(); builder.Ignore<AiChatHistory>();
            return;
        }
        builder.HasPostgresExtension("vector");
        var index = builder.Entity<AiCourseIndex>();
        index.ToTable("course_indexes", "ai", t =>
        {
            t.HasCheckConstraint("ck_course_indexes_status", "status IN ('building','ready','failed','interrupted')");
            t.HasCheckConstraint("ck_course_indexes_active_ready", "NOT is_active OR status = 'ready'");
            t.HasCheckConstraint("ck_course_indexes_dimension", "embedding_dimension = 768");
            t.HasCheckConstraint("ck_course_indexes_course", "course_id > 0");
        });
        index.HasKey(x => new { x.CourseId, x.GenerationId });
        index.Property(x => x.GenerationId).ValueGeneratedNever();
        index.Property(x => x.Status).HasConversion(v => v.ToString().ToLowerInvariant(), v => Enum.Parse<AiIndexStatus>(v, true)).HasMaxLength(16);
        index.Property(x => x.IsActive).HasDefaultValue(false);
        index.Property(x => x.EmbeddingDimension).HasDefaultValue(768);
        index.Property(x => x.SourceFingerprint).HasMaxLength(64).IsRequired();
        index.Property(x => x.EmbeddingDigest).HasMaxLength(64).IsRequired();
        index.Property(x => x.EmbeddingModel).HasMaxLength(200).IsRequired();
        index.Property(x => x.NormalizationVersion).HasMaxLength(64).IsRequired();
        index.Property(x => x.ChunkingVersion).HasMaxLength(64).IsRequired();
        index.Property(x => x.PrefixVersion).HasMaxLength(64).IsRequired();
        index.Property(x => x.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        index.Property(x => x.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        index.HasIndex(x => x.CourseId).IsUnique().HasFilter("is_active").HasDatabaseName("ux_course_indexes_active_course");

        var chunk = builder.Entity<AiChunk>();
        chunk.ToTable("chunks", "ai", t =>
        {
            t.HasCheckConstraint("ck_chunks_source_type", "source_type IN ('course_metadata','section_metadata','lesson_metadata','article')");
            t.HasCheckConstraint("ck_chunks_source", "source_id > 0 AND chunk_index >= 0");
            t.HasCheckConstraint("ck_chunks_content", "length(btrim(content)) > 0");
        });
        chunk.HasKey(x => x.Id);
        chunk.Property(x => x.Id).ValueGeneratedNever();
        chunk.Property(x => x.SourceType).HasConversion(v => SourceName(v), v => ParseSource(v)).HasMaxLength(24);
        chunk.Property(x => x.Content).IsRequired();
        chunk.Property(x => x.ContentHash).HasMaxLength(64).IsRequired();
        chunk.Property(x => x.CourseTitle).IsRequired();
        chunk.Property(x => x.Embedding).HasColumnType("vector(768)").IsRequired();
        chunk.Property(x => x.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        chunk.HasOne(x => x.CourseIndex).WithMany(x => x.Chunks).HasForeignKey(x => new { x.CourseId, x.GenerationId }).OnDelete(DeleteBehavior.Cascade);
        chunk.HasIndex(x => new { x.CourseId, x.GenerationId, x.SourceType, x.SourceId, x.ChunkIndex }).IsUnique().HasDatabaseName("ux_chunks_source_position");
        chunk.HasIndex(x => new { x.CourseId, x.GenerationId }).HasDatabaseName("ix_chunks_course_generation");

        var job = builder.Entity<AiReindexJob>();
        job.ToTable("reindex_jobs", "ai", t =>
        {
            t.HasCheckConstraint("ck_reindex_jobs_status", "status IN ('queued','running','completed','failed','interrupted')");
            t.HasCheckConstraint("ck_reindex_jobs_counts", "source_count >= 0 AND chunk_count >= 0");
        });
        job.HasKey(x => x.Id);
        job.Property(x => x.Id).ValueGeneratedNever();
        job.Property(x => x.Status).HasConversion(v => v.ToString().ToLowerInvariant(), v => Enum.Parse<AiReindexJobStatus>(v, true)).HasMaxLength(16);
        job.Property(x => x.ErrorCode).HasMaxLength(100);
        job.Property(x => x.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        job.HasOne(x => x.CourseIndex).WithMany(x => x.Jobs).HasForeignKey(x => new { x.CourseId, x.GenerationId }).OnDelete(DeleteBehavior.Cascade);
        job.HasIndex(x => x.CourseId).IsUnique().HasFilter("status IN ('queued','running')").HasDatabaseName("ux_reindex_jobs_in_progress");
        job.HasIndex(x => new { x.CourseId, x.GenerationId }).HasDatabaseName("ix_reindex_jobs_course_generation");
        job.HasIndex(x => new { x.Status, x.CreatedAt }).HasDatabaseName("ix_reindex_jobs_status_created");

        var outbox = builder.Entity<AiReindexOutbox>();
        outbox.ToTable("course_reindex_outbox", "ai", t =>
        {
            t.HasCheckConstraint("ck_course_reindex_outbox_course", "course_id > 0");
            t.HasCheckConstraint("ck_course_reindex_outbox_status", "status IN ('pending','processing','succeeded','failed')");
            t.HasCheckConstraint("ck_course_reindex_outbox_attempts", "attempt_count >= 0");
        });
        outbox.HasKey(x => x.Id);
        outbox.Property(x => x.Id).ValueGeneratedOnAdd();
        outbox.Property(x => x.Reason).HasMaxLength(64).IsRequired();
        outbox.Property(x => x.Status).HasMaxLength(16).IsRequired();
        outbox.Property(x => x.LastError).HasMaxLength(2000);
        outbox.Property(x => x.NextAttemptAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        outbox.Property(x => x.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        outbox.HasIndex(x => new { x.Status, x.NextAttemptAt, x.Id })
            .HasDatabaseName("ix_course_reindex_outbox_claim");
        outbox.HasIndex(x => new { x.CourseId, x.Status })
            .HasDatabaseName("ix_course_reindex_outbox_course_status");

        var session = builder.Entity<AiChatSession>();
        session.ToTable("chat_sessions", "ai", t =>
        {
            t.HasCheckConstraint("ck_chat_sessions_course", "course_id > 0");
            t.HasCheckConstraint("ck_chat_sessions_user", "length(btrim(user_id)) > 0");
        });
        session.HasKey(x => x.Id);
        session.Property(x => x.Id).ValueGeneratedNever();
        session.Property(x => x.UserId).HasMaxLength(128).IsRequired();
        session.Property(x => x.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        session.Property(x => x.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        session.HasIndex(x => new { x.UserId, x.CourseId }).IsUnique().HasDatabaseName("ux_chat_sessions_user_course");

        var history = builder.Entity<AiChatHistory>();
        history.ToTable("chat_history", "ai", t =>
        {
            t.HasCheckConstraint("ck_chat_history_question", "length(btrim(question)) > 0");
            t.HasCheckConstraint("ck_chat_history_answer", "length(btrim(answer)) > 0");
            t.HasCheckConstraint("ck_chat_history_basis", "answer_basis IN ('course','model_knowledge','course_and_model_knowledge','out_of_scope')");
        });
        history.HasKey(x => x.Id);
        history.Property(x => x.Id).ValueGeneratedNever();
        history.Property(x => x.Question).IsRequired();
        history.Property(x => x.Answer).IsRequired();
        history.Property(x => x.AnswerBasis).HasMaxLength(32).IsRequired();
        history.Property(x => x.Sources).HasColumnType("jsonb").IsRequired();
        history.Property(x => x.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        history.HasOne(x => x.Session).WithMany(x => x.History).HasForeignKey(x => x.SessionId).OnDelete(DeleteBehavior.Cascade);
        history.HasIndex(x => new { x.SessionId, x.CreatedAt, x.Id }).HasDatabaseName("ix_chat_history_session_created");

        foreach (var type in new[] { typeof(AiCourseIndex), typeof(AiChunk), typeof(AiReindexJob), typeof(AiReindexOutbox), typeof(AiChatSession), typeof(AiChatHistory) })
        foreach (var property in builder.Model.FindEntityType(type)!.GetProperties())
            property.SetColumnName(Regex.Replace(property.Name, "([a-z0-9])([A-Z])", "$1_$2").ToLowerInvariant());
    }

    /// <summary>
    /// Chuyển loại nguồn nội dung sang chuỗi snake_case để lưu trong cơ sở dữ liệu; phát sinh ngoại lệ nếu giá trị enum không hợp lệ.
    /// </summary>
    private static string SourceName(AiSourceType type) => type switch
    {
        AiSourceType.CourseMetadata => "course_metadata", AiSourceType.SectionMetadata => "section_metadata",
        AiSourceType.LessonMetadata => "lesson_metadata", AiSourceType.Article => "article",
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };
    /// <summary>
    /// Chuyển chuỗi loại nguồn nội dung trong cơ sở dữ liệu thành giá trị enum tương ứng; phát sinh ngoại lệ nếu chuỗi không được hỗ trợ.
    /// </summary>
    private static AiSourceType ParseSource(string value) => value switch
    {
        "course_metadata" => AiSourceType.CourseMetadata, "section_metadata" => AiSourceType.SectionMetadata,
        "lesson_metadata" => AiSourceType.LessonMetadata, "article" => AiSourceType.Article,
        _ => throw new ArgumentException("Unknown AI source type.", nameof(value))
    };
}
