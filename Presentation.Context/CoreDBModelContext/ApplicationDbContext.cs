using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Presentation.Context.Initialization;
using Presentation.Model.Interfaces;
using Presentation.Models;
using Presentation.Common.Constants;

namespace Presentation.Context.CoreDBModelContext
{
    /// <summary>
    /// DbContext chính của hệ thống, quản lý Identity User và tất cả catalog entities
    /// Kế thừa IdentityDbContext để hỗ trợ ASP.NET Core Identity
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        /// <summary>Token xác thực người dùng (quên mật khẩu, xác thực email)</summary>
        public DbSet<UserActionToken> UserActionTokens { get; set; }

        /// <summary>Danh mục loại môn học (cấu trúc cây)</summary>
        public DbSet<CAT_SubjectCategory> CAT_SubjectCategories { get; set; }

        /// <summary>Danh mục địa bàn hành chính Tỉnh/Huyện/Xã</summary>
        public DbSet<CAT_Province> CAT_Provinces { get; set; }

        /// <summary>Danh mục ngành nghề (cấu trúc cây)</summary>
        public DbSet<CAT_Occupation> CAT_Occupations { get; set; }

        /// <summary>Danh mục loại kỳ thi (cấu trúc cây)</summary>
        public DbSet<CAT_ExamCategory> CAT_ExamCategories { get; set; }

        /// <summary>Danh mục loại tài liệu (danh sách phẳng)</summary>
        public DbSet<CAT_DocumentType> CAT_DocumentTypes { get; set; }

        /// <summary>Danh mục hình thức khóa học (danh sách phẳng)</summary>
        public DbSet<CAT_CourseType> CAT_CourseTypes { get; set; }

        /// <summary>Danh mục loại voucher (danh sách phẳng)</summary>
        public DbSet<CAT_VoucherType> CAT_VoucherTypes { get; set; }

        /// <summary>Danh mục yêu cầu đăng ký giảng viên (danh sách phẳng)</summary>
        public DbSet<CAT_InstructorApplicationRequirement> CAT_InstructorApplicationRequirements { get; set; }

        /// <summary>Danh mục trình độ/cấp độ (danh sách phẳng)</summary>
        public DbSet<CAT_Level> CAT_Levels { get; set; }

        /// <summary>Danh mục thẻ tag (danh sách phẳng)</summary>
        public DbSet<CAT_Tag> CAT_Tags { get; set; }

        /// <summary>Danh mục thang điểm đánh giá</summary>
        public DbSet<CAT_GradingRule> CAT_GradingRules { get; set; }

        /// <summary>Khóa học</summary>
        public DbSet<Course> Courses { get; set; }

        public DbSet<AiCourseIndex> AiCourseIndexes { get; set; }
        public DbSet<AiChunk> AiChunks { get; set; }
        public DbSet<AiReindexJob> AiReindexJobs { get; set; }
        public DbSet<AiReindexOutbox> AiReindexOutboxes { get; set; }
        public DbSet<AiChatSession> AiChatSessions { get; set; }
        public DbSet<AiChatHistory> AiChatHistory { get; set; }

        /// <summary>Đề thi</summary>
        public DbSet<Exam> Exams { get; set; }

        /// <summary>Câu hỏi</summary>
        public DbSet<Question> Questions { get; set; }

        /// <summary>Lựa chọn câu hỏi</summary>
        public DbSet<QuestionOption> QuestionOptions { get; set; }

        /// <summary>Liên kết đề thi - câu hỏi</summary>
        public DbSet<ExamQuestion> ExamQuestions { get; set; }

        /// <summary>Lịch sử thi của người dùng</summary>
        public DbSet<ExamAttempt> ExamAttempts { get; set; }

        /// <summary>Chi tiết câu hỏi trong bài thi</summary>
        public DbSet<AttemptQuestion> AttemptQuestions { get; set; }

        /// <summary>Đáp án người dùng nhập</summary>
        public DbSet<AttemptAnswer> AttemptAnswers { get; set; }

        /// <summary>Đăng ký khóa học</summary>
        public DbSet<Enrollment> Enrollments { get; set; }

        /// <summary>Ghi danh đề thi bán lẻ</summary>
        public DbSet<ExamEnrollment> ExamEnrollments { get; set; }

        /// <summary>Chương khóa học</summary>
        public DbSet<CourseSection> CourseSections { get; set; }

        /// <summary>Chương đã hoàn thành theo từng ghi danh.</summary>
        public DbSet<EnrollmentSectionCompletion> EnrollmentSectionCompletions { get; set; }

        /// <summary>Bài học</summary>
        public DbSet<Lesson> Lessons { get; set; }

        /// <summary>Video bài học</summary>
        public DbSet<Video> Videos { get; set; }

        /// <summary>Tài liệu bài học</summary>
        public DbSet<Resource> Resources { get; set; }

