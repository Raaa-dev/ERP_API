using System.Net;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.SaleCreditNote;
using CMG_Retail_ERP_Service.Repositories.SaleCreditNote.Dto;
using CMG_Retail_ERP_Service.Repositories.SaleOrder.Dto;
using CMG_Retail_ERP_Service.Repositories.SaleOrder;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMG_Retail_ERP_API.Controllers.v1
{
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]
    [Tags("02.6 WholeSale -Sale Credit Note")]
    public class SaleCreditNoteController : ControllerBase
    {
        private readonly ISaleCreditNoteRepository _SaleCreditNoteRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SaleCreditNoteController(
            ISaleCreditNoteRepository SaleCreditNoteRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _SaleCreditNoteRepository = SaleCreditNoteRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            string? search,
            [FromQuery] PaginationFilter pageFilter,
            [FromQuery] SaleCreditNoteFilterDto filter)
        {
            try
            {
                var validFilter = new PaginationFilter(pageFilter.PageNo, pageFilter.PageSize);
                var result = await _SaleCreditNoteRepository.GetAllAsync(search, validFilter, filter);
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
                var result = await _SaleCreditNoteRepository.GetByIdAsync(id);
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
                    "An unexpected error occurred during retrieval.");
            }
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] SaleCreditNoteCreateDto dto)
        {
            try
            {
                var result = await _SaleCreditNoteRepository.CreateAsync(dto);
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
                    "An unexpected error occurred during creation.");
            }
        }
        //
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] SaleCreditNoteUpdateDto dto)
        {
            try
              {
                var result = await _SaleCreditNoteRepository.UpdateAsync(id, dto);
                return Ok(result);
            }
            catch (CustomException ex)
            {
                return StatusCode((int)ex.StatusCode, new
                {
                    message = ex .Message, 
                    errors = ex.ErrorMessages 
                });
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    "An unexpected error occurred during update.");
            }
        }

        [HttpPut("SubmitSO/{id}")]
        public async Task<IActionResult> RequestForApprovalStatusAsync(
            int id,
            [FromBody] SaleCreditNoteStatusUpdate dto)
        {
            try
            {
                var result = await _SaleCreditNoteRepository.RequestForApprovalStatusAsync(id, dto);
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
                    "An unexpected error occurred during submission.");
            }
        }
        
        [HttpPut("Approve/{id}")]
        public async Task<IActionResult> ApproveStatusAsync(
            int id,
            [FromBody] SaleCreditNoteStatusUpdate dto)
        {
            try
            {
                var result = await _SaleCreditNoteRepository.ApproveStatusAsync(id, dto);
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
                    "An unexpected error occurred during approval.");
            }
        }
        
        [HttpPut("Reject/{id}")]
        public async Task<IActionResult> RejectStatusAsync(
            int id,
            [FromBody] SaleCreditNoteStatusUpdate dto)
        {
            try
            {
                var result = await _SaleCreditNoteRepository.RejectStatusAsync(id, dto);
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
                    "An unexpected error occurred during rejection.");
            }
        }
        //
        // [HttpPut("CancelSO/{id}")]
        // public async Task<IActionResult> CancelStatusAsync(
        //     int id,
        //     [FromBody] SalesOrderStatusUpdateDto dto)
        // {
        //     try
        //     {
        //         var result = await _SaleCreditNoteRepository.CancelStatusAsync(id, dto);
        //         return Ok(result);
        //     }
        //     catch (CustomException ex)
        //     {
        //         return StatusCode((int)ex.StatusCode, new
        //         {
        //             message = ex.Message,
        //             errors = ex.ErrorMessages
        //         });
        //     }
        //     catch (Exception ex)
        //     {
        //         return StatusCode((int)HttpStatusCode.InternalServerError,
        //             "An unexpected error occurred during cancellation.");
        //     }
        // }
        //
        //
        //
     
        
        
        [HttpGet("GetAllInvoice")]
        public async Task<IActionResult> GetAllInvoiceAsync()
        {
            var result = await _SaleCreditNoteRepository.GetAllInvoiceAsync();
            return Ok(result);
            
        }
        
    }
}