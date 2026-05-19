using System.Net;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.RebateCodeMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.RebateUpload;
using CMG_Retail_ERP_Service.Repositories.RebateUpload.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMG_Retail_ERP_API.Controllers.v1
{
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]
    [Tags("08.2.1 Supplier Rebate & Consignment  - Rebate Upload")]
    public class RebateUploadController : BaseController
    {
        private readonly IRebateUploadRepository _repository;

        public RebateUploadController(IRebateUploadRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            string? search,
            [FromQuery] PaginationFilter pageFilter,
            [FromQuery] RebateUploadFilterDto filter)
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

        [HttpGet("Template")]
        public async Task<IActionResult> DownloadTemplate()
        {
            try
            {
                var dateTime = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");

                var stream = await _repository.DownloadTemplate();

                if (stream == null)
                    return NotFound("Template not found.");

                var fileName = $"RebateTemplate_{dateTime}.xlsx";

                return File(stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    fileName);
            }
            catch (CustomException ex)
            {
                return StatusCode((int)ex.StatusCode, new { message = ex.Message, errors = ex.ErrorMessages });
            }
            catch (Exception)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    "An unexpected error occurred during download.");
            }
        }
        
        [HttpGet("{importLogId}/SuccessFile")]
        public async Task<IActionResult> DownloadSuccessFile(int importLogId)
        {
            try
            {
                var result = await _repository.DownloadSuccessFile(importLogId);

                return File(result.Stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    result.FileName);
            }
            catch (CustomException ex)
            {
                return StatusCode((int)ex.StatusCode, new { message = ex.Message, errors = ex.ErrorMessages });
            }
            catch (Exception)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    "An unexpected error occurred during download.");
            }
        }
        
        [HttpGet("{importLogId}/ErrorFile")]
        public async Task<IActionResult> DownloadErrorFile(int importLogId)
        {
            try
            {
                var result = await _repository.DownloadErrorFile(importLogId);

                return File(result.Stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    result.FileName);
            }
            catch (CustomException ex)
            {
                return StatusCode((int)ex.StatusCode, new { message = ex.Message, errors = ex.ErrorMessages });
            }
            catch (Exception)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    "An unexpected error occurred during download.");
            }
        }


        [HttpPost("UploadTemplate")]
        public async Task<IActionResult> UploadStockTakeAdjustmentExcel(IFormFile file)
        {
            try
            {
                var result = await _repository.UploadRebateExcel(file);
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
                    message = ex.Message, errors = ex.ErrorMessages // Include detailed messages if available
                });

                // If you were only using 400:
                // return BadRequest(ex.Message); 
            }
            // 3. Catch all other unexpected exceptions and return 500
            catch (Exception ex)
            {
                // This should only be for true internal errors (database connection loss, etc.)
                // Never return 'ex' directly in the body for security reasons.
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    "An unexpected error occurred during creation.");
            }
        }
    }
}