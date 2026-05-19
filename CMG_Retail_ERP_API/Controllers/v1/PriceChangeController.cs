using System.Net;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.CostChange;
using CMG_Retail_ERP_Service.Repositories.CostChange.Dto;
using CMG_Retail_ERP_Service.Repositories.PriceChange;
using CMG_Retail_ERP_Service.Repositories.PriceChange.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace CMG_Retail_ERP_API.Controllers.v1
{
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]

    [Tags("05.1.1 Price Management - Price Change")]

    public class PriceChangeController : ControllerBase
    {
        private readonly IPriceChangeRepository _Repository;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public PriceChangeController(IPriceChangeRepository Repository, IHttpContextAccessor httpContextAccessor)
        {

            _Repository = Repository;
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(string? search, [FromQuery] PaginationFilter pageFilter, [FromQuery] PriceChangeHeaderFilterDto filter)

        {
            try
            {
                var validFilter = new PaginationFilter(pageFilter.PageNo, pageFilter.PageSize);
                var result = await _Repository.GetAllAsync(search, validFilter, filter);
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

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] PriceChangeHeaderWriteDto dto)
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
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] PriceChangeHeaderUpdateDto dto)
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


        [HttpPut("EffectPriceChange/{id}")]
        public async Task<IActionResult> EffectStatusAsync(int id, PriceChangeHeaderStatus dto)
        {


            try
            {
                var result = await _Repository.EffectStatusAsync(id, dto);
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


        [HttpGet("DownloadPriceChangeTemplate")]
        public async Task<IActionResult> DownloadPriceChangeTemplate()
        {
            try
            {
                var dateTime = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");

                var stream = await _Repository.DownloadPriceChangeTemplate();

                if (stream == null)
                    return NotFound("Template not found.");

                var fileName = $"PriceChangeTemplate_{dateTime}.xlsx";

                return File(stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    fileName);
            }
            catch (CustomException ex)
            {
                return StatusCode((int)ex.StatusCode, new
                {
                    message = ex.Message,
                    errors = ex.ErrorMessages
                });
            }
            catch (Exception)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    "An unexpected error occurred during download.");
            }
        }


        [HttpPost("UploadPriceChangeExcel")]
        public async Task<IActionResult> UploadPriceChangeExcel(int priceChangeId, IFormFile file)
        {
            try
            {
                var result = await _Repository.UploadPriceChangeExcel(priceChangeId, file);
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
                return StatusCode((int)HttpStatusCode.InternalServerError, "An unexpected error occurred during creation.");
            }
        }
    }
}
