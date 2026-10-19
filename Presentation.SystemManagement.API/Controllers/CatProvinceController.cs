using AutoMapper;
using CommonLibrary.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Presentation.Common.Constants;
using Presentation.Common.Helpers;
using Presentation.Context.CoreDBModelContext;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.ViewModels;
using Presentation.SystemManagement.API.Helpers;
using Presentation.Models;
using Presentation.Services.interfaces;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Presentation.SystemManagement.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
    public class CatProvinceController : ControllerBase
    {
        private readonly ILogger<CatProvinceController> _logger;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer _localizer;
        private readonly IProvinceService _catProvinceService;
        private readonly IReferenceChecker _referenceChecker;
        private readonly ApplicationDbContext _dbContext;
        private readonly IWebHostEnvironment _environment;

        public CatProvinceController(
            ILogger<CatProvinceController> logger,
            IMapper mapper,
            IProvinceService catProvinceService,
            IReferenceChecker referenceChecker,
            IStringLocalizerFactory stringLocalizerFactory,
            ApplicationDbContext dbContext,
            IWebHostEnvironment environment
        )
        {
            _catProvinceService = catProvinceService;
            _logger = logger;
            _mapper = mapper;
            _referenceChecker = referenceChecker;
            _dbContext = dbContext;
            _environment = environment;
            _localizer = stringLocalizerFactory.Create("CatProvinceController", "Presentation.SystemManagement.API");
        }

        /// <summary>
        /// Lấy toàn bộ danh sách tỉnh thành
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetActive()
        {
            try
            {
                var items = _catProvinceService
                    .GetMany(x => x.Status != GeneralStatus.Deleted)
                    .ToList();

                var nodes = items.Select(x => _mapper.Map<CatProvinceVM>(x)).ToList();
                var vmMap = CategoryTreeBuilder.Build(
                    nodes, x => x.Id, x => x.ParentId,
                    x => new CatProvinceVM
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
                        "Province cycle: omitted Children edge from parent {ParentId} to child {ChildId}; source ParentId is unchanged",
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
        /// Lấy danh sách địa bàn hành chính phân trang dạng cây 2 cấp (tỉnh → phường), hỗ trợ tìm kiếm và sắp xếp
        /// </summary>
        /// <param name="request">Thông tin phân trang, tìm kiếm, sắp xếp</param>
        /// <returns>Danh sách tỉnh/phường dạng lồng (mỗi tỉnh chứa danh sách phường bên trong)</returns>
        [HttpPost("[action]")]
        public IActionResult Pagination([FromBody] PagingRequest request)
        {
            try
            {
                var allItems = _catProvinceService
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
                    var vm = _mapper.Map<CatProvinceVM>(parent);
                    vm.Children = childrenByParent[parent.Id]
                        .Select(c => _mapper.Map<CatProvinceVM>(c))
                        .ToList();
                    return vm;
                }).ToList();

                var res = new PagingResponse<CatProvinceVM>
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
        /// Lấy thông tin một địa bàn hành chính theo mã định danh
        /// </summary>
        /// <param name="id">Mã định danh của địa bàn</param>
        /// <returns>Thông tin chi tiết địa bàn</returns>
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var province = _catProvinceService.GetById(id);
                if (province == null)
                {
                    return NotFound(_localizer["province_not_found"].Value);
                }
                return Ok(_mapper.Map<CatProvinceVM>(province));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Tạo mới một địa bàn hành chính
        /// </summary>
        /// <param name="request">Thông tin địa bàn cần tạo</param>
        /// <returns>Địa bàn vừa được tạo</returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CatProvinceVM request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(_localizer["invalid_request"].Value);
                }
                var isDuplicate = await _catProvinceService.IsDuplicateCode(request.Code);
                if (isDuplicate)
                {
                    return BadRequest(_localizer["province_code_duplicate"].Value);
                }
                var entity = _mapper.Map<CAT_Province>(request);

                _catProvinceService.Add(entity);
                _catProvinceService.SaveChanges();
                return Ok(_mapper.Map<CatProvinceVM>(entity));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Cập nhật thông tin một địa bàn hành chính
        /// </summary>
        /// <param name="id">Mã định danh địa bàn cần cập nhật</param>
        /// <param name="request">Thông tin cập nhật</param>
        /// <returns>Địa bàn sau khi cập nhật</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CatProvinceVM request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(_localizer["invalid_request"].Value);
                }

                var province = _catProvinceService.GetById(id);
                if (province == null)
                {
                    return NotFound(_localizer["province_not_found"].Value);
                }

                _mapper.Map(request, province);
                _catProvinceService.Update(province);
                _catProvinceService.SaveChanges();
                return Ok(_mapper.Map<CatProvinceVM>(province));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Xoá mềm một địa bàn hành chính (chuyển trạng thái Deleted), chỉ xoá khi không còn được tham chiếu
        /// </summary>
        /// <param name="id">Mã định danh địa bàn cần xoá</param>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var province = _catProvinceService.GetById(id);
                if (province == null)
                {
                    return NotFound(_localizer["province_not_found"].Value);
                }

                var isUsed = await _referenceChecker.IsReferencedAsync<CAT_Province>(id);
                if (isUsed)
                {
                    return BadRequest(_localizer["province_is_inuse"].Value);
                }

                province.Status = GeneralStatus.Deleted;
                _catProvinceService.Update(province);
                _catProvinceService.SaveChanges();
                return Ok();
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }


        /// <summary>
        /// Seed danh mục tỉnh/thành và phường/xã từ dữ liệu đóng gói cùng ứng dụng.
        /// Endpoint hỗ trợ chạy lại an toàn bằng cách upsert theo mã địa bàn.
        /// </summary>
        /// <param name="cancellationToken">Token huỷ request.</param>
        /// <returns>Số lượng bản ghi đã thêm, cập nhật hoặc giữ nguyên theo từng cấp.</returns>
        [HttpPost("[action]")]
        [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
        public async Task<IActionResult> Seed(CancellationToken cancellationToken)
        {
            try
            {
                var seedDirectory = Path.Combine(_environment.ContentRootPath, "Data", "Seeds");
                var provincePath = Path.Combine(seedDirectory, "province.json");
                var wardPath = Path.Combine(seedDirectory, "ward.json");

                if (!System.IO.File.Exists(provincePath) || !System.IO.File.Exists(wardPath))
                {
                    _logger.LogError(
                        "Không tìm thấy dữ liệu seed tỉnh thành tại {SeedDirectory}",
                        seedDirectory);
                    return StatusCode(500, _localizer["interal_server_error"].Value);
                }

                Dictionary<string, ProvinceSeedItem> provinces;
                Dictionary<string, WardSeedItem> wards;

                try
                {
                    provinces = await DeserializeSeedFileAsync<ProvinceSeedItem>(
                        provincePath,
                        cancellationToken);
                    wards = await DeserializeSeedFileAsync<WardSeedItem>(
                        wardPath,
                        cancellationToken);
                }
                catch (JsonException e)
                {
                    _logger.LogWarning(e, "Không thể đọc dữ liệu seed tỉnh thành");
                    return BadRequest(new
                    {
                        Message = "Dữ liệu seed tỉnh thành không hợp lệ.",
                        Errors = new[] { e.Message }
                    });
                }

                var validationErrors = ValidateSeedData(provinces, wards);
                if (validationErrors.Count > 0)
                {
                    _logger.LogWarning(
                        "Dữ liệu seed tỉnh thành không hợp lệ: {ValidationErrors}",
                        string.Join("; ", validationErrors));
                    return BadRequest(new
                    {
                        Message = "Dữ liệu seed tỉnh thành không hợp lệ.",
                        Errors = validationErrors
                    });
                }

                await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

                try
                {
                    var existingEntities = await _dbContext.CAT_Provinces
                        .Where(x => x.Code != null && x.Code != string.Empty)
                        .ToListAsync(cancellationToken);
                    var entitiesByCode = existingEntities.ToDictionary(
                        x => x.Code!,
                        StringComparer.Ordinal);

                    var provinceInserted = 0;
                    var provinceUpdated = 0;
                    var provinceUnchanged = 0;

                    foreach (var item in provinces.Values.OrderBy(x => x.Code, StringComparer.Ordinal))
                    {
                        if (!entitiesByCode.TryGetValue(item.Code, out var entity))
                        {
                            entity = CreateSeedEntity(item.Code, item.NameWithType);
                            _dbContext.CAT_Provinces.Add(entity);
                            entitiesByCode.Add(item.Code, entity);
                            provinceInserted++;
                            continue;
                        }

                        if (ApplySeedValues(entity, item.NameWithType, null))
                        {
                            provinceUpdated++;
                        }
                        else
                        {
                            provinceUnchanged++;
                        }
                    }

                    // Cần lưu cấp tỉnh trước để EF sinh Id dùng làm ParentId cho phường/xã.
                    await _dbContext.SaveChangesAsync(cancellationToken);

                    var wardInserted = 0;
                    var wardUpdated = 0;
                    var wardUnchanged = 0;

                    foreach (var item in wards.Values.OrderBy(x => x.Code, StringComparer.Ordinal))
                    {
                        var parentId = entitiesByCode[item.ParentCode].Id;

                        if (!entitiesByCode.TryGetValue(item.Code, out var entity))
                        {
                            entity = CreateSeedEntity(item.Code, item.NameWithType, parentId);
                            _dbContext.CAT_Provinces.Add(entity);
                            entitiesByCode.Add(item.Code, entity);
                            wardInserted++;
                            continue;
                        }

                        if (ApplySeedValues(entity, item.NameWithType, parentId))
                        {
                            wardUpdated++;
                        }
                        else
                        {
                            wardUnchanged++;
                        }
                    }

                    await _dbContext.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);

                    return Ok(new
                    {
                        Provinces = new
                        {
                            Inserted = provinceInserted,
                            Updated = provinceUpdated,
                            Unchanged = provinceUnchanged,
                            Total = provinces.Count
                        },
                        Wards = new
                        {
                            Inserted = wardInserted,
                            Updated = wardUpdated,
                            Unchanged = wardUnchanged,
                            Total = wards.Count
                        }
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
                        _logger.LogError(rollbackException, "Lỗi khi rollback transaction seed tỉnh thành");
                    }

                    throw;
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Lỗi khi seed dữ liệu tỉnh thành");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        private static async Task<Dictionary<string, TSeedItem>> DeserializeSeedFileAsync<TSeedItem>(
            string path,
            CancellationToken cancellationToken)
        {
            await using var stream = System.IO.File.OpenRead(path);
            var result = await JsonSerializer.DeserializeAsync<Dictionary<string, TSeedItem>>(
                stream,
                cancellationToken: cancellationToken);

            return result ?? throw new JsonException($"Không thể đọc dữ liệu seed từ {path}.");
        }

        private static List<string> ValidateSeedData(
            IReadOnlyDictionary<string, ProvinceSeedItem> provinces,
            IReadOnlyDictionary<string, WardSeedItem> wards)
        {
            var errors = new List<string>();
            var provinceCodes = new HashSet<string>(StringComparer.Ordinal);
            var allCodes = new HashSet<string>(StringComparer.Ordinal);

            if (provinces.Count == 0)
            {
                errors.Add("Danh sách tỉnh/thành không được rỗng.");
            }

            if (wards.Count == 0)
            {
                errors.Add("Danh sách phường/xã không được rỗng.");
            }

            foreach (var (key, item) in provinces)
            {
                ValidateCommonSeedItem(key, item.Code, item.NameWithType, errors);

                if (!string.IsNullOrWhiteSpace(item.Code))
                {
                    if (!provinceCodes.Add(item.Code))
                    {
                        errors.Add($"Mã tỉnh/thành bị trùng: {item.Code}.");
                    }

                    if (!allCodes.Add(item.Code))
                    {
                        errors.Add($"Mã địa bàn bị trùng: {item.Code}.");
                    }
                }
            }

            foreach (var (key, item) in wards)
            {
                ValidateCommonSeedItem(key, item.Code, item.NameWithType, errors);

                if (!string.IsNullOrWhiteSpace(item.Code) && !allCodes.Add(item.Code))
                {
                    errors.Add($"Mã địa bàn bị trùng giữa hai cấp: {item.Code}.");
                }

                if (string.IsNullOrWhiteSpace(item.ParentCode))
                {
                    errors.Add($"Phường/xã {key} thiếu parent_code.");
                }
                else if (!provinceCodes.Contains(item.ParentCode))
                {
                    errors.Add($"Phường/xã {key} tham chiếu tỉnh cha không tồn tại: {item.ParentCode}.");
                }
            }

            return errors;
        }

        /// <summary>
        /// valid seed item tỉnh thành từ json
        /// </summary>
        /// <param name="key"></param>
        /// <param name="code"></param>
        /// <param name="nameWithType"></param>
        /// <param name="errors"></param>
        private static void ValidateCommonSeedItem(
            string key,
            string code,
            string nameWithType,
            ICollection<string> errors)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                errors.Add($"Bản ghi {key} thiếu code.");
            }
            else
            {
                if (!string.Equals(key, code, StringComparison.Ordinal))
                {
                    errors.Add($"Key {key} không khớp code {code}.");
                }

                if (code.Length > 50)
                {
                    errors.Add($"Code {code} vượt quá 50 ký tự.");
                }
            }

            if (string.IsNullOrWhiteSpace(nameWithType))
            {
                errors.Add($"Bản ghi {key} thiếu name_with_type.");
            }
            else if (nameWithType.Length > 255)
            {
                errors.Add($"Tên của bản ghi {key} vượt quá 255 ký tự.");
            }
        }

        private static CAT_Province CreateSeedEntity(string code, string name, int? parentId = null)
            => new()
            {
                Code = code,
                Name = name,
                ParentId = parentId,
                CreatedBy = "system:province-seed",
                Status = GeneralStatus.Active
            };

        private static bool ApplySeedValues(CAT_Province entity, string name, int? parentId)
        {
            var hasChanges = !string.Equals(entity.Name, name, StringComparison.Ordinal)
                || entity.ParentId != parentId
                || entity.Status != GeneralStatus.Active;

            if (!hasChanges)
            {
                return false;
            }

            entity.Name = name;
            entity.ParentId = parentId;
            entity.Status = GeneralStatus.Active;
            return true;
        }

        private sealed class ProvinceSeedItem
        {
            [JsonPropertyName("code")]
            public string Code { get; init; } = string.Empty;

            [JsonPropertyName("name_with_type")]
            public string NameWithType { get; init; } = string.Empty;
        }

        private sealed class WardSeedItem
        {
            [JsonPropertyName("code")]
            public string Code { get; init; } = string.Empty;

            [JsonPropertyName("name_with_type")]
            public string NameWithType { get; init; } = string.Empty;

            [JsonPropertyName("parent_code")]
            public string ParentCode { get; init; } = string.Empty;
        }
    }
}
