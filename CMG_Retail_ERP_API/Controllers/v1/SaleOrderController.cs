using System.Net;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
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
    [Tags("02.4 WholeSale - Sale Order")]
    public class SalesOrderController : ControllerBase
    {
        private readonly ISalesOrderRepository _salesOrderRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SalesOrderController(
            ISalesOrderRepository salesOrderRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _salesOrderRepository = salesOrderRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            string? search,
            string? searchbyitem,
            [FromQuery] PaginationFilter pageFilter,
            [FromQuery] SalesOrderFilterDto filter) {
            try
            {
                var validFilter = new PaginationFilter(pageFilter.PageNo, pageFilter.PageSize);
                var result = await _salesOrderRepository.GetAllAsync(search,searchbyitem, validFilter, filter);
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
                var result = await _salesOrderRepository.GetByIdAsync(id);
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
        public async Task<IActionResult> CreateAsync([FromBody] SalesOrderCreateDto dto)
        {
            try
            {
                var result = await _salesOrderRepository.CreateAsync(dto);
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

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] SalesOrderUpdateDto dto)
        {
            try
              {
                var result = await _salesOrderRepository.UpdateAsync(id, dto);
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
            [FromBody] SalesOrderStatusUpdateDto dto)
        {
            try
            {
                var result = await _salesOrderRepository.RequestForApprovalStatusAsync(id, dto);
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

        [HttpPut("ApproveSO/{id}")]
        public async Task<IActionResult> ApproveStatusAsync(
            int id,
            [FromBody] SalesOrderStatusUpdateDto dto)
        {
            try
            {
                var result = await _salesOrderRepository.ApproveStatusAsync(id, dto);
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

        [HttpPut("RejectSO/{id}")]
        public async Task<IActionResult> RejectStatusAsync(
            int id,
            [FromBody] SalesOrderStatusUpdateDto dto)
        {
            try
            {
                var result = await _salesOrderRepository.RejectStatusAsync(id, dto);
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

        [HttpPut("CancelSO/{id}")]
        public async Task<IActionResult> CancelStatusAsync(
            int id,
            [FromBody] SalesOrderStatusUpdateDto dto)
        {
            try
            {
                var result = await _salesOrderRepository.CancelStatusAsync(id, dto);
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
                    "An unexpected error occurred during cancellation.");
            }
        }
        
        
        [HttpGet("GetAllSaleInvoice")]
        public async Task<IActionResult> GetAllSaleInvoice(
            string? search,
            string? searchbyitem,
            [FromQuery] PaginationFilter pageFilter,
            [FromQuery] SalesOrderFilterDto filter)
        {
            try
            {
                var validFilter = new PaginationFilter(pageFilter.PageNo, pageFilter.PageSize);
                var result = await _salesOrderRepository.GetAllSaleOrderInvoice(search, searchbyitem ,validFilter, filter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpGet("GetBySaleInvoiceId/{id}")]
        public async Task<IActionResult> GetBySaleInvoiceId(int id)
        {
            try
            {
                var result = await _salesOrderRepository.GetbySaleOrderInvoicebyId(id);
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
        
        
        [HttpPut("UpdatedInvoice/{id}")]
        public async Task<IActionResult> UpdateInvoices(
            int id,
            [FromBody] SaleInvoiceUpdate dto)
        {
            try
            {
                var result = await _salesOrderRepository.UpdateInvoiceAsync(id, dto);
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
        
        
        
        [HttpGet("GetBySaleInvoiceNumber/{invoiceNumber}")]
        public async Task<IActionResult> GetBySaleInvoiceNumber(string invoiceNumber)
        {
            try
            {
                var result = await _salesOrderRepository.GetInvoiceNumber(invoiceNumber);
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