using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Presentation.Model.Interfaces;
using Presentation.Models;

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

        /// <summary>Danh mục loại tài liệu (cấu trúc cây)</summary>
        public DbSet<CAT_DocumentCategory> CAT_DocumentCategories { get; set; }

        /// <summary>Danh mục loại khóa học (cấu trúc cây)</summary>
        public DbSet<CAT_CourseCategory> CAT_CourseCategories { get; set; }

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

        /// <summary>
        /// Cấu hình model relationships và indexes
        /// </summary>
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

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

            // === CAT_DocumentCategory ===
            builder.Entity<CAT_DocumentCategory>(entity =>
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

            // === CAT_CourseCategory ===
            builder.Entity<CAT_CourseCategory>(entity =>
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
                    "MinScore <= MaxScore"));
            });

            // === UserActionToken ===
            builder.Entity<UserActionToken>(entity =>
            {
                entity.HasIndex(e => e.TokenHash).IsUnique();

                entity.HasOne(e => e.ApplicationUser)
                    .WithMany(e => e.ListUserActionToken)
                    .HasForeignKey(e => e.ApplicationUserId)
                    .OnDelete(DeleteBehavior.Cascade);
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
