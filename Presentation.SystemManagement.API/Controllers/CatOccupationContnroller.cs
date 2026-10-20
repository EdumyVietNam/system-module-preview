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
using Presentation.Context.DTOs;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.ViewModels;
using Presentation.SystemManagement.API.Helpers;
using Presentation.Models;
using Presentation.Services.interfaces;

namespace Presentation.SystemManagement.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
    public class OccupationController : ControllerBase
    {
        private readonly ILogger<OccupationController> _logger;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer _localizer;
        private readonly ICatOccupationService _catOccupationService;
        private readonly ApplicationDbContext _dbContext;
        private readonly IWebHostEnvironment _environment;
        private readonly IReferenceChecker _referenceChecker;

        public OccupationController(
            ILogger<OccupationController> logger,
            IMapper mapper,
            ICatOccupationService catOccupationService,
            IReferenceChecker referenceChecker,
            IStringLocalizerFactory stringLocalizerFactory,
            ApplicationDbContext dbContext,
            IWebHostEnvironment environment
        )
        {
            _logger = logger;
            _mapper = mapper;
            _referenceChecker = referenceChecker;
            _dbContext = dbContext;
            _environment = environment;
            _catOccupationService = catOccupationService;
            _localizer = stringLocalizerFactory.Create("OccupationController", "Presentation.SystemManagement.API");
        }

        /// <summary>
        /// Lấy tất cả ngành nghề đang hoạt động, trả về cấu trúc cây (cha → con)
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetActive()
        {
            try
            {
                var items = _catOccupationService
                    .GetMany(x => x.Status != GeneralStatus.Deleted)
                    .ToList();

                var nodes = items.Select(x => _mapper.Map<CatOccupationVM>(x)).ToList();
                var vmMap = CategoryTreeBuilder.Build(
                    nodes, x => x.Id, x => x.ParentId,
                    x => new CatOccupationVM
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Description = x.Description,
                        Code = x.Code,
                        CreatedAt = x.CreatedAt,
                        CreatedBy = x.CreatedBy,
                        Status = x.Status,
                        ParentId = x.ParentId,
                        Parent = null,
                        Children = null
                    },
                    (node, parent) => node.Parent = parent,
                    (node, children) => node.Children = children,
                    (childId, parentId) => _logger.LogWarning(
                        "Occupation cycle: omitted Children edge from parent {ParentId} to child {ChildId}; source ParentId is unchanged",
                        parentId, childId));

                var result = vmMap.Values
                    .OrderBy(x => x.ParentId == null ? 0 : 1)
                    .ThenBy(x => x.CreatedAt)
                    .ToList();

                return Ok(result);
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Lấy danh sách ngành nghề phân trang dạng cây 2 cấp (cha → con), hỗ trợ tìm kiếm và sắp xếp
        /// </summary>
        /// <param name="request">Thông tin phân trang, tìm kiếm, sắp xếp</param>
        /// <returns>Danh sách ngành nghề dạng lồng (cha chứa danh sách con bên trong)</returns>
        [HttpPost("[action]")]
        public IActionResult Pagination([FromBody] PagingRequest request)
        {
            try
            {
                var allItems = _catOccupationService
                    .GetMany(x => x.Status != GeneralStatus.Deleted)
                    .ToList();

                if (!string.IsNullOrWhiteSpace(request.Keyword))
                {
                    allItems = allItems.Where(x =>
                        VietnameseStringHelper.ContainsNormalized(x.Name, request.Keyword)
                    ).ToList();
                }

                var parents = allItems.Where(x => x.ParentId == null).ToList();
                var childrenByParent = allItems.Where(x => x.ParentId != null).ToLookup(x => x.ParentId!.Value);

                var totalRecords = parents.Count;

                var sortedParents = parents
                    .OrderByDescending(x => x.CreatedAt)
                    .ThenByDescending(x => x.Id);

                var pagedParents = sortedParents
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToList();

                var vmItems = pagedParents.Select(parent =>
                {
                    var vm = _mapper.Map<CatOccupationVM>(parent);
                    vm.Children = childrenByParent[parent.Id]
                        .Select(c => _mapper.Map<CatOccupationVM>(c))
                        .ToList();
                    return vm;
                }).ToList();

                var res = new PagingResponse<CatOccupationVM>
                {
                    Records = vmItems,
                    PageNumber = request.PageNumber,
                    TotalRecords = totalRecords
                };

                return Ok(res);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Pagination error");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Lấy thông tin một ngành nghề theo mã định danh
        /// </summary>
        /// <param name="id">Mã định danh ngành nghề</param>
        /// <returns>Thông tin chi tiết ngành nghề</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var occupation = _catOccupationService.GetById(id);
                if (occupation == null)
                {
                    return NotFound(_localizer["occupation_not_found"].Value);
                }
                return Ok(_mapper.Map<CatOccupationVM>(occupation));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Tạo mới một ngành nghề
        /// </summary>
        /// <param name="request">Thông tin ngành nghề cần tạo</param>
        /// <returns>Ngành nghề vừa được tạo</returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CatOccupationVM request)
        {
            try
            {
                var isDuplicate = await _catOccupationService.IsDuplicateCode(request.Code);
                if (isDuplicate)
                {
                    return BadRequest(_localizer["occupation_code_duplicate"].Value);
                }
                var entity = _mapper.Map<CAT_Occupation>(request);

                _catOccupationService.Add(entity);
                _catOccupationService.SaveChanges();
                return Ok(_mapper.Map<CatOccupationVM>(entity));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Cập nhật thông tin một ngành nghề
        /// </summary>
        /// <param name="id">Mã định danh ngành nghề cần cập nhật</param>
        /// <param name="request">Thông tin cập nhật</param>
        /// <returns>Ngành nghề sau khi cập nhật</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] OccupationCreate request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(_localizer["invalid_request"].Value);
                }

                var occupation = _catOccupationService.GetById(id);
                if (occupation == null)
                {
                    return NotFound(_localizer["occupation_not_found"].Value);
                }

                _mapper.Map(request, occupation);
                _catOccupationService.Update(occupation);
                _catOccupationService.SaveChanges();
                return Ok(_mapper.Map<CatOccupationVM>(occupation));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Xoá mềm một ngành nghề (chuyển trạng thái Deleted), chỉ xoá khi không còn được tham chiếu
        /// </summary>
        /// <param name="id">Mã định danh ngành nghề cần xoá</param>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var occupation = _catOccupationService.GetById(id);
                if (occupation == null)
                {
                    return NotFound(_localizer["occupation_not_found"].Value);
                }

                var isUsed = await _referenceChecker.IsReferencedAsync<CAT_Occupation>(id);
                if (isUsed)
                {
                    return BadRequest(_localizer["occupation_is_inuse"].Value);
                }

                occupation.Status = GeneralStatus.Deleted;
                _catOccupationService.Update(occupation);
                _catOccupationService.SaveChanges();
                return Ok();
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Seed nghề nghiệp từ dữ liệu đóng gói cùng ứng dụng.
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
                var seedPath = Path.Combine(seedDirectory, "occupation.json");
                if (!System.IO.File.Exists(seedPath))
                {
                    _logger.LogError("Không tìm thấy dữ liệu seed nghề nghiệp tại {SeedPath}", seedPath);
                    return StatusCode(500, _localizer["interal_server_error"].Value);
                }

                List<OccupationSeedItem> items;
                try
                {
                    items = await DeserializeSeedFileAsync(seedPath, cancellationToken);
                }
                catch (JsonException e)
                {
                    _logger.LogWarning(e, "Không thể đọc dữ liệu seed nghề nghiệp");
                    return BadRequest(new
                    {
                        Message = "Dữ liệu seed nghề nghiệp không hợp lệ.",
                        Errors = new[] { e.Message }
                    });
                }

                var validationErrors = ValidateSeedData(items);
                if (validationErrors.Count > 0)
                {
                    _logger.LogWarning("Dữ liệu seed nghề nghiệp không hợp lệ: {ValidationErrors}",
                        string.Join("; ", validationErrors));
                    return BadRequest(new
                    {
                        Message = "Dữ liệu seed nghề nghiệp không hợp lệ.",
                        Errors = validationErrors
                    });
                }

                await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    var existingEntities = await _dbContext.CAT_Occupations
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
                            _dbContext.CAT_Occupations.Add(entity);
                            entitiesByCode.Add(item.Code, entity);
                            itemInserted++;
                            continue;
                        }
                        if (ApplySeedValues(entity, item, null))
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
                        _logger.LogError(rollbackException, "Lỗi khi rollback transaction seed nghề nghiệp");
                    }
                    throw;
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Lỗi khi seed dữ liệu nghề nghiệp");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        private static async Task<List<OccupationSeedItem>> DeserializeSeedFileAsync(
            string path, CancellationToken cancellationToken)
        {
            await using var stream = System.IO.File.OpenRead(path);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            if (document.RootElement.ValueKind != JsonValueKind.Object)
                throw new JsonException("Dữ liệu nghề nghiệp phải là object chứa mã và tên nghề.");
            var codes = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in document.RootElement.EnumerateObject())
                if (!codes.Add(property.Name)) throw new JsonException($"Mã nghề nghiệp bị trùng: {property.Name}.");
            var names = document.RootElement.Deserialize<Dictionary<string, string>>()
                ?? throw new JsonException($"Không thể đọc dữ liệu seed từ {path}.");
            return names.OrderBy(x => x.Key, StringComparer.Ordinal).Select((x, index) => new OccupationSeedItem
            {
                Code = x.Key, Name = x.Value, SortOrder = (index + 1) * 10
            }).ToList();
        }

        private static List<string> ValidateSeedData(IReadOnlyList<OccupationSeedItem> items)
        {
            var errors = new List<string>();
            var codes = new HashSet<string>(StringComparer.Ordinal);
            if (items.Count == 0) errors.Add("Danh sách nghề nghiệp không được rỗng.");
            foreach (var item in items)
            {
                ValidateCommonSeedItem(item, codes, errors);
            }
            return errors;
        }

        private static void ValidateCommonSeedItem(OccupationSeedItem? item, ISet<string> codes, ICollection<string> errors)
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
        }

        private static CAT_Occupation CreateSeedEntity(OccupationSeedItem item, int? parentId = null)
            => new()
            {
                Code = item.Code,
                Name = item.Name,
                CreatedBy = "system:occupation-seed",
                Status = GeneralStatus.Active,
                IsDefault = false,
                SortOrder = item.SortOrder,
                ParentId = parentId
            };

        private static bool ApplySeedValues(CAT_Occupation entity, OccupationSeedItem item, int? parentId)
        {
            var hasChanges = !string.Equals(entity.Name, item.Name, StringComparison.Ordinal)
                || entity.Status != GeneralStatus.Active
                || entity.IsDefault != false
                || entity.SortOrder != item.SortOrder
                || entity.ParentId != parentId;
            if (!hasChanges) return false;
            entity.Name = item.Name;
            entity.Status = GeneralStatus.Active;
            entity.IsDefault = false;
            entity.SortOrder = item.SortOrder;
            entity.ParentId = parentId;
            return true;
        }

        private sealed class OccupationSeedItem
        {
            [JsonPropertyName("code")]
            public string Code { get; init; } = string.Empty;
            [JsonPropertyName("name")]
            public string Name { get; init; } = string.Empty;
            public int SortOrder { get; init; }
        }
    }
}
