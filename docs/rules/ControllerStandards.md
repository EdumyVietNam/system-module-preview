# Controller Standards

## [!] Base Controller Pattern

```csharp
[ApiController]
[Route("api/[controller]")]
public class {Name}Controller : ControllerBase
{
    // private fields
    private readonly ILogger<{Name}Controller> _logger;
    private readonly ISecurityContextAccessor _securityContextAccessor;
    private readonly ICacheMemoryManager _cacheMemoryManager;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStringLocalizer _localizer;

    // constructor
    public {Name}Controller(
        ILogger<{Name}Controller> logger,
        IMapper mapper,
        IUnitOfWork unitOfWork,
        ISecurityContextAccessor securityContextAccessor,
        ICacheMemoryManager cacheMemoryManager,
        IStringLocalizerFactory localizerFactory)
    {
        _logger = logger;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
        _securityContextAccessor = securityContextAccessor;
        _cacheMemoryManager = cacheMemoryManager;
        _localizer = localizerFactory.Create("{Name}Controller", "Presentation.SystemManagement.API");
    }
}
```

## [!] Route Convention

```csharp
// [!] Prefix: api/[controller]
[Route("api/[controller]")]

// [!] GET by ID
[HttpGet("{id}")]

// [!] GET all active
[HttpGet]

// [!] POST create
[HttpPost]

// [!] PUT update
[HttpPut("{id}")]

// [!] DELETE soft delete
[HttpDelete("{id}")]

// [!] Custom action with name
[HttpPost("[action]")]
public async Task<IActionResult> PaginationFilter([FromBody] PaginationFilter filter)
```

## [!] Action Naming Convention

| HTTP Method | Action Name | Mục đích |
|-------------|-------------|----------|
| `GET /` | `GetActive()` / `GetActives()` | Lấy danh sách active |
| `GET /{id}` | `GetById(int id)` | Lấy theo ID |
| `GET /{id}` | `GetViewFrameworkById(int id)` | Lấy view chi tiết |
| `POST /` | `Create([FromBody] T createVM)` | Tạo mới |
| `PUT /{id}` | `Update(int id, [FromBody] T updateVM)` | Cập nhật |
| `DELETE /{id}` | `Delete(int id)` | Xóa (soft delete) |
| `POST /[action]` | `PaginationFilter([FromBody] PaginationFilter filter)` | Phân trang + lọc |
| `POST /[action]` | `FilterNoPaging([FromBody] RequestFilterNotPagination filter)` | Lọc không phân trang |
| `GET /[action]/{param}` | `CheckExistCode(int branchId, string code, int? id)` | Kiểm tra tồn tại |

## [!] HTTP Verb Convention

| Action | Verb | Request Body | Response |
|--------|------|-------------|----------|
| GetActives | GET | None | `Ok(list)` |
| GetById | GET | None | `Ok(entity)` hoặc `NotFound()` |
| Create | POST | `[FromBody] T` | `CreatedAtAction()` hoặc `Ok(true)` |
| Update | PUT | `[FromBody] T` | `Ok(true)` hoặc `NoContent()` |
| Delete | DELETE | None (id in URL) | `NoContent()` |
| PaginationFilter | POST | `[FromBody] PaginationFilter` | `Ok(Pagination<T>)` |
| FilterNoPaging | POST | `[FromBody] RequestFilterNotPagination` | `Ok(ResponseFilter<T>)` |

## [!] Action Body Pattern

```csharp
[HttpGet("{id}")]
public IActionResult GetById(int id)
{
    try
    {
        // 1. Query data
        var entity = _service.GetMany(tp => tp.Id == id /* && status condition */)
            .AsQueryable()
            .AsSplitQuery()
            .Include(tp => tp.AcademicCohort)
            // ... includes ...
            .ToList();

        if (!entity.Any())
            return NotFound(_localizer["..._NotFound"].Value);

        // 2. Map to VM
        var mapping = _mapper.Map<List<...VM>>(entity);

        // 3. Translate (if multi-language)
        foreach (var item in mapping)
        {
            CommonConstant.RenderTranslateFields(item, _securityContextAccessor.Language);
        }

        // 4. Return
        return Ok(mapping);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error message.");
        return StatusCode(StatusCodes.Status500InternalServerError,
            _localizer["..._Error"].Value);
    }
}
```

