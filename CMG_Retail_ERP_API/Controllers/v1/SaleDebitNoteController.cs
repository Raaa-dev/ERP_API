using System.Net;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.SaleCreditNote;
using CMG_Retail_ERP_Service.Repositories.SaleCreditNote.Dto;
using CMG_Retail_ERP_Service.Repositories.SaleDebitNote;
using CMG_Retail_ERP_Service.Repositories.SaleDebitNote.Dto;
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
    [Tags("02.7 WholeSale -Sale Debit Note")]
    public class SaleDebitNoteController : ControllerBase
    {
        private readonly ISaleDebitNoteRepository _SaleDebitNoteRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SaleDebitNoteController(
            ISaleDebitNoteRepository SaleDebitNoteRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _SaleDebitNoteRepository = SaleDebitNoteRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            string? search,
            [FromQuery] PaginationFilter pageFilter,
            [FromQuery] SaleDebitNoteFilterDto filter)
        {
            try
            {
                var validFilter = new PaginationFilter(pageFilter.PageNo, pageFilter.PageSize);
                var result = await _SaleDebitNoteRepository.GetAllAsync(search, validFilter, filter);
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
                var result = await _SaleDebitNoteRepository.GetByIdAsync(id);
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
        public async Task<IActionResult> CreateAsync([FromBody] SaleDebitNoteCreateDto dto)
        {
            try
            {
                var result = await _SaleDebitNoteRepository.CreateAsync(dto);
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
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] SaleDebitNoteUpdateDto dto)
        {
            try
              {
                var result = await _SaleDebitNoteRepository.UpdateAsync(id, dto);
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

        [HttpPut("Submit/{id}")]
        public async Task<IActionResult> RequestForApprovalStatusAsync(
            int id,
            [FromBody] SaleDebitNoteStatusUpdate dto)
        {
            try
            {
                var result = await _SaleDebitNoteRepository.RequestForApprovalStatusAsync(id, dto);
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
            [FromBody] SaleDebitNoteStatusUpdate dto)
        {
            try
            {
                var result = await _SaleDebitNoteRepository.ApproveStatusAsync(id, dto);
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
            [FromBody] SaleDebitNoteStatusUpdate dto)
        {
            try
            {
                var result = await _SaleDebitNoteRepository.RejectStatusAsync(id, dto);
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
            var result = await _SaleDebitNoteRepository.GetAllInvoiceAsync();
            return Ok(result);
            
        }
        
        [HttpGet("GetCreditNoteNumber/{CNNumber}")]
        public async Task<IActionResult> GetByCreditNoteNumber(string CNNumber)
        {
            try
            {
                var result = await _SaleDebitNoteRepository.GetCreditNoteAsync(CNNumber);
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
        
    }
}