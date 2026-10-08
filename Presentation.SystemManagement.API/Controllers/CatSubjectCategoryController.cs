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

        public SubjectCategoryController(
            ILogger<SubjectCategoryController> logger,
            ICatSubjectCategoryService catSubjectCategoryService,
            IStringLocalizerFactory stringLocalizerFactory
        )
        {
            _logger = logger;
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
    }
}