## [!] Create Action Pattern

```csharp
[HttpPost]
public async Task<IActionResult> Create([FromBody] AccTrainingPlanCreate createVM)
{
    if (!ModelState.IsValid) return BadRequest(ModelState);

    // 1. Validate business rules
    var academicCorhot = _service.Get(c => c.Id == createVM.Id && c.Status == GeneralEnum.Active);
    if (academicCorhot == null)
        return BadRequest(_localizer["..._InvalidData"].Value);

    // 2. Check duplicate
    var isDuplicate = ...
    if (isDuplicate)
        return BadRequest(_localizer["..._Duplicate"].Value);

    try
    {
        // 3. Map and persist
        var entity = _mapper.Map<ACC_TrainingPlan>(createVM);
        _service.Add(entity);
        _unitOfWork.Commit();

        return Ok(true); // hoặc CreatedAtAction
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error creating ...");
        return StatusCode(500, _localizer["..._Error"].Value);
    }
}
```

## [!] Update Action Pattern

```csharp
[HttpPut("{id}")]
public async Task<IActionResult> Update(int id, [FromBody] AccTrainingPlanCreate updateVM)
{
    if (!ModelState.IsValid) return BadRequest(ModelState);

    var entity = _service.GetById(id);
    if (entity == null) return NotFound();

    try
    {
        var isChanges = GeneralCommon.CommonFuntion.ApplyChanges(entity, updateVM);
        if (isChanges)
        {
            _service.Update(entity);
            _unitOfWork.Commit();
            return Ok(true);
        }
        return NoContent();
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error updating ...");
        return StatusCode(500, _localizer["..._Error"].Value);
    }
}
```

## [!] Delete Action Pattern (Soft Delete)

```csharp
[HttpDelete("{id}")]
public async Task<IActionResult> Delete(int id)
{
    var entity = _service.GetById(id);
    if (entity == null) return NotFound();

    // Soft delete: set Status = Deleted
    entity.Status = GeneralEnum.Deleted;
    _service.Update(entity);
    _unitOfWork.Commit();

    return NoContent();
}
```

## [!] Pagination Action Pattern

```csharp
[HttpPost("[action]")]
public async Task<IActionResult> PaginationFilter([FromBody] PaginationFilter paginationFilter)
{
    if (paginationFilter == null)
        return BadRequest(_localizer["..._InvalidPagination"].Value);

    Presentation.SystemManagement.API.Helpers.PaginationFilterHelper.EnsureDefaultStatus(paginationFilter);

    var res = await _service.GetPagingFilter(paginationFilter);
    var resIncludes = res.Records.AsQueryable()
        .Include(x => x.EducationSystem)
        .AsNoTracking()
        .ToList();

    var resMap = new Pagination<...VM>(
        res.PageIndex, res.PageSize, res.TotalRecords,
        _mapper.Map<List<...VM>>(resIncludes));

    return Ok(resMap);
}
```

## [!] Authorization Convention

```csharp
// [*] Dùng attribute [EdotAuth] cho các endpoint yêu cầu JWT
[Route("api/[controller]")]
[ApiController, EdotAuth]
public class EduClassScheduleController : ControllerBase

// [*] Một số controller không cần auth (như WeatherForecast mẫu)
```

## [!] NonAction Convention

```csharp
// [!] Action không phải public endpoint đánh dấu [NonAction]
[HttpGet, NonAction]
public IActionResult GetActives()

[HttpPost, NonAction]
public IActionResult Create([FromBody] CurriculumFrameworkVM vm)
```
