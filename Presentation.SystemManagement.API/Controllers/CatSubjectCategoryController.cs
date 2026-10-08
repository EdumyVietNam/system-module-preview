using Presentation.Models;
using System.Text.Json.Serialization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Presentation.Context.CoreDBModelContext;
using Presentation.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.DTOs.SubjectCategory;
using Presentation.Context.ViewModels;
using Presentation.Services.Interfaces;

namespace Presentation.SystemManagement.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
    public class SubjectCategoryController : ControllerBase
    {
        private readonly ILogger<SubjectCategoryController> _logger;
        private readonly IStringLocalizer _localizer;
        private readonly ICatSubjectCategoryService _catSubjectCategoryService;
        private readonly ApplicationDbContext _dbContext;
        private readonly IWebHostEnvironment _environment;

        public SubjectCategoryController(
            ILogger<SubjectCategoryController> logger,
            ICatSubjectCategoryService catSubjectCategoryService,
            IStringLocalizerFactory stringLocalizerFactory,
            ApplicationDbContext dbContext,
            IWebHostEnvironment environment
        )
        {
            _logger = logger;
            _dbContext = dbContext;
            _environment = environment;
            _catSubjectCategoryService = catSubjectCategoryService;
            // Đổi key đa ngôn ngữ phù hợp với Controller này
            _localizer = stringLocalizerFactory.Create("SubjectCategoryController", "Presentation.SystemManagement.API");
        }

        /// <summary>
        /// Lấy cây 2 cấp chỉ gồm cha và con Active; mảng ngoài chỉ chứa mục cha
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetActive()
        {
            try
            {
                return Ok(_catSubjectCategoryService.GetTree(activeOnly: true));
            }
            catch (KeyNotFoundException e)
            {
                return NotFound(_localizer[e.Message].Value);
            }
            catch (ArgumentException e)
            {
                return BadRequest(_localizer[e is ArgumentNullException ? "invalid_request" : e.Message].Value);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error processing subject category request");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Lấy danh sách các danh mục môn học trong một trang
        /// Phân trang theo cha chưa Deleted; tìm theo tên cha hoặc con, giữ đầy đủ con.
        /// TotalRecords đếm số cha sau tìm kiếm; PageNumber tối thiểu là 1.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public IActionResult Pagination([FromBody] PagingRequest request)
        {
            try
            {
                return Ok(_catSubjectCategoryService.GetPage(request));
            }
            catch (KeyNotFoundException e)
            {
                return NotFound(_localizer[e.Message].Value);
            }
            catch (ArgumentException e)
            {
                return BadRequest(_localizer[e is ArgumentNullException ? "invalid_request" : e.Message].Value);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error processing subject category request");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Lấy một danh mục chưa Deleted theo id; mục cha kèm con trực tiếp
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                return Ok(_catSubjectCategoryService.GetDetail(id));
            }
            catch (KeyNotFoundException e)
            {
                return NotFound(_localizer[e.Message].Value);
            }
            catch (ArgumentException e)
            {
                return BadRequest(_localizer[e is ArgumentNullException ? "invalid_request" : e.Message].Value);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error processing subject category request");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Tạo một danh mục môn học
        /// mặc định chỉ hỗ trợ theo cây 2 cấp (cha → con), không hỗ trợ nhiều cấp
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CatSubjectCategoryVM request)
        {
            try
            {
                return Ok(await _catSubjectCategoryService.CreateCategoryAsync(request));
            }
            catch (KeyNotFoundException e)
            {
                return NotFound(_localizer[e.Message].Value);
            }
            catch (ArgumentException e)
            {
                return BadRequest(_localizer[e is ArgumentNullException ? "invalid_request" : e.Message].Value);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error processing subject category request");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Cập nhật một danh mục môn học
        /// mặc định chỉ hỗ trợ theo cây 2 cấp (cha → con), không hỗ trợ nhiều cấp
        /// </summary>
        /// <param name="request"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SubjectCategoryCreate request)
        {
            try
            {
                return Ok(await _catSubjectCategoryService.UpdateCategoryAsync(id, request));
            }
            catch (KeyNotFoundException e)
            {
                return NotFound(_localizer[e.Message].Value);
            }
            catch (ArgumentException e)
            {
                return BadRequest(_localizer[e is ArgumentNullException ? "invalid_request" : e.Message].Value);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error processing subject category request");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Xoá một danh mục môn học
        /// chỉ được xoá khi không được sử dụng
        /// chỉ đổi status, không xóa cứng, chỉ xóa mềm
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _catSubjectCategoryService.DeleteCategoryAsync(id);
                return Ok();
            }
            catch (KeyNotFoundException e)
            {
                return NotFound(_localizer[e.Message].Value);
            }
            catch (ArgumentException e)
            {
                return BadRequest(_localizer[e is ArgumentNullException ? "invalid_request" : e.Message].Value);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error processing subject category request");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Lấy danh sách các danh mục môn học theo cấu trúc cây (cha → con)
        /// </summary>
        /// <returns></returns>
        [HttpGet("[action]")]
        public IActionResult GetTree()
        {
            try
            {
                return Ok(_catSubjectCategoryService.GetTree());
            }
            catch (KeyNotFoundException e)
            {
                return NotFound(_localizer[e.Message].Value);
            }
            catch (ArgumentException e)
            {
                return BadRequest(_localizer[e is ArgumentNullException ? "invalid_request" : e.Message].Value);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error processing subject category request");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Lấy danh sách các mục cha.
        /// </summary>
        /// <returns></returns>
        [HttpGet("[action]")]
        public IActionResult GetParents()
        {
            try
            {
                return Ok(_catSubjectCategoryService.GetParents());
            }
            catch (KeyNotFoundException e)
            {
                return NotFound(_localizer[e.Message].Value);
            }
            catch (ArgumentException e)
            {
                return BadRequest(_localizer[e is ArgumentNullException ? "invalid_request" : e.Message].Value);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error processing subject category request");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Lấy danh sách các mục con theo id của mục cha.
        /// </summary>
        /// <param name="parentId"></param>
        /// <returns></returns>
        [HttpGet("[action]/{parentId}")]
        public IActionResult GetChildren(int parentId)
        {
            try
            {
                return Ok(_catSubjectCategoryService.GetChildren(parentId));
            }
            catch (KeyNotFoundException e)
            {
                return NotFound(_localizer[e.Message].Value);
            }
            catch (ArgumentException e)
            {
                return BadRequest(_localizer[e is ArgumentNullException ? "invalid_request" : e.Message].Value);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error processing subject category request");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Seed danh mục môn học từ dữ liệu đóng gói cùng ứng dụng.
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
                var seedPath = Path.Combine(seedDirectory, "subjectCategory.json");
                if (!System.IO.File.Exists(seedPath))
                {
                    _logger.LogError("Không tìm thấy dữ liệu seed danh mục môn học tại {SeedPath}", seedPath);
                    return StatusCode(500, _localizer["interal_server_error"].Value);
                }

                List<SubjectCategorySeedItem> items;
                try
                {
                    items = await DeserializeSeedFileAsync(seedPath, cancellationToken);
                }
                catch (JsonException e)
                {
                    _logger.LogWarning(e, "Không thể đọc dữ liệu seed danh mục môn học");
                    return BadRequest(new
                    {
                        Message = "Dữ liệu seed danh mục môn học không hợp lệ.",
                        Errors = new[] { e.Message }
                    });
                }

                var validationErrors = ValidateSeedData(items);
                if (validationErrors.Count > 0)
                {
                    _logger.LogWarning("Dữ liệu seed danh mục môn học không hợp lệ: {ValidationErrors}",
                        string.Join("; ", validationErrors));
                    return BadRequest(new
                    {
                        Message = "Dữ liệu seed danh mục môn học không hợp lệ.",
                        Errors = validationErrors
                    });
                }

                await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    var existingEntities = await _dbContext.CAT_SubjectCategories
                        .Where(x => x.Code != null && x.Code != string.Empty)
                        .ToListAsync(cancellationToken);
                    var entitiesByCode = existingEntities.ToDictionary(x => x.Code!, StringComparer.Ordinal);

                    var seededCodes = items.Select(x => x.Code)
                        .Concat(items.SelectMany(x => x.Children ?? new()).Select(x => x.Code))
                        .ToHashSet(StringComparer.Ordinal);
                    var childIds = items.SelectMany(x => x.Children ?? new())
                        .Where(x => entitiesByCode.ContainsKey(x.Code))
                        .Select(x => entitiesByCode[x.Code].Id).ToHashSet();
                    // Con ngoài file phải được giữ nguyên, không được tạo ra cấp thứ ba.
                    var treeErrors = existingEntities.Where(x => x.Status != GeneralStatus.Deleted
                        && x.ParentId.HasValue && childIds.Contains(x.ParentId.Value)
                        && !seededCodes.Contains(x.Code!))
                        .Select(x => $"Danh mục {x.Code} còn tham chiếu một mục sẽ trở thành con, tạo cấp thứ ba.")
                        .ToList();
                    if (treeErrors.Count > 0)
                    {
                        _logger.LogWarning("Cấu trúc seed môn học không hợp lệ: {ValidationErrors}", string.Join("; ", treeErrors));
                        await transaction.RollbackAsync(CancellationToken.None);
                        return BadRequest(new { Message = "Dữ liệu seed danh mục môn học không hợp lệ.", Errors = treeErrors });
                    }
                    var parentInserted = 0;
                    var parentUpdated = 0;
                    var parentUnchanged = 0;
                    foreach (var item in items.OrderBy(x => x.Code, StringComparer.Ordinal))
                    {
                        if (!entitiesByCode.TryGetValue(item.Code, out var entity))
                        {
                            entity = CreateSeedEntity(item);
                            _dbContext.CAT_SubjectCategories.Add(entity);
                            entitiesByCode.Add(item.Code, entity);
                            parentInserted++;
                            continue;
                        }
                        if (ApplySeedValues(entity, item, null))
                            parentUpdated++;
                        else
                            parentUnchanged++;
                    }
                    // Lưu cha trước để EF sinh Id dùng làm ParentId cho con.
                    await _dbContext.SaveChangesAsync(cancellationToken);
                    var children = items.SelectMany(parent => (parent.Children ?? new()).Select(child =>
                        new SubjectCategorySeedItem
                        {
                            Code = child.Code, Name = child.Name, Status = child.Status,
                            IsDefault = child.IsDefault, SortOrder = child.SortOrder, ParentCode = parent.Code
                        })).ToList();
                    var childInserted = 0;
                    var childUpdated = 0;
                    var childUnchanged = 0;
                    foreach (var item in children.OrderBy(x => x.Code, StringComparer.Ordinal))
                    {
                        var parentId = entitiesByCode[item.ParentCode!].Id;
                        if (!entitiesByCode.TryGetValue(item.Code, out var entity))
                        {
                            entity = CreateSeedEntity(item, parentId);
                            _dbContext.CAT_SubjectCategories.Add(entity);
                            entitiesByCode.Add(item.Code, entity);
                            childInserted++;
                            continue;
                        }
                        if (ApplySeedValues(entity, item, parentId))
                            childUpdated++;
                        else
                            childUnchanged++;
                    }
                    await _dbContext.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);
                    return Ok(new
                    {
                        Parents = new { Inserted = parentInserted, Updated = parentUpdated, Unchanged = parentUnchanged, Total = items.Count },
                        Children = new { Inserted = childInserted, Updated = childUpdated, Unchanged = childUnchanged, Total = children.Count }
                    });
                }
                catch
                {
                    try
                    {
                        await transaction.RollbackAsync(CancellationToken.None);
                    }
                    catch (Exception rollbackException)
                    {
                        _logger.LogError(rollbackException, "Lỗi khi rollback transaction seed danh mục môn học");
                    }
                    throw;
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Lỗi khi seed dữ liệu danh mục môn học");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        private static async Task<List<SubjectCategorySeedItem>> DeserializeSeedFileAsync(
            string path, CancellationToken cancellationToken)
        {
            await using var stream = System.IO.File.OpenRead(path);
            return await JsonSerializer.DeserializeAsync<List<SubjectCategorySeedItem>>(stream, cancellationToken: cancellationToken)
                ?? throw new JsonException($"Không thể đọc dữ liệu seed từ {path}.");
        }

        private static List<string> ValidateSeedData(IReadOnlyList<SubjectCategorySeedItem> items)
        {
            var errors = new List<string>();
            var codes = new HashSet<string>(StringComparer.Ordinal);
            if (items.Count == 0) errors.Add("Danh sách danh mục môn học không được rỗng.");
            foreach (var item in items)
            {
                ValidateCommonSeedItem(item, codes, errors);
                if (item?.Children == null) continue;
                foreach (var child in item.Children)
                {
                    ValidateCommonSeedItem(child, codes, errors);
                    if (child?.Children != null) errors.Add($"Danh mục {child.Code} vượt quá cây 2 cấp.");
                }
            }
            return errors;
        }

        private static void ValidateCommonSeedItem(SubjectCategorySeedItem? item, ISet<string> codes, ICollection<string> errors)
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

        private static CAT_SubjectCategory CreateSeedEntity(SubjectCategorySeedItem item, int? parentId = null)
            => new()
            {
                Code = item.Code,
                Name = item.Name,
                CreatedBy = "system:subject-category-seed",
                Status = item.Status!.Value,
                IsDefault = item.IsDefault!.Value,
                SortOrder = item.SortOrder!.Value,
                ParentId = parentId
            };

        private static bool ApplySeedValues(CAT_SubjectCategory entity, SubjectCategorySeedItem item, int? parentId)
        {
            var hasChanges = !string.Equals(entity.Name, item.Name, StringComparison.Ordinal)
                || entity.Status != item.Status!.Value
                || entity.IsDefault != item.IsDefault!.Value
                || entity.SortOrder != item.SortOrder!.Value
                || entity.ParentId != parentId;
            if (!hasChanges) return false;
            entity.Name = item.Name;
            entity.Status = item.Status!.Value;
            entity.IsDefault = item.IsDefault!.Value;
            entity.SortOrder = item.SortOrder!.Value;
            entity.ParentId = parentId;
            return true;
        }

        private sealed class SubjectCategorySeedItem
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
            [JsonPropertyName("children")]
            public List<SubjectCategorySeedItem>? Children { get; init; }
            [JsonIgnore]
            public string? ParentCode { get; init; }
        }
    }
}
