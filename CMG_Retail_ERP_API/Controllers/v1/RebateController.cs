using System.Net;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Rebate;
using CMG_Retail_ERP_Service.Repositories.Rebate.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMG_Retail_ERP_API.Controllers.v1
{
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]
    [Tags("08.3.1 Supplier Rebate & Consignment  - Rebate Inquiry")]
    public class RebateController : BaseController
    {
        private readonly IRebateRepository _repository;

        public RebateController(IRebateRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            string? search,
            [FromQuery] PaginationFilter pageFilter,
            [FromQuery] RebateFilterDto filter)
        {
            try
            {
                var validFilter = new PaginationFilter(pageFilter.PageNo, pageFilter.PageSize);
                var result = await _repository.GetAllAsync(search, validFilter, filter);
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
                var result = await _repository.GetByIdAsync(id);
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

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateAsync(
            int id,
            [FromBody] RebateUpdateDto dto)
        {
            try
            {
                await _repository.UpdateAsync(id, dto);
                return Ok();
            }
            catch (CustomException ex)
            {
                return StatusCode((int)ex.StatusCode, new { message = ex.Message, errors = ex.ErrorMessages });
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    "An unexpected error occurred during update.");
            }
        }

        [HttpPut("UpdateStatus/{id}")]
        public async Task<IActionResult> UpdateStatusAsync(
            int id)
        {
            try
            {
                await _repository.UpdateStausAsync(id);
                return Ok();
            }
            catch (CustomException ex)
            {
                return StatusCode((int)ex.StatusCode, new { message = ex.Message, errors = ex.ErrorMessages });
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    "An unexpected error occurred during update.");
            }
        }

        [HttpDelete("DeleteStatus/{id}")]
        public async Task<IActionResult> DeleteAsync(
            int id)
        {
            try
            {
                await _repository.DeleteAsync(id);
                return Ok();
            }
            catch (CustomException ex)
            {
                return StatusCode((int)ex.StatusCode, new { message = ex.Message, errors = ex.ErrorMessages });
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    "An unexpected error occurred during delete.");
            }
        }
    }
}