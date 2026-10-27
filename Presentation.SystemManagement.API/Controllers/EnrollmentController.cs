using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Presentation.Common.Constants;
using Presentation.Context.ViewModels;
using Presentation.Services.Interfaces;
using System.Security.Claims;

namespace Presentation.SystemManagement.API.Controllers
{
    /// <summary>
    /// Controller quản lý giỏ hàng gồm khóa học và đề thi của người dùng.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class EnrollmentController : ControllerBase
    {
        private readonly ILogger<EnrollmentController> _logger;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer _localizer;
        private readonly IEnrollmentService _enrollmentService;
        private readonly IExamEnrollmentService _examEnrollmentService;
        private readonly ICourseService _courseService;
        private readonly IExamService _examService;
        private readonly IVoucherService _voucherService;

        /// <summary>
        /// Khởi tạo controller quản lý giỏ hàng.
        /// </summary>
        public EnrollmentController(
            IEnrollmentService enrollmentService,
            IExamEnrollmentService examEnrollmentService,
            ICourseService courseService,
            IExamService examService,
            IVoucherService voucherService,
            IMapper mapper,
            ILogger<EnrollmentController> logger,
            IStringLocalizerFactory localizer)
        {
            _enrollmentService = enrollmentService;
            _examEnrollmentService = examEnrollmentService;
            _courseService = courseService;
            _examService = examService;
            _voucherService = voucherService;
            _mapper = mapper;
            _logger = logger;
            _localizer = localizer.Create("EnrollmentController", "Presentation.SystemManagement.API");
        }

        /// <summary>
        /// Lấy tất cả vật phẩm có trong giỏ hàng của user
        /// </summary>
        /// <remarks>
        /// Trả về giỏ hàng bao gồm:
        /// - Danh sách khóa học (Enrollment.Status = InActive): thông tin cơ bản + số lượng đề thi đi kèm
        /// - Danh sách đề thi standalone (ExamEnrollment.Status = InActive): thông tin cơ bản đề thi
        /// - Tổng tiền, số lượng item, mã voucher và số tiền giảm giá (nếu có)
        /// </remarks>
        /// <param name="voucherCode">Mã voucher cần áp dụng (query, optional)</param>
        /// <param name="courseIds">Danh sách khóa học được chọn để tính giá (query, optional)</param>
        /// <param name="examIds">Danh sách đề thi được chọn để tính giá (query, optional)</param>
        /// <returns>Giỏ hàng của user (EnrollmentVM)</returns>
        /// <response code="200">Trả về giỏ hàng</response>
        /// <response code="500">Lỗi server</response>
        [HttpGet]
        public ActionResult GetAllByUserId(
            [FromQuery] string? voucherCode = null,
            [FromQuery] List<int>? courseIds = null,
            [FromQuery] List<int>? examIds = null)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            try
            {

                var result = new EnrollmentVM();

                // Lấy khóa học trong giỏ hàng (Enrollment.Status = InActive)
                var courseEnrollments = _enrollmentService
                    .GetMany(e => e.UserId == userId && e.Status == GeneralStatus.InActive)
                    .OrderByDescending(e => e.EnrolledAt)
                    .ToList();

                if (courseEnrollments.Count > 0)
                {
                    var cartCourseIds = courseEnrollments.Select(e => e.CourseId).Distinct().ToList();

                    var courseDict = _courseService
                        .GetMany(c => cartCourseIds.Contains(c.Id) && c.Status == GeneralStatus.Active)
                        .ToDictionary(x => x.Id, x => x);
                    
                    var examCounts = _examService
                        .GetMany(e => e.CourseId != null && cartCourseIds.Contains(e.CourseId.Value) && e.Status == GeneralStatus.Active)
                        .GroupBy(e => e.CourseId!.Value)
                        .Select(g => new { Key = g.Key, Count = g.Count() })
                        .ToDictionary(g => g.Key, g => g.Count);

                    foreach (var enrollment in courseEnrollments)
                    {
                        if (!courseDict.TryGetValue(enrollment.CourseId, out var course))
                        {
                            continue;
                        }

                        var courseVm = _mapper.Map<EnrollmentCourseVM>(course);
                        courseVm.EnrolledAt = enrollment.EnrolledAt;
                        courseVm.Status = enrollment.Status;
                        courseVm.TotalExams = examCounts.TryGetValue(enrollment.CourseId, out var count) ? count : 0;
                        courseVm.FinalPrice = (course.PromotionPrice.HasValue && course.Price > 0 && course.PromotionPrice.Value < course.Price)
                            ? course.PromotionPrice.Value : course.Price;

                        result.Courses.Add(courseVm);
                    }
                }

                // Lấy đề thi standalone trong giỏ hàng (ExamEnrollment.Status = InActive)
                var examEnrollments = _examEnrollmentService
                    .GetMany(e => e.UserId == userId && e.Status == GeneralStatus.InActive)
                    .OrderByDescending(e => e.EnrolledAt)
                    .ToList();

                if (examEnrollments.Count > 0)
                {
                    var cartExamIds = examEnrollments.Select(e => e.ExamId).Distinct().ToList();

                    var standaloneExams = _examService
                        .GetMany(e => cartExamIds.Contains(e.Id) && e.Status == GeneralStatus.Active)
                        .ToList();

                    var examDict = standaloneExams.ToDictionary(e => e.Id);

                    foreach (var examEnrollment in examEnrollments)
                    {
                        if (!examDict.TryGetValue(examEnrollment.ExamId, out var exam))
                        {
                            continue;
                        }

                        var examVm = _mapper.Map<EnrollmentExamVM>(exam);
                        examVm.TotalQuestions = exam.ExamQuestions?.Count ?? 0;
                        examVm.EnrolledAt = examEnrollment.EnrolledAt;
                        examVm.Status = examEnrollment.Status;
                        examVm.FinalPrice = (exam.PromotionPrice.HasValue && exam.Price > 0 && exam.PromotionPrice.Value < exam.Price)
                            ? exam.PromotionPrice.Value : exam.Price;

                        result.Exams.Add(examVm);
                    }
                }

                // Khi có filter lựa chọn, vẫn trả toàn bộ item để render giỏ hàng,
                // nhưng chỉ tính tiền/voucher trên các item user chuẩn bị thanh toán.
                result.TotalItems = result.Courses.Count + result.Exams.Count;
                var hasSelectionFilter = courseIds != null || examIds != null;
                var selectedCourseIds = courseIds?.Distinct().ToHashSet() ?? [];
                var selectedExamIds = examIds?.Distinct().ToHashSet() ?? [];

                if (hasSelectionFilter)
                {
                    var availableCourseIds = result.Courses.Select(c => c.CourseId).ToHashSet();
                    var availableExamIds = result.Exams.Select(e => e.ExamId).ToHashSet();

                    if (selectedCourseIds.Any(id => !availableCourseIds.Contains(id))
                        || selectedExamIds.Any(id => !availableExamIds.Contains(id)))
                    {
                        return BadRequest(_localizer["selected_cart_items_not_found"].Value);
                    }
                }

                var pricedCourses = hasSelectionFilter
                    ? result.Courses.Where(c => selectedCourseIds.Contains(c.CourseId))
                    : result.Courses;
                var pricedExams = hasSelectionFilter
                    ? result.Exams.Where(e => selectedExamIds.Contains(e.ExamId))
                    : result.Exams;

                result.SubTotal = pricedCourses.Sum(c => c.FinalPrice)
                    + pricedExams.Sum(e => e.FinalPrice);

                // Áp dụng voucher
                result.DiscountAmount = 0;
                result.TotalAfterDiscount = result.SubTotal;

                if (!string.IsNullOrWhiteSpace(voucherCode))
                {
                    var normalizedCode = voucherCode.Trim().ToUpperInvariant();
                    var voucher = _voucherService
                        .GetMany(v => v.Code != null && v.Code.ToUpper() == normalizedCode)
                        .FirstOrDefault();
                    var validation = _voucherService.ValidateVoucher(voucher, userId, result.SubTotal);

                    if (validation.IsValid)
                    {
                        result.VoucherCode = voucher!.Code;
                        result.DiscountAmount = validation.DiscountAmount;
                        result.TotalAfterDiscount = Math.Max(result.SubTotal - result.DiscountAmount, 0);
                    }
                    else
                    {
                        result.VoucherError = new VoucherErrorVM
                        {
                            Code = validation.ErrorCode ?? "voucher_unavailable",
                            Message = _localizer[validation.ErrorCode ?? "voucher_unavailable"].Value
                        };
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching enrollments | UserId: {UserId}", userId);
                return StatusCode(StatusCodes.Status500InternalServerError, _localizer["internal_server_error"].Value);
            }
        }

        /// <summary>
        /// Xóa một vật phẩm khỏi giỏ hàng của user hiện tại
        /// </summary>
        /// <remarks>
        /// Chỉ xóa bản ghi chưa kích hoạt (Status = InActive). Bản ghi đã mua hoặc đã ghi danh
        /// không thể bị xóa qua endpoint này.
        /// </remarks>
        /// <param name="itemType">Loại vật phẩm: Course hoặc Exam</param>
        /// <param name="itemId">ID khóa học hoặc đề thi cần xóa</param>
        /// <returns>Không có nội dung khi xóa thành công</returns>
        /// <response code="204">Xóa vật phẩm khỏi giỏ hàng thành công</response>
        /// <response code="400">Loại vật phẩm hoặc ID không hợp lệ</response>
        /// <response code="401">User chưa đăng nhập</response>
        /// <response code="404">Không tìm thấy vật phẩm trong giỏ hàng của user</response>
        /// <response code="500">Lỗi server</response>
        [HttpDelete("Cart/{itemType}/{itemId:int}")]
        public IActionResult RemoveCartItem(CartItemType itemType, int itemId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            if (itemId <= 0 || !Enum.IsDefined(itemType))
            {
                return BadRequest(_localizer["invalid_request"].Value);
            }

            try
            {
                switch (itemType)
                {
                    case CartItemType.Course:
                    {
                        var enrollment = _enrollmentService
                            .GetMany(e => e.UserId == userId
                                && e.CourseId == itemId
                                && e.Status == GeneralStatus.InActive)
                            .FirstOrDefault();

                        if (enrollment == null)
                        {
                            return NotFound(_localizer["cart_item_not_found"].Value);
                        }

                        _enrollmentService.Delete(enrollment);
                        _enrollmentService.SaveChanges();
                        break;
                    }
                    case CartItemType.Exam:
                    {
                        var examEnrollment = _examEnrollmentService
                            .GetMany(e => e.UserId == userId
                                && e.ExamId == itemId
                                && e.Status == GeneralStatus.InActive)
                            .FirstOrDefault();

                        if (examEnrollment == null)
                        {
                            return NotFound(_localizer["cart_item_not_found"].Value);
                        }

                        _examEnrollmentService.Delete(examEnrollment);
                        _examEnrollmentService.SaveChanges();
                        break;
                    }
                    default:
                        return BadRequest(_localizer["invalid_request"].Value);
                }

                _logger.LogInformation(
                    "Cart item removed | UserId: {UserId} | ItemType: {ItemType} | ItemId: {ItemId}",
                    userId, itemType, itemId);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error occurred while removing cart item | UserId: {UserId} | ItemType: {ItemType} | ItemId: {ItemId}",
                    userId, itemType, itemId);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    _localizer["internal_server_error"].Value);
            }
        }
    }
}
