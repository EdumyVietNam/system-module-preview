using System.Linq;
using AutoMapper;
using CommonLibrary.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Presentation.Common.Constants;
using Presentation.Context.CoreDBModelContext;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Services.Interfaces;

namespace Presentation.SystemManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourseController : ControllerBase
    {
        private readonly ILogger<CourseController> _logger;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer _localizer;
        private readonly ICourseService _courseService;
        private readonly IExamService _examService;
        private readonly IReferenceChecker _referenceChecker;
        private readonly ApplicationDbContext _context;
        private readonly IEnrollmentService _enrollmentService;

        public CourseController(
            ILogger<CourseController> logger,
            IMapper mapper,
            IStringLocalizerFactory stringLocalizerFactory,
            ICourseService courseService,
            IExamService examService,
            IReferenceChecker referenceChecker,
            ApplicationDbContext context,
            IEnrollmentService enrollmentService
        )
        {
            _logger = logger;
            _mapper = mapper;
            _courseService = courseService;
            _examService = examService;
            _referenceChecker = referenceChecker;
            _context = context;
            _enrollmentService = enrollmentService;
            _localizer = stringLocalizerFactory.Create("CourseController", "Presentation.SystemManagement.API");
        }

        /// <summary>
        /// Lấy tất cả khóa học đang hoạt động
        /// </summary>
        [HttpGet]
        public IActionResult GetActive()
        {
            try
            {
                var items = _courseService
                    .GetMany(x => x.Status != GeneralStatus.Deleted)
                    .OrderBy(x => x.CreatedAt)
                    .ToList();

                var courseVms = _mapper.Map<List<CourseVM>>(items);

                var courseIds = items.Select(x => x.Id).ToList();
                if (courseIds.Any())
                {
                    var examCounts = _examService.GetMany(e => e.CourseId != null && courseIds.Contains(e.CourseId ?? 0) && e.Status == (GeneralStatus)1)
                        .GroupBy(e => e.CourseId ?? 0)
                        .ToDictionary(g => g.Key, g => g.Count());

                    foreach (var vm in courseVms)
                    {
                        vm.TotalExams = examCounts.TryGetValue(vm.Id, out var count) ? count : 0;
                    }
                }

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
        public IActionResult Pagination([FromBody] PagingRequest request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(_localizer["invalid_request"].Value);
                }

                var record = _courseService.GetMany(x => x.Status != GeneralStatus.Deleted)
                    .OrderBy(x => x.CreatedAt).AsQueryable();

                if (!string.IsNullOrWhiteSpace(request.Keyword))
                {
                    record = record.Where(
                            x => x.Title != null &&
                            x.Title.Contains(request.Keyword)
                    );
                }

                var items = record
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

                var courseVms = _mapper.Map<List<CourseVM>>(items);

                // Lấy tổng Exam cho dữ liệu phân trang
                var courseIds = items.Select(x => x.Id).ToList();
                if (courseIds.Any())
                {
                    var examCounts = _examService.GetMany(e => e.CourseId != null && courseIds.Contains(e.CourseId ?? 0) && e.Status == (GeneralStatus)1)
                        .GroupBy(e => e.CourseId ?? 0)
                        .ToDictionary(g => g.Key, g => g.Count());

                    foreach (var vm in courseVms)
                    {
                        vm.TotalExams = examCounts.TryGetValue(vm.Id, out var count) ? count : 0;
                    }
                }

                var res = new PagingResponse<CourseVM>()
                {
                    Records = courseVms, // Dùng biến đã được gán TotalExams
                    TotalRecords = record.Count(),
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
        /// Lấy thông tin chi tiết một khóa học (Bao gồm Lesson, Resource và đếm Exam)
        /// Chỉ trả về những dữ liệu đang ở trạng thái Active (Status == 1)
        /// </summary>
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var activeStatus = (GeneralStatus)1;

                var entity = _context.Set<Course>()
                    .Where(c => c.Id == id && c.Status == activeStatus)
                    .Include(c => c.Exams.Where(e => e.Status == activeStatus))
                    .Include(c => c.Sections.Where(s => s.Status == activeStatus))
                        .ThenInclude(s => s.Lessons.Where(l => l.Status == activeStatus))
                    .FirstOrDefault();

                if (entity == null)
                {
                    return NotFound(_localizer["course_not_found"].Value);
                }

                var courseVm = _mapper.Map<CourseVM>(entity);
                courseVm.TotalExams = entity.Exams.Count;

                var lessonIds = entity.Sections
                    .SelectMany(s => s.Lessons)
                    .Select(l => l.Id)
                    .ToList();

                if (lessonIds.Any())
                {
                    var activeResources = _context.Set<Resource>()
                        .Where(r => lessonIds.Contains(r.LessonId) && r.Status == activeStatus)
                        .ToList();

                    var resourceDictionary = activeResources
                        .GroupBy(r => r.LessonId)
                        .ToDictionary(g => g.Key, g => g.ToList());

                    foreach (var sectionVm in courseVm.Sections)
                    {
                        foreach (var lessonVm in sectionVm.Lessons)
                        {
                            if (resourceDictionary.TryGetValue(lessonVm.Id, out var resourcesForLesson))
                            {
                                lessonVm.Resources = _mapper.Map<List<ResourceVM>>(resourcesForLesson);
                            }
                            else
                            {
                                lessonVm.Resources = new List<ResourceVM>();
                            }
                        }
                    }
                }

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

                course.Status = GeneralStatus.Deleted;
                course.UpdatedAt = DateTime.UtcNow;
                _courseService.Update(course);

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
    }
}