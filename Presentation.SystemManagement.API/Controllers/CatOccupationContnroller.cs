using AutoMapper;
using CommonLibrary.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Presentation.Common.Constants;
using Presentation.Context.DTOs;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Services.interfaces;

namespace Presentation.SystemManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OccupationController : ControllerBase
    {
        private readonly ILogger<OccupationController> _logger;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer _localizer;
        private readonly ICatOccupationService _catOccupationService;
        private readonly IReferenceChecker _referenceChecker;

        public OccupationController(
            ILogger<OccupationController> logger,
            IMapper mapper,
            ICatOccupationService catOccupationService,
            IReferenceChecker referenceChecker,
            IStringLocalizerFactory stringLocalizerFactory
        )
        {
            _logger = logger;
            _mapper = mapper;
            _referenceChecker = referenceChecker;
            _catOccupationService = catOccupationService;
            _localizer = stringLocalizerFactory.Create("OccupationController", "Presentation.SystemManagement.API");
        }

        /// <summary>
        /// Lấy danh sách các ngành nghề trong một trang
        /// Có thể truy cập theo từ đầu, theo số trang, theo từ khoảng, v.v.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public async Task<IActionResult> Paginantion([FromBody] PagingRequest request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(_localizer["invalid_request"].Value);
                }

                var standardPageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
                var record = _catOccupationService.GetMany(x => x.Status != Common.Constants.GeneralStatus.Deleted)
                    .OrderBy(x => x.CreatedAt).AsQueryable();

                if (request.Keyword != null)
                {
                    record = record.Where(
                            x => x.Name != null &&
                            x.Name.Contains(request.Keyword)
                    );
                }

                var items = record
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToList();

                var res = new PagingResponse<CatOccupationVM>()
                {
                    Records = _mapper.Map<List<CatOccupationVM>>(items),
                    numberOfRecord = items.Count,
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
        /// Lấy một ngành nghề theo id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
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
        /// Tạo một ngành nghề
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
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
        /// Cập nhật một ngành nghề
        /// </summary>
        /// <param name="request"></param>
        /// <param name="id"></param>
        /// <returns></returns>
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
        /// Xoá một ngành nghề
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
    }
}