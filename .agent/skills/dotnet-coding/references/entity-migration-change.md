# Hướng dẫn thay đổi Entity / Migration

## Checklist bắt buộc

### 1. Đọc hiểu context
- [ ] Đọc entity hiện tại (class + [Table] attribute)
- [ ] Đọc ApplicationDbContext (DbSet + HasQueryFilter + SaveChangesAsync overrides)
- [ ] Đọc migration hiện tại (`dotnet ef migrations list`)
- [ ] Đọc DTO/ViewModel liên quan
- [ ] Đọc AutoMapper profile
- [ ] Đọc service có CRUD entity này
- [ ] Đọc controller gọi service

### 2. Entity Conventions
- Entity class kế thừa `BaseEntity` (hoặc implement `IBaseEntity`)
- `[Table("TableName")]` attribute trên class
- `[Key]` + `[DatabaseGenerated(DatabaseGeneratedOption.Identity)]` trên Id
- String properties: nullable hoặc `= string.Empty`
- Navigation properties: `virtual` + `[ForeignKey("PropertyName")]`
- Collection properties: `virtual ICollection<T>` + initialized `= new List<T>()`
- Soft delete: `Status = GeneralStatus.Deleted`

### 3. ApplicationUser Extensions
- Kế thừa `IdentityUser` — không kế thừa `BaseEntity`
- Thêm audit fields manually: `CreatedAt`, `UpdatedAt`, `Status`
- `[Index(nameof(GoogleId), IsUnique = true)]` — unique index cho Google SSO
- `[Index(nameof(CreatedAt))]` — index cho sorting
- Navigation: `ICollection<UserActionToken> ActionTokens`

### 4. Migration Creation
Chỉ tạo migration khi schema change rõ ràng:
```bash
dotnet ef migrations add {MigrationName} --project Presentation.Context --startup-project Presentation.Authentication.API
```

### 5. Sync Requirements
Khi thêm field vào entity, cần sync:
- [ ] DTO/ViewModel (request + response)
- [ ] AutoMapper mapping (CreateMap trong AutoMapperConfiguration.cs)
- [ ] FluentValidation validator (nếu có)
- [ ] Localization messages nếu cần
- [ ] Controller action nếu expose field mới
- [ ] HasQueryFilter nếu field ảnh hưởng soft-delete

### 6. Table Naming Convention
- Identity tables mặc định: AspNetUsers, AspNetRoles, AspNetUserRoles, etc.
- Custom tables: `{Prefix}_{Name}` (e.g., `UserActionTokens`)
- Entity class trong `Presentation.Context/CoreDBModelContext/`

## Verification Checklist
- [ ] Entity/DbContext/Migration nhất quán
- [ ] Public DTOs synced với entity changes
- [ ] AutoMapper mapping updated
- [ ] `dotnet build` thành công
- [ ] Migration diff hợp lý (kiểm tra với `dotnet ef migrations script`)
- [ ] Không chạy `dotnet ef database update` trên production nếu không có yêu cầu
