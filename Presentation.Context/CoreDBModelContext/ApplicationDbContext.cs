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
        public DbSet<CatalogSubjectCategory> CatalogSubjectCategories { get; set; }

        /// <summary>Danh mục địa bàn hành chính Tỉnh/Huyện/Xã</summary>
        public DbSet<CatalogProvince> CatalogProvinces { get; set; }

        /// <summary>Danh mục ngành nghề (cấu trúc cây)</summary>
        public DbSet<CatalogOccupation> CatalogOccupations { get; set; }

        /// <summary>Danh mục loại tài liệu (cấu trúc cây)</summary>
        public DbSet<CatalogDocumentCategory> CatalogDocumentCategories { get; set; }

        /// <summary>Danh mục loại khóa học (cấu trúc cây)</summary>
        public DbSet<CatalogCourseCategory> CatalogCourseCategories { get; set; }

        /// <summary>Danh mục loại kỳ thi (cấu trúc cây)</summary>
        public DbSet<CatalogExamCategory> CatalogExamCategories { get; set; }

        /// <summary>Danh mục loại tài liệu (danh sách phẳng)</summary>
        public DbSet<CatalogDocumentType> CatalogDocumentTypes { get; set; }

        /// <summary>Danh mục hình thức khóa học (danh sách phẳng)</summary>
        public DbSet<CatalogCourseType> CatalogCourseTypes { get; set; }

        /// <summary>Danh mục loại voucher (danh sách phẳng)</summary>
        public DbSet<CatalogVoucherType> CatalogVoucherTypes { get; set; }

        /// <summary>Danh mục yêu cầu đăng ký giảng viên (danh sách phẳng)</summary>
        public DbSet<CatalogInstructorApplicationRequirement> CatalogInstructorApplicationRequirements { get; set; }

        /// <summary>Danh mục trình độ/cấp độ (danh sách phẳng)</summary>
        public DbSet<CatalogLevel> CatalogLevels { get; set; }

        /// <summary>Danh mục thẻ tag (danh sách phẳng)</summary>
        public DbSet<CatalogTag> CatalogTags { get; set; }

        /// <summary>Danh mục thang điểm đánh giá</summary>
        public DbSet<CatalogGradingRule> CatalogGradingRules { get; set; }

        /// <summary>
        /// Cấu hình model relationships và indexes
        /// </summary>
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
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