        /// <summary>Bài viết bài học</summary>
        public DbSet<Article> Articles { get; set; }

        /// <summary>Tài liệu người dùng</summary>
        public DbSet<UserDocument> UserDocuments { get; set; }

        /// <summary>Yêu cầu trở thành giảng viên</summary>
        public DbSet<InstructorRequest> InstructorRequests { get; set; }

        /// <summary>
        /// Chương trình voucher.
        /// </summary>
        public DbSet<Voucher> Vouchers { get; set; }

        /// <summary>
        /// Quyền voucher của người dùng.
        /// </summary>
        public DbSet<UserVoucher> UserVouchers { get; set; }

        /// <summary>
        /// Cấu hình campaign cấp voucher.
        /// </summary>
        public DbSet<VoucherGrantCampaign> VoucherGrantCampaigns { get; set; }

        /// <summary>
        /// Bộ điều kiện của từng campaign cấp voucher.
        /// </summary>
        public DbSet<VoucherGrantRules> VoucherGrantRules { get; set; }

        /// <summary>
        /// Kết quả cấp voucher theo từng user trong campaign.
        /// </summary>
        public DbSet<VoucherGrantCampaignResult> VoucherGrantCampaignResults { get; set; }

        /// <summary>
        /// Ledger reservation, consume và release voucher.
        /// </summary>
        public DbSet<VoucherUsage> VoucherUsages { get; set; }

        /// <summary>Đơn thanh toán</summary>
        public DbSet<PaymentOrder> PaymentOrders { get; set; }
        public DbSet<PaymentOrderItem> PaymentOrderItems { get; set; }

        /// <summary>Giao dịch thanh toán (webhook SePay)</summary>
        public DbSet<PaymentTransaction> PaymentTransactions { get; set; }

        /// <summary>Bằng cấp/chứng chỉ của người dùng</summary>
        public DbSet<Certificate> Certificates { get; set; }

        /// <summary>Bình luận đánh giá khóa học</summary>
        public DbSet<CourseComment> CourseComments { get; set; }

        /// <summary>Bình luận đánh giá đề thi</summary>
        public DbSet<ExamComment> ExamComments { get; set; }

        public DbSet<Report> Reports { get; set; }

        public DbSet<CourseEssayAssignment> CourseEssayAssignments { get; set; }
        public DbSet<CourseEssaySubmission> CourseEssaySubmissions { get; set; }

        /// <summary>Danh mục loại thông báo</summary>
        public DbSet<CAT_NotificationType> CAT_NotificationTypes { get; set; }

        /// <summary>Nội dung thông báo</summary>
        public DbSet<Notification> Notifications { get; set; }

        /// <summary>Trạng thái đọc thông báo của người dùng</summary>
        public DbSet<UserNotification> UserNotifications { get; set; }

        /// <summary>Phòng chat Q&A</summary>
        public DbSet<Conversation> Conversations { get; set; }

        /// <summary>Tin nhắn chat</summary>
        public DbSet<ChatMessage> ChatMessages { get; set; }

