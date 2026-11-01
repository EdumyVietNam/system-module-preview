using System.Security.Claims;
using System.Linq;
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
using Presentation.Models;
using Presentation.Services.Interfaces;

namespace Presentation.SystemManagement.API.Controllers
{

    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class CourseController : ControllerBase
    {
        private readonly ILogger<CourseController> _logger;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer _localizer;
        private readonly ICourseService _courseService;
        private readonly IExamService _examService;
        private readonly IReferenceChecker _referenceChecker;
        private readonly IEnrollmentService _enrollmentService;
        private readonly ICourseSectionService _sectionService;
        private readonly ILessonService _lessonService;
        private readonly IResourceService _resourceService;
        private readonly IChatService _chatService;

        public CourseController(
            ILogger<CourseController> logger,
            IMapper mapper,
            IStringLocalizerFactory stringLocalizerFactory,
            ICourseService courseService,
            IExamService examService,
            IReferenceChecker referenceChecker,
            IEnrollmentService enrollmentService,
            ICourseSectionService sectionService,
            ILessonService lessonService,
            IResourceService resourceService,
            IChatService chatService
        )
        {
            _logger = logger;
            _mapper = mapper;
            _courseService = courseService;
            _examService = examService;
            _referenceChecker = referenceChecker;
            _enrollmentService = enrollmentService;
            _sectionService = sectionService;
            _lessonService = lessonService;
            _resourceService = resourceService;
            _chatService = chatService;
            _localizer = stringLocalizerFactory.Create("CourseController", "Presentation.SystemManagement.API");
        }

        /// <summary>
        /// Lấy tất cả khóa học đang hoạt động
        /// </summary>
        [HttpGet]
        [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
        public IActionResult GetActive()
        {
            try
            {
                var items = _courseService
                    .GetMany(x => x.Status != GeneralStatus.Deleted)
                    .OrderBy(x => x.CreatedAt)
                    .ToList();

                if (items.Count == 0)
                {
                    return Ok(new List<CourseVM>());
                }

                var courseVms = _mapper.Map<List<CourseVM>>(items);

                EnrichCourseData(courseVms);

                return Ok(courseVms);
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Lấy danh sách khóa học phân trang, hỗ trợ tìm kiếm theo từ khóa
        /// </summary>
        [HttpPost("[action]")]
        [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
        public IActionResult Pagination([FromBody] PagingRequest request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(_localizer["invalid_request"].Value);
                }

                IQueryable<Course> record = _courseService.GetMany(x => x.Status != GeneralStatus.Deleted)
                    .AsNoTracking()
                    .OrderByDescending(x => x.CreatedAt)
                    .ThenByDescending(x => x.Id);
                if (!string.IsNullOrWhiteSpace(request.Keyword))
                {
                    // The helper runs in C#; materialize once before client-side search.
                    record = record.AsEnumerable().Where(x =>
                        VietnameseStringHelper.ContainsNormalized(x.Title, request.Keyword)).ToList().AsQueryable();
                }

                var totalRecord = record.Count();
                var items = record
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToList();

                var courseVms = _mapper.Map<List<CourseVM>>(items);

                EnrichCourseData(courseVms);

                var res = new PagingResponse<CourseVM>()
                {
                    Records = courseVms,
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
        /// Lấy thông tin chi tiết một khóa học
        /// </summary>
        [HttpGet("{id}")]
        [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
        public IActionResult GetById(int id)
        {
            try
            {
                var entity = _courseService
                    .GetMany(c => c.Id == id && c.Status == GeneralStatus.Active)
                    .FirstOrDefault();

                if (entity == null)
                {
                    return NotFound(_localizer["course_not_found"].Value);
                }

                var courseVm = _mapper.Map<CourseVM>(entity);

                EnrichCourseData(new List<CourseVM> { courseVm });

                return Ok(courseVm);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error occurred while fetching CourseId: {CourseId}", id);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Xóa mềm khóa học và vô hiệu hóa Exam liên quan. 
        /// Chặn xóa nếu khóa học đã có học viên ghi danh hoặc đang bị tham chiếu.
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var course = _courseService.GetById(id);
                if (course == null)
                {
                    return NotFound(_localizer["course_not_found"].Value);
                }

                var hasActiveStudents = await _enrollmentService.HasActiveStudentsAsync(id);
                if (hasActiveStudents)
                {
                    return BadRequest(_localizer["course_is_inuse"].Value);
                }

                var deletedAt = DateTime.UtcNow;
                course.Status = GeneralStatus.Deleted;
                course.UpdatedAt = deletedAt;
                _courseService.Update(course);

                // Cùng DbContext/scoped transaction với Course: không để phòng chat còn hoạt động
                // sau khi khóa học đã bị xóa mềm.
                _chatService.DeactivateCourseConversations(id, deletedAt);

                var exams = _examService.GetMany(e => e.CourseId == id && e.Status != GeneralStatus.Deleted).ToList();
                foreach (var exam in exams)
                {
                    exam.Status = GeneralStatus.Deleted;
                    exam.UpdatedAt = DateTime.UtcNow;
                }

                if (exams.Any())
                {
                    _examService.Update(exams);
                }

                _courseService.SaveChanges();
                return Ok();
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Đề xuất random danh sách 7 khóa học ngãu nhiên thuộc danh mục môn học.
        /// Không lấy những khóa học đã mua/trong giỏ hàng
        /// </summary>
        /// <param name="subjectCategoryId"></param>
        /// <returns></returns>
        [HttpGet("[action]/{subjectCategoryId:int}")]
        public async Task<IActionResult> Propose(int subjectCategoryId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();
            try
            {
                var items = await _courseService.GetProposedAsync(subjectCategoryId, userId);
                var views = _mapper.Map<List<CourseVM>>(items);
                var ids = items.Select(x => x.Id).ToList();
                var counts = await _examService.GetMany(x => x.CourseId.HasValue && ids.Contains(x.CourseId.Value)
                        && x.Status == GeneralStatus.Active).AsNoTracking()
                    .GroupBy(x => x.CourseId!.Value).Select(x => new { CourseId = x.Key, Count = x.Count() })
                    .ToDictionaryAsync(x => x.CourseId, x => x.Count);
                foreach (var view in views)
                {
                    view.Sections = new List<CourseSectionVM>();
                    view.TotalExams = counts.GetValueOrDefault(view.Id);
                }
                return Ok(views);
            }
            catch (ArgumentException exception)
            {
                return BadRequest(_localizer[exception.Message].Value);
            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(_localizer[exception.Message].Value);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Could not propose courses for subject category {SubjectCategoryId}", subjectCategoryId);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Bổ sung dữ liệu cho các khóa học: đếm Exam Active và nạp Sections, Lessons, Resources đang Active
        /// </summary>
        private void EnrichCourseData(List<CourseVM> courseVms)
        {
            if (courseVms == null || courseVms.Count == 0) return;

            var courseIds = courseVms.Select(x => x.Id).ToList();

            var examCounts = _examService
                .GetMany(e => e.CourseId != null && courseIds.Contains(e.CourseId.Value) && e.Status == GeneralStatus.Active)
                .GroupBy(e => e.CourseId!.Value)
                .Select(g => new { CourseId = g.Key, Count = g.Count() })
                .ToDictionary(g => g.CourseId, g => g.Count);

            var sections = _sectionService
                .GetMany(s => courseIds.Contains(s.CourseId) && s.Status == GeneralStatus.Active)
                .OrderBy(s => s.Order)
                .ToList();
            var sectionDict = sections.GroupBy(s => s.CourseId).ToDictionary(g => g.Key, g => g.ToList());

            var lessonDict = new Dictionary<int, List<Lesson>>();
            var sectionIds = sections.Select(s => s.Id).ToList();
            if (sectionIds.Count > 0)
            {
                var lessons = _lessonService
                    .GetMany(l => sectionIds.Contains(l.SectionId) && l.Status == GeneralStatus.Active)
                    .OrderBy(l => l.Order)
                    .ToList();
                lessonDict = lessons.GroupBy(l => l.SectionId).ToDictionary(g => g.Key, g => g.ToList());
            }

            var resourceDict = new Dictionary<int, List<Resource>>();
            var lessonIds = lessonDict.Values.SelectMany(x => x).Select(x => x.Id).ToList();
            if (lessonIds.Count > 0)
            {
                resourceDict = _resourceService
                    .GetMany(r => lessonIds.Contains(r.LessonId) && r.Status == GeneralStatus.Active)
                    .AsEnumerable()
                    .GroupBy(r => r.LessonId)
                    .ToDictionary(g => g.Key, g => g.ToList());
            }

            foreach (var courseVm in courseVms)
            {
                courseVm.TotalExams = examCounts.TryGetValue(courseVm.Id, out var count) ? count : 0;

                if (!sectionDict.TryGetValue(courseVm.Id, out var courseSections)) continue;

                courseVm.Sections = courseSections.Select(section =>
                {
                    var sectionVm = _mapper.Map<CourseSectionVM>(section);
                    if (lessonDict.TryGetValue(section.Id, out var sectionLessons))
                    {
                        sectionVm.Lessons = sectionLessons.Select(lesson =>
                        {
                            var lessonVm = _mapper.Map<LessonVM>(lesson);
                            if (resourceDict.TryGetValue(lesson.Id, out var lessonResources))
                            {
                                lessonVm.Resources = _mapper.Map<List<ResourceVM>>(lessonResources);
                            }
                            return lessonVm;
                        }).ToList();
                    }
                    return sectionVm;
                }).ToList();
            }
        }
    }
}
