using System.Text.Json.Serialization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Presentation.Context.CoreDBModelContext;
using AutoMapper;
using CommonLibrary.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Presentation.Common.Constants;
using Presentation.Common.Helpers;
using Presentation.Context.DTOs.Level;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Services.Interfaces;

namespace Presentation.SystemManagement.API.Controllers
{
    /// <summary>
    /// Quản lý danh mục trình độ học vấn
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
    public class CatLevelController : ControllerBase
    {
        private readonly ILogger<CatLevelController> _logger;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer _localizer;
        private readonly ICatLevelService _service;
        private readonly ApplicationDbContext _dbContext;
        private readonly IWebHostEnvironment _environment;
        private readonly IReferenceChecker _referenceChecker;

        public CatLevelController(
            ILogger<CatLevelController> logger,
            IMapper mapper,
            ICatLevelService service,
            IReferenceChecker referenceChecker,
            IStringLocalizerFactory stringLocalizerFactory,
            ApplicationDbContext dbContext,
            IWebHostEnvironment environment)
        {
            _logger = logger;
            _mapper = mapper;
            _dbContext = dbContext;
            _environment = environment;
            _service = service;
            _referenceChecker = referenceChecker;
            _localizer = stringLocalizerFactory.Create("CatLevelController", "Presentation.SystemManagement.API");
        }

