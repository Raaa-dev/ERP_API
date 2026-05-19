using System.Net;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.CheckingDevice.Dto;
using CMG_Retail_ERP_Service.Repositories.DeviceToken;
using CMG_Retail_ERP_Service.Repositories.DeviceToken.Dto;
using CMG_Retail_ERP_Service.Repositories.FileLocation.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using CMG_Retail_ERP_Service.Repositories.Role;
using CMG_Retail_ERP_Service.Repositories.Role.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace CMG_Retail_ERP_API.Controllers.v1
{
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]

    [Tags("30.2 Other - File Location")]


    public class FileLocationController : ControllerBase
    {
        private readonly IFileLocationRepository _fileLocationRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public FileLocationController(IFileLocationRepository fileLocationRepository, IHttpContextAccessor httpContextAccessor)
        {
            _fileLocationRepository = fileLocationRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpGet]
        [SwaggerOperation("Get a list of file.")]
        public async Task<IActionResult> GetAllAsync(string? search, [FromQuery] PaginationFilter pageFilter, [FromQuery] FileLocationFilterDto filter)

        {
            try
            {
                var validFilter = new PaginationFilter(pageFilter.PageNo, pageFilter.PageSize);
                var result = await _fileLocationRepository.GetAllAsync(search, validFilter, filter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }


        [HttpGet("GetById/{id}")]
        [SwaggerOperation(Summary = "Get by id.")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            try
            {
                var result = await _fileLocationRepository.GetByIdAsync(id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }

        [HttpPost("Create")]
        [SwaggerOperation(Summary = "Create a new file location.")]
        public async Task<IActionResult> CreateAsync([FromForm] FileLocationWriteDto dto)
        {
            try
            {
                var result = await _fileLocationRepository.CreateAsync(dto);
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

        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Delete a file location by ID.")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            try
            {
                var result = await _fileLocationRepository.DeleteAsync(id);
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
