using AutoMapper;
using CommonLibrary.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Presentation.Common.Constants;
using Presentation.Common.Helpers;
using Presentation.Context.DTOs.NotificationType;
using Presentation.Context.CoreDBModelContext;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Services.Interfaces;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Presentation.SystemManagement.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
    public class CatNotificationTypeController : ControllerBase
    {
        private readonly ILogger<CatNotificationTypeController> _logger;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer _localizer;
        private readonly ICatNotificationTypeService _catNotificationTypeService;
        private readonly IReferenceChecker _referenceChecker;
        private readonly ApplicationDbContext _dbContext;

        public CatNotificationTypeController(
            ILogger<CatNotificationTypeController> logger,
            IMapper mapper,
            ICatNotificationTypeService service,
            IReferenceChecker referenceChecker,
            IStringLocalizerFactory stringLocalizerFactory,
            ApplicationDbContext dbContext
        )
        {
            _logger = logger;
            _mapper = mapper;
            _referenceChecker = referenceChecker;
            _dbContext = dbContext;
            _catNotificationTypeService = service;
            _localizer = stringLocalizerFactory.Create("CatNotificationTypeController", "Presentation.SystemManagement.API");
        }

        /// <summary>
        /// Đồng bộ toàn bộ mã trong NotificationType vào danh mục loại thông báo.
        /// Có thể gọi lại; ID và trạng thái của bản ghi hiện có được giữ nguyên.
        /// </summary>
        /// <param name="cancellationToken">Token hủy yêu cầu.</param>
        /// <returns>Số bản ghi được thêm, cập nhật và giữ nguyên.</returns>
        [HttpPost("[action]")]
        public async Task<IActionResult> Seed(CancellationToken cancellationToken)
        {
            var fields = typeof(NotificationType).GetFields(BindingFlags.Public | BindingFlags.Static)
                .Where(field => field.IsLiteral && !field.IsInitOnly && field.FieldType == typeof(string))
                .OrderBy(field => field.Name, StringComparer.Ordinal)
                .ToArray();
            var definitions = fields.Select(field => new
            {
                Code = (string)field.GetRawConstantValue()!,
                Name = Regex.Replace(field.Name, "([a-z0-9])([A-Z])", "$1 $2")
            }).ToArray();
            if (definitions.GroupBy(item => item.Code, StringComparer.Ordinal).Any(group => group.Count() > 1))
                return BadRequest("NotificationType contains duplicate codes.");

            await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var existing = await _dbContext.CAT_NotificationTypes
                    .Where(item => item.Code != null)
                    .ToDictionaryAsync(item => item.Code!, StringComparer.Ordinal, cancellationToken);
                var inserted = 0;
                var updated = 0;
                var unchanged = 0;
                foreach (var definition in definitions)
                {
                    var (name, icon, color) = GetSeedMetadata(definition.Code, definition.Name);
                    var description = $"Loại thông báo {definition.Code}.";
                    if (!existing.TryGetValue(definition.Code, out var entity))
                    {
                        _dbContext.CAT_NotificationTypes.Add(new CAT_NotificationType
                        {
                            Code = definition.Code,
                            Name = name,
                            Description = description,
                            Icon = icon,
                            Color = color,
                            Status = GeneralStatus.Active,
                            CreatedBy = "system:notification-type-seed"
                        });
                        inserted++;
                    }
                    else if (entity.Name != name || entity.Description != description
                        || entity.Icon != icon || entity.Color != color)
                    {
                        entity.Name = name;
                        entity.Description = description;
                        entity.Icon = icon;
                        entity.Color = color;
                        entity.UpdatedAt = DateTime.UtcNow;
                        updated++;
                    }
                    else unchanged++;
                }

                await _dbContext.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
                return Ok(new { Inserted = inserted, Updated = updated, Unchanged = unchanged, Total = definitions.Length });
            }
            catch (Exception exception)
            {
                await transaction.RollbackAsync(CancellationToken.None);
                _logger.LogError(exception, "Cannot seed notification types");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        private static (string Name, string Icon, string Color) GetSeedMetadata(string code, string fallbackName)
        {
            var names = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                [NotificationType.PaymentSuccess] = "Thanh toán thành công",
                [NotificationType.CourseEnrolled] = "Học viên đăng ký khóa học",
                [NotificationType.ExamEnrolled] = "Học viên đăng ký đề thi",
                [NotificationType.ChatMessageReceived] = "Tin nhắn học viên",
                [NotificationType.CommentReply] = "Trả lời bình luận",
                [NotificationType.InstructorApplicationApproved] = "Đơn giảng viên được duyệt",
                [NotificationType.InstructorApplicationRejected] = "Đơn giảng viên bị từ chối",
                [NotificationType.InstructorCourseApproved] = "Khóa học được duyệt",
                [NotificationType.InstructorCourseRejected] = "Khóa học bị từ chối",
                [NotificationType.InstructorExamApproved] = "Đề thi được duyệt",
                [NotificationType.InstructorExamRejected] = "Đề thi bị từ chối"
            };
            var category = code.Split('_', 2)[0];
            var (icon, color) = category switch
            {
                "PAYMENT" or "PAYOUT" or "REVENUE" => ("payment", "#16A34A"),
                "COURSE" or "EXAM" or "ENROLLMENT" => ("school", "#2563EB"),
                "CHAT" or "CONVERSATION" or "COMMENT" => ("forum", "#7C3AED"),
                "INSTRUCTOR" => ("verified", "#0D9488"),
                "SYSTEM" => ("notifications", "#475569"),
                _ => ("notifications", "#475569")
            };
            return (names.GetValueOrDefault(code, fallbackName), icon, color);
        }

        /// <summary>
        /// Lấy tất cả loại thông báo đang hoạt động
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetActive()
        {
            try
            {
                var items = _catNotificationTypeService
                    .GetMany(x => x.Status != GeneralStatus.Deleted)
                    .ToList();
                return Ok(_mapper.Map<List<CatNotificationTypeVM>>(items));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Lấy danh sách các loại thông báo trong một trang
        /// có thể truy cập theo từ đầu, theo số trang, theo từ khoá, v.v.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public async Task<IActionResult> Pagination([FromBody] PagingRequest request)
        {
            try
            {
                if (request == null) return BadRequest(_localizer["invalid_request"].Value);

                var standardPageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
                IQueryable<CAT_NotificationType> record = _catNotificationTypeService.GetMany(x => x.Status != Common.Constants.GeneralStatus.Deleted)
                    .AsNoTracking()
                    .OrderByDescending(x => x.CreatedAt)
                    .ThenByDescending(x => x.Id);

                if (!string.IsNullOrWhiteSpace(request.Keyword))
                {
                    // The helper runs in C#; materialize once before client-side search.
                    record = record.AsEnumerable().Where(x =>
                        VietnameseStringHelper.ContainsNormalized(x.Name, request.Keyword)).ToList().AsQueryable();
                }

                var totalRecord = record.Count();
                var items = record
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToList();

                var res = new PagingResponse<CatNotificationTypeVM>()
                {
                    Records = _mapper.Map<List<CatNotificationTypeVM>>(items),
                    TotalRecords = totalRecord,
                    PageNumber = request.PageNumber
                };

                return Ok(res);
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Lấy một loại thông báo theo id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var entity = _catNotificationTypeService.GetMany(x => x.Id == id).FirstOrDefault();
                if (entity == null) return NotFound(_localizer["notificationtype_not_found"].Value);
                return Ok(_mapper.Map<CatNotificationTypeVM>(entity));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Tạo một loại thông báo mới
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CatNotificationTypeVM request)
        {
            try
            {
                if (request == null) return BadRequest(_localizer["invalid_request"].Value);
                if (string.IsNullOrEmpty(request.Code)) return BadRequest(_localizer["notificationtype_code_required"].Value);
                var isDuplicate = await _catNotificationTypeService.IsDuplicateCode(request.Code);
                if (isDuplicate) return BadRequest(_localizer["notificationtype_code_duplicate"].Value);

                var entity = _mapper.Map<CAT_NotificationType>(request);
                _catNotificationTypeService.Add(entity);
                _catNotificationTypeService.SaveChanges();
                return Ok(_mapper.Map<CatNotificationTypeVM>(entity));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Cập nhật một loại thông báo
        /// </summary>
        /// <param name="request"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] NotificationTypeCreate request)
        {
            try
            {
                if (request == null) return BadRequest(_localizer["invalid_request"].Value);

                var entity = _catNotificationTypeService.GetMany(x => x.Id == id).FirstOrDefault();
                if (entity == null) return NotFound(_localizer["notificationtype_not_found"].Value);
                if (string.IsNullOrEmpty(request.Code)) return BadRequest(_localizer["notificationtype_code_required"].Value);
                var isDuplicate = await _catNotificationTypeService.IsDuplicateCode(request.Code!, id);

                _mapper.Map(request, entity);
                _catNotificationTypeService.Update(entity);
                _catNotificationTypeService.SaveChanges();
                return Ok(_mapper.Map<CatNotificationTypeVM>(entity));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Xóa một loại thông báo
        /// chỉ đổi status, không xóa cứng
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var entity = _catNotificationTypeService.GetMany(x => x.Id == id).FirstOrDefault();
                if (entity == null) return NotFound(_localizer["notificationtype_not_found"].Value);

                var isUsed = await _referenceChecker.IsReferencedAsync<CAT_NotificationType>(id);
                if (isUsed) return BadRequest(_localizer["notificationtype_is_inuse"].Value);

                entity.Status = GeneralStatus.Deleted;
                _catNotificationTypeService.Update(entity);
                _catNotificationTypeService.SaveChanges();
                return Ok();
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }
    }
}
