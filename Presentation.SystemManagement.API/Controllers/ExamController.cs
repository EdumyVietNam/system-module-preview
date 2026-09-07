using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Presentation.Common.Constants;
using Presentation.Context.DTOs.Pagination;
using Presentation.Services.Interfaces;

namespace Presentation.SystemManagement.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
    public class ExamController : ControllerBase
    {
        private readonly ILogger<ExamController> _logger;
        private readonly IStringLocalizer _localizer;
        private readonly IExamService _examService;

        public ExamController(
            ILogger<ExamController> logger,
            IStringLocalizerFactory stringLocalizerFactory,
            IExamService examService)
        {
            _logger = logger;
            _examService = examService;
            _localizer = stringLocalizerFactory.Create("ExamController", "Presentation.SystemManagement.API");
        }

        [HttpPost("[action]")]
        public IActionResult Pagination([FromBody] PagingRequest request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(_localizer["invalid_request"].Value);
                }

                var res = _examService.GetPaginationCustom(request);
                return Ok(res);
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var examVm = _examService.GetByIdCustom(id);

                if (examVm == null)
                {
                    return NotFound(_localizer["exam_not_found"].Value);
                }

                return Ok(examVm);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error occurred while fetching ExamId: {ExamId}", id);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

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