        /// <summary>
        /// Cấu hình model relationships và indexes
        /// </summary>
        public DbSet<NotificationOutbox> NotificationOutbox { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<CourseEssayAssignment>(entity =>
            {
                entity.ToTable("CourseEssayAssignments", table => table.HasCheckConstraint(
                    "CK_CourseEssayAssignments_PublicUrl", "\"PublicUrl\" IS NULL OR length(trim(\"PublicUrl\")) > 0"));
                entity.HasIndex(e => e.CourseId).IsUnique()
                    .HasFilter("\"Status\" <> -1");
                entity.HasOne(e => e.Course).WithMany().HasForeignKey(e => e.CourseId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<CourseEssaySubmission>(entity =>
            {
                entity.ToTable("CourseEssaySubmissions", table =>
                {
                    table.HasCheckConstraint("CK_CourseEssaySubmissions_Url", "length(trim(\"SubmissionUrl\")) > 0");
                    table.HasCheckConstraint("CK_CourseEssaySubmissions_Score", "\"Score\" IS NULL OR (\"Score\" >= 0 AND \"Score\" <= 10)");
                    table.HasCheckConstraint("CK_CourseEssaySubmissions_Grading", "(\"GradingResult\" = 0 AND \"GradedBy\" IS NULL AND \"GradedAt\" IS NULL AND \"Score\" IS NULL) OR (\"GradingResult\" IN (1, 2) AND \"GradedBy\" IS NOT NULL AND \"GradedAt\" IS NOT NULL)");
                });
                entity.Property(e => e.GradingResult).HasDefaultValue(EssayGradingResult.Pending);
                entity.HasIndex(e => new { e.AssignmentId, e.StudentId, e.CreatedAt });
                entity.HasIndex(e => new { e.AssignmentId, e.StudentId })
                    .IsUnique().HasDatabaseName("UX_CourseEssaySubmissions_OnePending")
                    .HasFilter("\"GradingResult\" = 0 AND \"Status\" <> -1");
                entity.HasIndex(e => new { e.AssignmentId, e.GradingResult });
                entity.HasOne(e => e.Assignment).WithMany(e => e.Submissions).HasForeignKey(e => e.AssignmentId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.Student).WithMany().HasForeignKey(e => e.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.Grader).WithMany().HasForeignKey(e => e.GradedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            builder.Entity<Report>(entity =>
            {
                entity.ToTable("Reports", table => table.HasCheckConstraint(
                    "CK_Reports_ExactlyOneTarget",
                    "(\"CourseId\" IS NOT NULL AND \"ExamId\" IS NULL) OR (\"CourseId\" IS NULL AND \"ExamId\" IS NOT NULL)"));
                entity.Property(e => e.ReportStatus).HasDefaultValue(ReportStatus.Pending);
                entity.HasIndex(e => new { e.UserId, e.CreatedAt });
                entity.HasIndex(e => new { e.CourseId, e.ReportStatus });
                entity.HasIndex(e => new { e.ExamId, e.ReportStatus });
                entity.HasIndex(e => new { e.ReportStatus, e.CreatedAt });
                entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.Resolver).WithMany().HasForeignKey(e => e.ResolvedBy).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.Course).WithMany().HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.Exam).WithMany().HasForeignKey(e => e.ExamId).OnDelete(DeleteBehavior.Restrict);
            });
            Presentation.Context.Configurations.AiModelConfiguration.Configure(builder, Database.IsNpgsql());

            builder.Entity<NotificationOutbox>(entity =>
            {
                entity.ToTable("NotificationOutbox");
                entity.HasIndex(item => item.EventKey).IsUnique();
                entity.HasIndex(item => new { item.SourceModule, item.NextAttemptAt, item.Id })
                    .HasFilter("\"DeliveredAt\" IS NULL");
                entity.Property(item => item.EventKey).HasMaxLength(200);
                entity.Property(item => item.SourceModule).HasMaxLength(30);
                entity.Property(item => item.RecipientUserId).HasMaxLength(450);
                entity.Property(item => item.TypeCode).HasMaxLength(100);
                entity.Property(item => item.Title).HasMaxLength(500);
                entity.Property(item => item.ActionUrl).HasMaxLength(1000);
                entity.Property(item => item.EntityType).HasMaxLength(50);
                entity.Property(item => item.TemplateData).HasColumnType("jsonb");
            });

            builder.ApplyConfiguration(new RoleConfiguration());
            builder.ApplyConfiguration(new UserConfiguration());
            builder.ApplyConfiguration(new UserRoleConfiguration());

            // === ApplicationUser ===
            builder.Entity<ApplicationUser>(entity =>
            {
                entity.HasOne(e => e.Province)
                    .WithMany()
                    .HasForeignKey(e => e.ProvinceId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.Occupation)
                    .WithMany()
                    .HasForeignKey(e => e.OccupationId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.Level)
                    .WithMany()
                    .HasForeignKey(e => e.LevelId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // === CAT_SubjectCategory ===
            builder.Entity<CAT_SubjectCategory>(entity =>
            {
                entity.HasIndex(e => e.Code).IsUnique();
                entity.HasIndex(e => e.Name);
                entity.HasIndex(e => e.ParentId);
                entity.HasIndex(e => e.Status);

                entity.HasOne(e => e.Parent)
                    .WithMany(e => e.Children)
                    .HasForeignKey(e => e.ParentId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            // === CAT_Province ===
            builder.Entity<CAT_Province>(entity =>
            {
                entity.HasIndex(e => e.Code).IsUnique();
                entity.HasIndex(e => e.Name);
                entity.HasIndex(e => e.ParentId);
                entity.HasIndex(e => e.Status);

                entity.HasOne(e => e.Parent)
                    .WithMany(e => e.Children)
                    .HasForeignKey(e => e.ParentId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            // === CAT_Occupation ===
            builder.Entity<CAT_Occupation>(entity =>
            {
                entity.HasIndex(e => e.Code).IsUnique();
                entity.HasIndex(e => e.Name);
                entity.HasIndex(e => e.ParentId);
                entity.HasIndex(e => e.Status);

                entity.HasOne(e => e.Parent)
                    .WithMany(e => e.Children)
                    .HasForeignKey(e => e.ParentId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            // === CAT_ExamCategory ===
            builder.Entity<CAT_ExamCategory>(entity =>
            {
                entity.HasIndex(e => e.Code).IsUnique();
                entity.HasIndex(e => e.Name);
                entity.HasIndex(e => e.ParentId);
                entity.HasIndex(e => e.Status);

                entity.HasOne(e => e.Parent)
                    .WithMany(e => e.Children)
                    .HasForeignKey(e => e.ParentId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            // === CAT_DocumentType ===
            builder.Entity<CAT_DocumentType>(entity =>
            {
                entity.HasIndex(e => e.Code).IsUnique();
                entity.HasIndex(e => e.Name);
                entity.HasIndex(e => e.Status);
            });

            // === CAT_CourseType ===
            builder.Entity<CAT_CourseType>(entity =>
            {
                entity.HasIndex(e => e.Code).IsUnique();
                entity.HasIndex(e => e.Name);
                entity.HasIndex(e => e.Status);
            });

            // === CAT_VoucherType ===
            builder.Entity<CAT_VoucherType>(entity =>
            {
                entity.HasIndex(e => e.Code).IsUnique();
                entity.HasIndex(e => e.Name);
                entity.HasIndex(e => e.Status);
            });

            // === CAT_Tag ===
            builder.Entity<CAT_Tag>(entity =>
            {
                entity.HasIndex(e => e.Code).IsUnique();
                entity.HasIndex(e => e.Name);
                entity.HasIndex(e => e.Status);
            });

            // === CAT_InstructorApplicationRequirement ===
            builder.Entity<CAT_InstructorApplicationRequirement>(entity =>
            {
                entity.HasIndex(e => e.Code).IsUnique();
                entity.HasIndex(e => e.Name);
                entity.HasIndex(e => e.Status);
            });

            // === CAT_Level ===
            builder.Entity<CAT_Level>(entity =>
            {
                entity.HasIndex(e => e.Code).IsUnique();
                entity.HasIndex(e => e.Name);
                entity.HasIndex(e => e.Status);
            });

            // === CAT_GradingRule ===
            builder.Entity<CAT_GradingRule>(entity =>
            {
                entity.HasIndex(e => e.Code).IsUnique();
                entity.HasIndex(e => e.Name);
                entity.HasIndex(e => e.Status);

                entity.ToTable(t => t.HasCheckConstraint(
                    "CK_CAT_GradingRules_ScoreRange",
                    "\"MinScore\" <= \"MaxScore\""));
            });

            // === Course ===
            builder.Entity<Course>(entity =>
            {
                entity.Property(e => e.HasCertificate).HasDefaultValue(false);
                // Gửi cả null khi được gán rõ; default false vẫn áp dụng cho INSERT bỏ qua cột.
                entity.Property(e => e.HasEssay).HasDefaultValue(false).ValueGeneratedNever();
                entity.HasIndex(e => e.CourseTypeId);
                entity.HasIndex(e => e.CreatorId);
                entity.HasIndex(e => e.TagId);
                entity.HasIndex(e => e.SubjectCategoryId);
                entity.HasIndex(e => e.Status);

                entity.HasOne(e => e.CourseType)
                    .WithMany(e => e.Courses)
                    .HasForeignKey(e => e.CourseTypeId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Creator)
                    .WithMany(e => e.CreatedCourses)
                    .HasForeignKey(e => e.CreatorId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Tag)
                    .WithMany(e => e.Courses)
                    .HasForeignKey(e => e.TagId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.SubjectCategory)
                    .WithMany(e => e.Courses)
                    .HasForeignKey(e => e.SubjectCategoryId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // === Exam ===
            builder.Entity<Exam>(entity =>
            {
                entity.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Exams_QuestionsPerAttempt_Positive", "\"QuestionsPerAttempt\" > 0");
                    t.HasCheckConstraint("CK_Exams_PassingScore_Range", "\"PassingScore\" IS NULL OR (\"PassingScore\" >= 0 AND \"PassingScore\" <= 10)");
                });
                entity.Property(e => e.QuestionsPerAttempt).HasDefaultValue(10);
                entity.HasIndex(e => e.CreatorId);
                entity.HasIndex(e => e.CourseId);
                entity.HasIndex(e => e.ExamCategoryId);
                entity.HasIndex(e => e.Status);

                entity.HasOne(e => e.Creator)
                    .WithMany(e => e.CreatedExams)
                    .HasForeignKey(e => e.CreatorId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Course)
                    .WithMany(e => e.Exams)
                    .HasForeignKey(e => e.CourseId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.ExamCategory)
                    .WithMany(e => e.Exams)
                    .HasForeignKey(e => e.ExamCategoryId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.Lesson)
                    .WithOne()
                    .HasForeignKey<Exam>(e => e.LessonId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // === Question ===
            builder.Entity<Question>(entity =>
            {
                entity.HasIndex(e => e.CreatorId);
                entity.HasIndex(e => e.Status);

                entity.HasOne(e => e.Creator)
                    .WithMany(e => e.CreatedQuestions)
                    .HasForeignKey(e => e.CreatorId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // === QuestionOption ===
            builder.Entity<QuestionOption>(entity =>
            {
                entity.HasIndex(e => e.QuestionId);

                entity.HasOne(e => e.Question)
                    .WithMany(e => e.Options)
                    .HasForeignKey(e => e.QuestionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // === ExamQuestion ===
            builder.Entity<ExamQuestion>(entity =>
            {
                entity.HasKey(e => new { e.ExamId, e.QuestionId });

                entity.HasIndex(e => e.QuestionId);

                entity.HasOne(e => e.Exam)
                    .WithMany(e => e.ExamQuestions)
                    .HasForeignKey(e => e.ExamId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Question)
                    .WithMany(e => e.ExamQuestions)
                    .HasForeignKey(e => e.QuestionId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // === ExamAttempt ===
            builder.Entity<ExamAttempt>(entity =>
            {
                entity.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_ExamAttempts_Score_Range", "\"Score\" IS NULL OR (\"Score\" >= 0 AND \"Score\" <= 10)");
                    t.HasCheckConstraint("CK_ExamAttempts_PassingScoreSnapshot_Range", "\"PassingScoreSnapshot\" IS NULL OR (\"PassingScoreSnapshot\" >= 0 AND \"PassingScoreSnapshot\" <= 10)");
                });
                entity.HasIndex(e => e.ExamId);
                entity.HasIndex(e => e.UserId);

                entity.HasOne(e => e.Exam)
                    .WithMany(e => e.Attempts)
                    .HasForeignKey(e => e.ExamId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.User)
                    .WithMany(e => e.ExamAttempts)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // === AttemptQuestion ===
            builder.Entity<AttemptQuestion>(entity =>
            {
                entity.HasIndex(e => new { e.AttemptId, e.QuestionId }).IsUnique();
                entity.HasIndex(e => e.QuestionId);

                entity.HasOne(e => e.Attempt)
                    .WithMany(e => e.AttemptQuestions)
                    .HasForeignKey(e => e.AttemptId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Question)
                    .WithMany()
                    .HasForeignKey(e => e.QuestionId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // === AttemptAnswer ===
            builder.Entity<AttemptAnswer>(entity =>
            {
                entity.HasIndex(e => new { e.AttemptId, e.QuestionId }).IsUnique();
                entity.HasIndex(e => e.QuestionId);
                entity.HasIndex(e => e.SelectedOptionId);

                entity.HasOne(e => e.Attempt)
                    .WithMany(e => e.AttemptAnswers)
                    .HasForeignKey(e => e.AttemptId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Question)
                    .WithMany()
                    .HasForeignKey(e => e.QuestionId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.SelectedOption)
                    .WithMany()
                    .HasForeignKey(e => e.SelectedOptionId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // === Enrollment ===
            builder.Entity<Enrollment>(entity =>
            {
                entity.HasKey(e => new { e.UserId, e.CourseId });

                entity.HasIndex(e => e.CourseId);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.PaymentOrderId);

                entity.HasOne(e => e.User)
                    .WithMany(e => e.Enrollments)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Course)
                    .WithMany(e => e.Enrollments)
                    .HasForeignKey(e => e.CourseId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.PaymentOrder)
                    .WithMany(e => e.Enrollments)
                    .HasForeignKey(e => e.PaymentOrderId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // === EnrollmentSectionCompletion ===
            builder.Entity<EnrollmentSectionCompletion>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.HasIndex(e => new { e.UserId, e.CourseId, e.SectionId }).IsUnique();
                entity.HasIndex(e => e.SectionId);

                entity.HasOne<Enrollment>()
                    .WithMany()
                    .HasForeignKey(e => new { e.UserId, e.CourseId })
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<CourseSection>()
                    .WithMany()
                    .HasForeignKey(e => e.SectionId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // === ExamEnrollment ===
            builder.Entity<ExamEnrollment>(entity =>
            {
                entity.HasKey(e => new { e.UserId, e.ExamId });

                entity.HasIndex(e => e.ExamId);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.PaymentOrderId);

                entity.HasOne(e => e.User)
                    .WithMany(e => e.ExamEnrollments)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Exam)
                    .WithMany(e => e.Enrollments)
                    .HasForeignKey(e => e.ExamId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.PaymentOrder)
                    .WithMany(e => e.ExamEnrollments)
                    .HasForeignKey(e => e.PaymentOrderId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // === CourseSection ===
            builder.Entity<CourseSection>(entity =>
            {
                entity.HasIndex(e => e.CourseId);

                entity.HasOne(e => e.Course)
                    .WithMany(e => e.Sections)
                    .HasForeignKey(e => e.CourseId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // === Lesson ===
            builder.Entity<Lesson>(entity =>
            {
                entity.HasIndex(e => e.SectionId);

                entity.HasOne(e => e.Section)
                    .WithMany(e => e.Lessons)
                    .HasForeignKey(e => e.SectionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // === Video ===
            builder.Entity<Video>(entity =>
            {
                entity.HasIndex(e => e.LessonId).IsUnique();
                entity.HasIndex(e => e.VideoStatus);
                entity.HasIndex(e => e.JobId);

                entity.HasOne(e => e.Lesson)
                    .WithOne()
                    .HasForeignKey<Video>(e => e.LessonId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // === Resource ===
            builder.Entity<Resource>(entity =>
            {
                entity.HasIndex(e => e.LessonId).IsUnique();
                entity.HasIndex(e => e.DocumentTypeId);

                entity.HasOne(e => e.Lesson)
                    .WithOne()
                    .HasForeignKey<Resource>(e => e.LessonId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.DocumentType)
                    .WithMany(e => e.Resources)
                    .HasForeignKey(e => e.DocumentTypeId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // === Article ===
            builder.Entity<Article>(entity =>
            {
                entity.HasIndex(e => e.LessonId).IsUnique();

                entity.HasOne(e => e.Lesson)
                    .WithOne()
                    .HasForeignKey<Article>(e => e.LessonId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // === UserDocument ===
            builder.Entity<UserDocument>(entity =>
            {
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.ApplicationTypeId);
                entity.HasIndex(e => e.Status);

                entity.HasOne(e => e.User)
                    .WithMany(e => e.UserDocuments)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.ApplicationType)
                    .WithMany(e => e.UserDocuments)
                    .HasForeignKey(e => e.ApplicationTypeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // === InstructorRequest ===
            builder.Entity<InstructorRequest>(entity =>
            {
                entity.HasIndex(e => e.UserId);

                entity.HasOne(e => e.User)
                    .WithMany(e => e.InstructorRequests)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // === Voucher ===
            builder.Entity<Voucher>(entity =>
            {
                entity.HasIndex(e => e.Code).IsUnique();
                entity.HasIndex(e => e.VoucherTypeId);
                entity.HasIndex(e => e.Status);
                entity.HasCheckConstraint("CK_Vouchers_MinOrderAmount_NonNegative", "\"MinOrderAmount\" >= 0");
                entity.HasCheckConstraint("CK_Vouchers_MaxDiscountAmount_NonNegative", "\"MaxDiscountAmount\" IS NULL OR \"MaxDiscountAmount\" > 0");
                entity.HasCheckConstraint("CK_Vouchers_UsageCounters_NonNegative", "\"CurrentUsage\" >= 0 AND \"ReservedUsage\" >= 0");
                entity.HasCheckConstraint("CK_Vouchers_MaxUsage_Quota", "\"MaxUsage\" = 0 OR \"CurrentUsage\" + \"ReservedUsage\" <= \"MaxUsage\"");

                entity.HasOne(e => e.VoucherType)
                    .WithMany(e => e.Vouchers)
                    .HasForeignKey(e => e.VoucherTypeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // === UserVoucher ===
            builder.Entity<UserVoucher>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.HasIndex(e => new { e.UserId, e.VoucherId });
                entity.HasIndex(e => e.VoucherId);
                entity.HasIndex(e => e.PaymentOrderId);
                entity.HasIndex(e => e.GrantCampaignId);

                entity.HasOne(e => e.User)
                    .WithMany(e => e.UserVouchers)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Voucher)
                    .WithMany(e => e.UserVouchers)
                    .HasForeignKey(e => e.VoucherId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.PaymentOrder)
                    .WithMany()
                    .HasForeignKey(e => e.PaymentOrderId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.GrantCampaign)
                    .WithMany(e => e.UserVouchers)
                    .HasForeignKey(e => e.GrantCampaignId)
                    .OnDelete(DeleteBehavior.Restrict);

            });

            // === PaymentOrder ===
            builder.Entity<PaymentOrder>(entity =>
            {
                entity.HasIndex(e => e.Code).IsUnique();
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.VoucherId);
                entity.HasIndex(e => e.OrderStatus);
                entity.HasIndex(e => new { e.UserId, e.RequestId })
                    .IsUnique()
                    .HasFilter("\"RequestId\" IS NOT NULL");

                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Voucher)
                    .WithMany()
                    .HasForeignKey(e => e.VoucherId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            builder.Entity<PaymentOrderItem>(entity =>
            {
                entity.HasKey(e => new { e.PaymentOrderId, e.ItemType, e.ItemId });
                entity.HasOne(e => e.PaymentOrder)
                    .WithMany(e => e.Items)
                    .HasForeignKey(e => e.PaymentOrderId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // === VoucherGrantCampaign ===
            builder.Entity<VoucherGrantCampaign>(entity =>
            {
                entity.HasIndex(e => e.VoucherId);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.BusinessStatus);
                entity.HasOne(e => e.Voucher)
                    .WithMany(e => e.GrantCampaigns)
                    .HasForeignKey(e => e.VoucherId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // === VoucherGrantRules ===
            builder.Entity<VoucherGrantRules>(entity =>
            {
                entity.HasIndex(e => e.CampaignId).IsUnique();
                entity.HasIndex(e => e.Status);
                entity.OwnsOne(e => e.EnrolledCourses, range =>
                {
                    range.Property(x => x.Min).HasColumnName("EnrolledCourses_Min");
                    range.Property(x => x.Max).HasColumnName("EnrolledCourses_Max");
                });
                entity.OwnsOne(e => e.EnrolledExams, range =>
                {
                    range.Property(x => x.Min).HasColumnName("EnrolledExams_Min");
                    range.Property(x => x.Max).HasColumnName("EnrolledExams_Max");
                });
                entity.OwnsOne(e => e.EnrolledProductsTotal, range =>
                {
                    range.Property(x => x.Min).HasColumnName("EnrolledProductsTotal_Min");
                    range.Property(x => x.Max).HasColumnName("EnrolledProductsTotal_Max");
                });
                entity.OwnsOne(e => e.CertificateCount, range =>
                {
                    range.Property(x => x.Min).HasColumnName("CertificateCount_Min");
                    range.Property(x => x.Max).HasColumnName("CertificateCount_Max");
                });
                entity.OwnsOne(e => e.PublishedCourses, range =>
                {
                    range.Property(x => x.Min).HasColumnName("PublishedCourses_Min");
                    range.Property(x => x.Max).HasColumnName("PublishedCourses_Max");
                });
                entity.OwnsOne(e => e.PublishedExams, range =>
                {
                    range.Property(x => x.Min).HasColumnName("PublishedExams_Min");
                    range.Property(x => x.Max).HasColumnName("PublishedExams_Max");
                });
                entity.OwnsOne(e => e.PublishedProductsTotal, range =>
                {
                    range.Property(x => x.Min).HasColumnName("PublishedProductsTotal_Min");
                    range.Property(x => x.Max).HasColumnName("PublishedProductsTotal_Max");
                });
                entity.OwnsOne(e => e.PaidAmount, amount =>
                {
                    amount.Property(x => x.Min).HasColumnName("PaidAmount_Min").HasColumnType("numeric(18,2)");
                    amount.Property(x => x.Max).HasColumnName("PaidAmount_Max").HasColumnType("numeric(18,2)");
                    amount.Property(x => x.PaidFromUtc).HasColumnName("PaidAmount_PaidFromUtc");
                    amount.Property(x => x.PaidToUtc).HasColumnName("PaidAmount_PaidToUtc");
                });

                entity.HasOne(e => e.Campaign)
                    .WithOne(e => e.Rules)
                    .HasForeignKey<VoucherGrantRules>(e => e.CampaignId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // === VoucherGrantCampaignResult ===
            builder.Entity<VoucherGrantCampaignResult>(entity =>
            {
                entity.HasKey(e => new { e.CampaignId, e.UserId });
                entity.HasIndex(e => new { e.Status, e.CampaignId });
                entity.HasIndex(e => e.UserId);

                entity.HasOne(e => e.Campaign)
                    .WithMany(e => e.Results)
                    .HasForeignKey(e => e.CampaignId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // === VoucherUsage ===
            builder.Entity<VoucherUsage>(entity =>
            {
                entity.HasIndex(e => e.PaymentOrderId).IsUnique();
                entity.HasIndex(e => new { e.VoucherId, e.Status, e.ReservedUntil });
                entity.HasIndex(e => new { e.UserVoucherId, e.Status })
                    .IsUnique()
                    .HasFilter("\"Status\" IN (0, 1)");
                entity.HasCheckConstraint("CK_VoucherUsages_DiscountAmount_NonNegative", "\"DiscountAmount\" >= 0");

                entity.HasOne(e => e.UserVoucher)
                    .WithMany(e => e.Usages)
                    .HasForeignKey(e => e.UserVoucherId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Voucher)
                    .WithMany(e => e.Usages)
                    .HasForeignKey(e => e.VoucherId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.PaymentOrder)
                    .WithMany(e => e.VoucherUsages)
                    .HasForeignKey(e => e.PaymentOrderId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // === PaymentTransaction ===
            builder.Entity<PaymentTransaction>(entity =>
            {
                entity.HasIndex(e => e.GatewayTransactionId).IsUnique();
                entity.HasIndex(e => e.PaymentOrderId);
                entity.HasIndex(e => e.PaymentCode);
                entity.HasIndex(e => e.ProcessStatus);

                entity.HasOne(e => e.PaymentOrder)
                    .WithMany(e => e.Transactions)
                    .HasForeignKey(e => e.PaymentOrderId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // === UserActionToken ===
            builder.Entity<UserActionToken>(entity =>
            {
                entity.HasIndex(e => e.TokenHash).IsUnique();

                entity.HasOne(e => e.User)
                    .WithMany(e => e.ListUserActionToken)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // === Certificate ===
            builder.Entity<Certificate>(entity =>
            {
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.CourseId);
                entity.HasIndex(e => e.ExamId);
                entity.HasIndex(e => e.CertificateNumber).IsUnique();

                entity.HasOne(e => e.User)
                    .WithMany(e => e.Certificates)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Course)
                    .WithMany(e => e.Certificates)
                    .HasForeignKey(e => e.CourseId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.Exam)
                    .WithMany(e => e.Certificates)
                    .HasForeignKey(e => e.ExamId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // === CourseComment ===
            builder.Entity<CourseComment>(entity =>
            {
                entity.HasIndex(e => new { e.UserId, e.CourseId })
                    .IsUnique().HasDatabaseName("UX_CourseComments_UserRating")
                    .HasFilter(""" "ParentCommentId" IS NULL AND "Rating" IS NOT NULL AND "Status" <> -1 """);

                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.CourseId);

                entity.HasOne(e => e.User)
                    .WithMany(e => e.CourseComments)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Course)
                    .WithMany(e => e.Comments)
                    .HasForeignKey(e => e.CourseId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.ParentComment)
                    .WithMany(e => e.Replies)
                    .HasForeignKey(e => e.ParentCommentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // === ExamComment ===
            builder.Entity<ExamComment>(entity =>
            {
                entity.HasIndex(e => new { e.UserId, e.ExamId })
                    .IsUnique().HasDatabaseName("UX_ExamComments_UserRating")
                    .HasFilter(""" "ParentCommentId" IS NULL AND "Rating" IS NOT NULL AND "Status" <> -1 """);

                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.ExamId);

                entity.HasOne(e => e.User)
                    .WithMany(e => e.ExamComments)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Exam)
                    .WithMany(e => e.Comments)
                    .HasForeignKey(e => e.ExamId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.ParentComment)
                    .WithMany(e => e.Replies)
                    .HasForeignKey(e => e.ParentCommentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // === CAT_NotificationType ===
            builder.Entity<CAT_NotificationType>(entity =>
            {
                entity.HasIndex(e => e.Code).IsUnique();
                entity.HasIndex(e => e.Name);
                entity.HasIndex(e => e.Status);
            });

            // === Notification ===
            builder.Entity<Notification>(entity =>
            {
                entity.HasIndex(e => e.EventKey).IsUnique();
                entity.HasIndex(e => e.NotificationTypeId);
                entity.HasIndex(e => e.CreatedAt);
                entity.HasIndex(e => new { e.EntityType, e.EntityId });

                entity.HasOne(e => e.NotificationType)
                    .WithMany(e => e.Notifications)
                    .HasForeignKey(e => e.NotificationTypeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // === UserNotification ===
            builder.Entity<UserNotification>(entity =>
            {
                entity.HasKey(e => new { e.UserId, e.NotificationId });

                entity.HasIndex(e => e.NotificationId);
                entity.HasIndex(e => e.IsRead);

                entity.HasOne(e => e.Notification)
                    .WithMany(e => e.UserNotifications)
                    .HasForeignKey(e => e.NotificationId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.User)
                    .WithMany(e => e.UserNotifications)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // === Conversation ===
            builder.Entity<Conversation>(entity =>
            {
                entity.HasIndex(e => new { e.StudentId, e.InstructorId, e.CourseId }).IsUnique();
                entity.HasIndex(e => e.LastMessageAt);

                entity.HasOne(e => e.Student)
                    .WithMany(e => e.StudentConversations)
                    .HasForeignKey(e => e.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Instructor)
                    .WithMany(e => e.InstructorConversations)
                    .HasForeignKey(e => e.InstructorId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Course)
                    .WithMany(e => e.Conversations)
                    .HasForeignKey(e => e.CourseId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // === ChatMessage ===
            builder.Entity<ChatMessage>(entity =>
            {
                entity.HasIndex(e => new { e.ConversationId, e.Id });
                entity.HasIndex(e => new { e.SenderId, e.ClientMessageId }).IsUnique();
                entity.HasIndex(e => e.IsRead);

                entity.HasOne(e => e.Conversation)
                    .WithMany(e => e.Messages)
                    .HasForeignKey(e => e.ConversationId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Sender)
                    .WithMany(e => e.SentMessages)
                    .HasForeignKey(e => e.SenderId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

        /// <summary>
        /// Tự động gán CreatedAt, UpdatedAt khi thêm/sửa bản ghi
        /// Áp dụng cho ApplicationUser và tất cả entity kế thừa BaseEntity
        /// </summary>
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity is ApplicationUser || e.Entity is BaseEntity)
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            foreach (var entry in entries)
            {
                var now = DateTime.UtcNow;
                if (entry.Property("UpdatedAt") != null)
                {
                    entry.Property("UpdatedAt").CurrentValue = now;
                }
                if (entry.State == EntityState.Added && entry.Property("CreatedAt") != null)
                {
                    entry.Property("CreatedAt").CurrentValue = now;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
