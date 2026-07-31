using System.Linq;
using AutoMapper;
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
    public class ExamController : ControllerBase
    {
        private readonly ILogger<ExamController> _logger;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer _localizer;
        private readonly IExamService _examService;
        private readonly ApplicationDbContext _context;

        public ExamController(
            ILogger<ExamController> logger,
            IMapper mapper,
            IStringLocalizerFactory stringLocalizerFactory,
            IExamService examService,
            ApplicationDbContext context)
        {
            _logger = logger;
            _mapper = mapper;
            _examService = examService;
            _context = context;
            _localizer = stringLocalizerFactory.Create("ExamController", "Presentation.SystemManagement.API");
        }

        /// <summary>
        /// Lấy danh sách Exam phân trang, hỗ trợ tìm kiếm theo từ khóa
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

                // Dùng ApplicationDbContext để Include lấy CourseName và đếm TotalQuestions
                var query = _context.Set<Exam>()
                    .Where(x => x.Status != GeneralStatus.Deleted)
                    .Include(x => x.Course)
                    .Include(x => x.ExamQuestions)
                    .OrderBy(x => x.CreatedAt)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(request.Keyword))
                {
                    query = query.Where(x => x.Title != null && x.Title.Contains(request.Keyword));
                }

                var items = query
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToList();

                var examVms = _mapper.Map<List<ExamVM>>(items);

                var res = new PagingResponse<ExamVM>()
                {
                    Records = examVms,
                    TotalRecords = query.Count(),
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
        /// Lấy thông tin chi tiết một Exam
        /// </summary>
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var activeStatus = (GeneralStatus)1;

                var entity = _context.Set<Exam>()
                    .Include(x => x.Course)
                    .Include(x => x.ExamQuestions)
                    .FirstOrDefault(x => x.Id == id && x.Status == activeStatus);

                if (entity == null)
                {
                    return NotFound(_localizer["exam_not_found"].Value);
                }

                var examVm = _mapper.Map<ExamVM>(entity);
                return Ok(examVm);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error occurred while fetching ExamId: {ExamId}", id);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Xóa mềm Exam (Cập nhật examStatus -> -1)
        /// </summary>
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var exam = _examService.GetById(id);
                if (exam == null)
                {
                    return NotFound(_localizer["exam_not_found"].Value);
                }

                exam.Status = GeneralStatus.Deleted;
                exam.UpdatedAt = DateTime.UtcNow;

                _examService.Update(exam);
                _examService.SaveChanges(); 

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