using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.User;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using CMG_Retail_ERP_Service.Repositories.ItemDivision.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemDivision;
using CMG_Retail_ERP_Service.Repositories.RolePermission;
using CMG_Retail_ERP_Service.Repositories.RolePermission.Dto;
using Microsoft.AspNetCore.Authorization;
using CMG_Retail_ERP_Service.Exceptions;
using System.Net;
using CMG_Retail_ERP_Service.Repositories.Role;

namespace CMG_Retail_ERP_API.Controllers.v1
{
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]

    [Tags("01.4.2 Master Data - Item Master - Division")]

    public class ItemDivisionController : ControllerBase
    {
        private readonly IItemDivisionRepository _Repository;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public ItemDivisionController(IItemDivisionRepository Repository, IHttpContextAccessor httpContextAccessor)
        {
 
            _Repository = Repository;
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(string? search, [FromQuery] PaginationFilter pageFilter, [FromQuery] ItemDivisionFilterDto roleFilter)

        {
            try
            {
                var validFilter = new PaginationFilter(pageFilter.PageNo, pageFilter.PageSize);
                var result = await _Repository.GetAllAsync(search, validFilter, roleFilter);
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
                var result = await _Repository.GetByIdAsync(id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] ItemDivisionWriteDto dto)
        {
            try
            {
                var result = await _Repository.CreateAsync(dto);
                // Successful creation usually returns 201 Created or 200 OK/201 Created
                return Ok(result);
            }
            // 1. Catch your specific exception
            catch (CustomException ex)
            {
                // 2. Return a custom result based on the StatusCode from the exception
                // The framework's 'StatusCode' method lets you set the status code and return a body.
                return StatusCode((int)ex.StatusCode, new
                {
                    message = ex.Message,
                    errors = ex.ErrorMessages // Include detailed messages if available
                });

                // If you were only using 400:
                // return BadRequest(ex.Message); 
            }
            // 3. Catch all other unexpected exceptions and return 500
            catch (Exception ex)
            {
                // This should only be for true internal errors (database connection loss, etc.)
                // Never return 'ex' directly in the body for security reasons.
                return StatusCode((int)HttpStatusCode.InternalServerError, "An unexpected error occurred during creation.");
            }
        }


        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] ItemDivisionUpdateDto dto)
        {
            

            try
            {
                var result = await _Repository.UpdateAsync(id, dto);
                // Successful creation usually returns 201 Created or 200 OK/201 Created
                return Ok(result);
            }
            // 1. Catch your specific exception
            catch (CustomException ex)
            {
                // 2. Return a custom result based on the StatusCode from the exception
                // The framework's 'StatusCode' method lets you set the status code and return a body.
                return StatusCode((int)ex.StatusCode, new
                {
                    message = ex.Message,
                    errors = ex.ErrorMessages // Include detailed messages if available
                });

                // If you were only using 400:
                // return BadRequest(ex.Message); 
            }
            // 3. Catch all other unexpected exceptions and return 500
            catch (Exception ex)
            {
                // This should only be for true internal errors (database connection loss, etc.)
                // Never return 'ex' directly in the body for security reasons.
                return StatusCode((int)HttpStatusCode.InternalServerError, "An unexpected error occurred during creation.");
            }
        }

      


    }
}