        /// <summary>
        /// Lấy tất cả trình độ chưa bị xóa
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetActive()
        {
            try
            {
                var items = _service.GetMany(x => x.Status != GeneralStatus.Deleted)
                    .OrderBy(x => x.SortOrder)
                    .ThenBy(x => x.Name)
                    .ToList();
                return Ok(_mapper.Map<List<CatLevelVM>>(items));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi lấy danh sách trình độ học vấn");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Lấy danh sách trình độ phân trang, hỗ trợ tìm kiếm và sắp xếp
        /// </summary>
        [HttpPost("[action]")]
        public IActionResult Pagination([FromBody] PagingRequest request)
        {
            try
            {
                if (request == null) return BadRequest(_localizer["invalid_request"].Value);

                var pageNumber = Math.Max(request.PageNumber, 1);
                var records = _service.GetMany(x => x.Status != GeneralStatus.Deleted).AsNoTracking();
                if (!string.IsNullOrWhiteSpace(request.Keyword))
                {
                    // Materialize once because normalized matching cannot be translated to SQL.
                    records = records.AsEnumerable().Where(x =>
                        VietnameseStringHelper.ContainsNormalized(x.Name, request.Keyword) ||
                        VietnameseStringHelper.ContainsNormalized(x.Code, request.Keyword)).ToList().AsQueryable();
                }

                var totalRecords = records.Count();
                var sorted = records
                    .OrderByDescending(x => x.CreatedAt)
                    .ThenByDescending(x => x.Id);

                var items = sorted.Skip((pageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToList();

                return Ok(new PagingResponse<CatLevelVM>
                {
                    Records = _mapper.Map<List<CatLevelVM>>(items),
                    TotalRecords = totalRecords,
                    PageNumber = pageNumber
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi phân trang trình độ học vấn");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Lấy thông tin một trình độ theo mã định danh
        /// </summary>
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var entity = _service.GetById(id);
                if (entity == null || entity.Status == GeneralStatus.Deleted)
                    return NotFound(_localizer["level_not_found"].Value);

                return Ok(_mapper.Map<CatLevelVM>(entity));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi lấy trình độ học vấn {LevelId}", id);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Tạo mới một trình độ học vấn
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CatLevelVM request)
        {
            try
            {
                if (request == null) return BadRequest(_localizer["invalid_request"].Value);
                if (string.IsNullOrWhiteSpace(request.Code))
                    return BadRequest(_localizer["level_code_required"].Value);
                if (await _service.IsDuplicateCode(request.Code))
                    return BadRequest(_localizer["level_code_duplicate"].Value);

                var entity = _mapper.Map<CAT_Level>(request);
                _service.Add(entity);
                _service.SaveChanges();
                return Ok(_mapper.Map<CatLevelVM>(entity));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi tạo trình độ học vấn");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Cập nhật thông tin một trình độ học vấn
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] LevelCreate request)
        {
            try
            {
                if (request == null) return BadRequest(_localizer["invalid_request"].Value);

                var entity = _service.GetById(id);
                if (entity == null || entity.Status == GeneralStatus.Deleted)
                    return NotFound(_localizer["level_not_found"].Value);
                if (string.IsNullOrWhiteSpace(request.Code))
                    return BadRequest(_localizer["level_code_required"].Value);
                if (await _service.IsDuplicateCode(request.Code, id))
                    return BadRequest(_localizer["level_code_duplicate"].Value);

                _mapper.Map(request, entity);
                _service.Update(entity);
                _service.SaveChanges();
                return Ok(_mapper.Map<CatLevelVM>(entity));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi cập nhật trình độ học vấn {LevelId}", id);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Xóa mềm một trình độ học vấn nếu chưa được tham chiếu
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var entity = _service.GetById(id);
                if (entity == null || entity.Status == GeneralStatus.Deleted)
                    return NotFound(_localizer["level_not_found"].Value);

                if (await _referenceChecker.IsReferencedAsync<CAT_Level>(id))
                    return BadRequest(_localizer["level_is_inuse"].Value);

                entity.Status = GeneralStatus.Deleted;
                _service.Update(entity);
                _service.SaveChanges();
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi xóa trình độ học vấn {LevelId}", id);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Seed trình độ từ dữ liệu đóng gói cùng ứng dụng.
        /// Endpoint hỗ trợ chạy lại an toàn bằng cách upsert theo mã chính xác.
        /// </summary>
        /// <param name="cancellationToken">Token huỷ request.</param>
        /// <returns>Số lượng bản ghi đã thêm, cập nhật hoặc giữ nguyên.</returns>
        [HttpPost("[action]")]
        [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
        public async Task<IActionResult> Seed(CancellationToken cancellationToken)
        {
            try
            {
                var seedDirectory = Path.Combine(_environment.ContentRootPath, "Data", "Seeds");
                var seedPath = Path.Combine(seedDirectory, "cat_level.json");
                if (!System.IO.File.Exists(seedPath))
                {
                    _logger.LogError("Không tìm thấy dữ liệu seed trình độ tại {SeedPath}", seedPath);
                    return StatusCode(500, _localizer["interal_server_error"].Value);
                }

                List<LevelSeedItem> items;
                try
                {
                    items = await DeserializeSeedFileAsync(seedPath, cancellationToken);
                }
                catch (JsonException e)
                {
                    _logger.LogWarning(e, "Không thể đọc dữ liệu seed trình độ");
                    return BadRequest(new
                    {
                        Message = "Dữ liệu seed trình độ không hợp lệ.",
                        Errors = new[] { e.Message }
                    });
                }

                var validationErrors = ValidateSeedData(items);
                if (validationErrors.Count > 0)
                {
                    _logger.LogWarning("Dữ liệu seed trình độ không hợp lệ: {ValidationErrors}",
                        string.Join("; ", validationErrors));
                    return BadRequest(new
                    {
                        Message = "Dữ liệu seed trình độ không hợp lệ.",
                        Errors = validationErrors
                    });
                }

                await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    var existingEntities = await _dbContext.CAT_Levels
                        .Where(x => x.Code != null && x.Code != string.Empty)
                        .ToListAsync(cancellationToken);
                    var entitiesByCode = existingEntities.ToDictionary(x => x.Code!, StringComparer.Ordinal);
                    var itemInserted = 0;
                    var itemUpdated = 0;
                    var itemUnchanged = 0;
                    foreach (var item in items.OrderBy(x => x.Code, StringComparer.Ordinal))
                    {
                        if (!entitiesByCode.TryGetValue(item.Code, out var entity))
                        {
                            entity = CreateSeedEntity(item);
                            _dbContext.CAT_Levels.Add(entity);
                            entitiesByCode.Add(item.Code, entity);
                            itemInserted++;
                            continue;
                        }
                        if (ApplySeedValues(entity, item))
                            itemUpdated++;
                        else
                            itemUnchanged++;
                    }
                    await _dbContext.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);
                    return Ok(new { Inserted = itemInserted, Updated = itemUpdated, Unchanged = itemUnchanged, Total = items.Count });
                }
                catch
                {
                    try
                    {
                        await transaction.RollbackAsync(CancellationToken.None);
                    }
                    catch (Exception rollbackException)
                    {
                        _logger.LogError(rollbackException, "Lỗi khi rollback transaction seed trình độ");
                    }
                    throw;
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Lỗi khi seed dữ liệu trình độ");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        private static async Task<List<LevelSeedItem>> DeserializeSeedFileAsync(
            string path, CancellationToken cancellationToken)
        {
            await using var stream = System.IO.File.OpenRead(path);
            return await JsonSerializer.DeserializeAsync<List<LevelSeedItem>>(stream, cancellationToken: cancellationToken)
                ?? throw new JsonException($"Không thể đọc dữ liệu seed từ {path}.");
        }

        private static List<string> ValidateSeedData(IReadOnlyList<LevelSeedItem> items)
        {
            var errors = new List<string>();
            var codes = new HashSet<string>(StringComparer.Ordinal);
            if (items.Count == 0) errors.Add("Danh sách trình độ không được rỗng.");
            foreach (var item in items)
            {
                ValidateCommonSeedItem(item, codes, errors);
            }
            return errors;
        }

        private static void ValidateCommonSeedItem(LevelSeedItem? item, ISet<string> codes, ICollection<string> errors)
        {
            if (item == null) { errors.Add("Bản ghi seed không được null."); return; }
            if (string.IsNullOrWhiteSpace(item.Code)) errors.Add("Bản ghi thiếu code.");
            else
            {
                if (item.Code.Length > 50) errors.Add($"Code {item.Code} vượt quá 50 ký tự.");
                if (!codes.Add(item.Code)) errors.Add($"Mã bị trùng: {item.Code}.");
            }
            if (string.IsNullOrWhiteSpace(item.Name)) errors.Add($"Bản ghi {item.Code} thiếu name.");
            else if (item.Name.Length > 255) errors.Add($"Tên của bản ghi {item.Code} vượt quá 255 ký tự.");
            if (item.Status != GeneralStatus.Active && item.Status != GeneralStatus.InActive)
                errors.Add($"Trạng thái của {item.Code} thiếu hoặc không hợp lệ.");
            if (!item.IsDefault.HasValue || !item.SortOrder.HasValue)
                errors.Add($"Bản ghi {item.Code} thiếu isDefault hoặc sortOrder.");
        }

        private static CAT_Level CreateSeedEntity(LevelSeedItem item)
            => new()
            {
                Code = item.Code,
                Name = item.Name,
                CreatedBy = "system:level-seed",
                Status = item.Status!.Value,
                IsDefault = item.IsDefault!.Value,
                SortOrder = item.SortOrder!.Value
            };

        private static bool ApplySeedValues(CAT_Level entity, LevelSeedItem item)
        {
            var hasChanges = !string.Equals(entity.Name, item.Name, StringComparison.Ordinal)
                || entity.Status != item.Status!.Value
                || entity.IsDefault != item.IsDefault!.Value
                || entity.SortOrder != item.SortOrder!.Value;
            if (!hasChanges) return false;
            entity.Name = item.Name;
            entity.Status = item.Status!.Value;
            entity.IsDefault = item.IsDefault!.Value;
            entity.SortOrder = item.SortOrder!.Value;
            return true;
        }

        private sealed class LevelSeedItem
        {
            [JsonPropertyName("code")]
            public string Code { get; init; } = string.Empty;
            [JsonPropertyName("name")]
            public string Name { get; init; } = string.Empty;
            [JsonPropertyName("status")]
            public GeneralStatus? Status { get; init; }
            [JsonPropertyName("isDefault")]
            public bool? IsDefault { get; init; }
            [JsonPropertyName("sortOrder")]
            public int? SortOrder { get; init; }
        }
    }
}
