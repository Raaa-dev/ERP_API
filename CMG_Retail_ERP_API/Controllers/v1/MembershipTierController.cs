using System.Net;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.MembershipTier;
using CMG_Retail_ERP_Service.Repositories.MembershipTier.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMG_Retail_ERP_API.Controllers.v1
{
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]
    [Tags("06.1.2 Loyalty Program & Voucher - Membership Master")]
    public class MembershipTierController : ControllerBase
    {
        private readonly IMembershipTierRepository _repo;

        public MembershipTierController(IMembershipTierRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            string? search,
            [FromQuery] PaginationFilter pageFilter,
            [FromQuery] MembershipTierFilterDto filter)
        {
            try
            {
                var validFilter = new PaginationFilter(pageFilter.PageNo, pageFilter.PageSize);
                var result = await _repo.GetAllAsync(search, validFilter, filter);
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
                var result = await _repo.GetByIdAsync(id);
                return Ok(result);
            }
            catch (CustomException ex)
            {
                return StatusCode((int)ex.StatusCode, new { message = ex.Message, errors = ex.ErrorMessages });
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] MembershipTierWriteDto dto)
        {
            try
            {
                var result = await _repo.CreateAsync(dto);
                return Ok(result);
            }
            catch (CustomException ex)
            {
                return StatusCode((int)ex.StatusCode, new { message = ex.Message, errors = ex.ErrorMessages });
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    $"Unexpected error during creation. {ex.Message}");
            }
        }
        [HttpPut("Update/{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] MembershipTierUpdateDto dto)
        {
            try
            {
                var result = await _repo.UpdateAsync(id, dto);
                return Ok(result);
            }
            catch (NotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (CustomException ex)
            {
                return StatusCode((int)ex.StatusCode, new { message = ex.Message, errors = ex.ErrorMessages });
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    new { message = $"Unexpected error during update. {ex.Message}" });
            }
        }
    }
}
