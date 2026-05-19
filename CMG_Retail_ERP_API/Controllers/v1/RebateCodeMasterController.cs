using System.Net;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.RebateCodeMaster;
using CMG_Retail_ERP_Service.Repositories.RebateCodeMaster.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMG_Retail_ERP_API.Controllers.v1
{
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]
    [Tags("08.1.1 Supplier Rebate & Consignment  - Rebate Code Master")]
    public class RebateCodeMasterController : ControllerBase
    {
        private readonly IRebateCodeMasterRepository _rebateCodeRepository;

        public RebateCodeMasterController(IRebateCodeMasterRepository rebateCodeRepository)
        {
            _rebateCodeRepository = rebateCodeRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            string? search,
            [FromQuery] PaginationFilter pageFilter,
            [FromQuery] RebateCodeMasterFilterDto filter)
        {
            try
            {
                var validFilter = new PaginationFilter(pageFilter.PageNo, pageFilter.PageSize);
                var result = await _rebateCodeRepository.GetAllAsync(search, validFilter, filter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            try
            {
                var result = await _rebateCodeRepository.GetByIdAsync(id);
                return Ok(result);
            }
            catch (CustomException ex)
            {
                return StatusCode((int)ex.StatusCode, new
                {
                    message = ex.Message,
                    errors = ex.ErrorMessages
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] RebateCodeMasterWriteDto dto)
        {
            try
            {
                var result = await _rebateCodeRepository.CreateAsync(dto);
                return Ok(result);
            }
            catch (CustomException ex)
            {
                return StatusCode((int)ex.StatusCode, new
                {
                    message = ex.Message,
                    errors = ex.ErrorMessages
                });
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    $"An unexpected error occurred during creation. {ex.Message}");
            }
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] RebateCodeMasterUpdateDto dto)
        {
            try
            {
                var result = await _rebateCodeRepository.UpdateAsync(id, dto);
                return Ok(result);
            }
            catch (CustomException ex)
            {
                return StatusCode((int)ex.StatusCode, new
                {
                    message = ex.Message,
                    errors = ex.ErrorMessages
                });
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    $"An unexpected error occurred during update. {ex.Message}");
            }
        }
    }
}
