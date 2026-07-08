# Hướng dẫn thay đổi API Controller

## Checklist bắt buộc trước khi sửa/tạo Controller

### 1. Đọc hiểu context
- [ ] Đọc controller hiện tại (nếu sửa)
- [ ] Đọc DTO/ViewModel liên quan
- [ ] Đọc service interface + implementation
- [ ] Đọc repository interface + implementation
- [ ] Đọc entity (nếu mapping)
- [ ] Đọc AutoMapper profile (nếu có mapping mới)
- [ ] Đọc resource file (.resx) cho localization messages
- [ ] Kiểm tra auth attributes (`[Authorize]`, `[AllowAnonymous]`, `[EdotAuth]`)

### 2. Route & HTTP Method Convention
- Controller route: `[Route("api/[controller]/[action]")]` hoặc `[Route("api/[controller]")]`
- Action naming theo HTTP verb + chức năng
- `[NonAction]` nếu action không phải public endpoint
- Pagination endpoints dùng `PagingRequest` format

### 3. Response Envelope Convention
- Mọi response được wrap qua `ReturnResponseAttribute` (global filter)
- Success: `return Ok(data)` → `{ success: true, data: {...} }`
- Error: `return BadRequest(_localizer["Key"].Value)` → `{ success: false, error: "..." }`
- Not found: `return NotFound(_localizer["Key"].Value)`
- Exception: để `ApiExceptionFilterAttribute` xử lý, hoặc try-catch với `_logger.LogError` + `return StatusCode(500, ...)`

### 4. Action Body Pattern
```csharp
[HttpPost]
[AllowAnonymous]
public async Task<IActionResult> ActionName([FromBody] RequestDto request)
{
    try
    {
        // 1. Validate input (business rules)
        if (something) return BadRequest(_localizer["Key"].Value);

        // 2. Process via service
        var result = await _service.DoSomething(request);

        // 3. Return
        return Ok(result);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error message.");
        return StatusCode(500, _localizer["Key"].Value);
    }
}
```

### 5. Validation
- DataAnnotations trên DTO properties (`[Required]`, `[Range]`, etc.)
- Business validation trong controller action
- FluentValidation validators (khi đã cấu hình đầy đủ)

### 6. Localization
- Inject `IStringLocalizerFactory` → `_localizer`
- Resource key convention: `{ControllerName}_{Key}`
- Message trong resource files (`{ControllerName}.vi.resx`, `{ControllerName}.en.resx`)

### 7. AutoMapper
- Mapping từ Entity → VM trong controller action
- Mapping từ CreateVM → Entity trong create action
- Cập nhật `AutoMapperConfiguration.cs` nếu có mapping mới

### 8. Authentication & Authorization
- `[AllowAnonymous]` cho public endpoints (register, login)
- Controller không có `[AllowAnonymous]` thì mặc định require auth (do global AuthorizeFilter)
- `[Authorize(Roles = "...")]` cho role-based access

## Verification Checklist
- [ ] Build compiles (`dotnet build`)
- [ ] Route + HTTP method đúng
- [ ] Auth attributes đúng (anonymous vs authenticated)
- [ ] DTO/ViewModel và AutoMapper mapping sync
- [ ] Localization messages trong .resx file
- [ ] Exception handling + logging đầy đủ
- [ ] Response envelope format đúng
