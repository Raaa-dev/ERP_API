using System.Net;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.DeliveryOrder;
using CMG_Retail_ERP_Service.Repositories.DeliveryOrder.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMG_Retail_ERP_API.Controllers.v1
{
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]
    [Tags("02.5 WholeSale - Delivery Order")]
    public class DeliveryOrderController : ControllerBase
    {
        private readonly IDeliveryOrderRepository _deliveryOrderRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DeliveryOrderController(
            IDeliveryOrderRepository deliveryOrderRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _deliveryOrderRepository = deliveryOrderRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            string? search,
            [FromQuery] PaginationFilter pageFilter,
            [FromQuery] DeliveryOrderFilterDto filter)
        {
            try
            {
                var validFilter = new PaginationFilter(pageFilter.PageNo, pageFilter.PageSize);
                var result = await _deliveryOrderRepository.GetAllAsync(search, validFilter, filter);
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
                var result = await _deliveryOrderRepository.GetByIdAsync(id);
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

        [HttpPost("AutoCreate/{salesOrderId}")]
        public async Task<IActionResult> AutoCreateFromSOAsync(int salesOrderId)
        {
            try
            {
                var result = await _deliveryOrderRepository.CreateFromSalesOrderAsync(salesOrderId);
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
                    "An unexpected error occurred during auto-creation.");
            }
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] DeliveryOrderCreateDto dto)
        {
            try
            {
                var result = await _deliveryOrderRepository.CreateAsync(dto);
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
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] DeliveryOrderUpdateDto dto)
        {
            try
            {
                var result = await _deliveryOrderRepository.UpdateAsync(id, dto);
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
                    "An unexpected error occurred during update.");
            }
        }

        
        // ship
        [HttpPut("ConfirmDO/{id}")]
        public async Task<IActionResult> ConfirmAsync(
            int id,
            [FromBody] DeliveryOrderStatusUpdateDto dto)
        {
            try
            {
          
            var result = await _deliveryOrderRepository.ConfirmAsync(id, dto);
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

        [HttpPut("CancelDO/{id}")]
        public async Task<IActionResult> CancelAsync(
            int id,
            [FromBody] DeliveryOrderStatusUpdateDto dto)
        {
            try
            {
                var result = await _deliveryOrderRepository.CancelAsync(id, dto);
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

        [HttpGet("GetAllSaleOrder")]
        public async Task<IActionResult> GetSaleOrderAsync()
        {
         
                var result = await _deliveryOrderRepository.GetAllSaleOrderAsync();
                return Ok(result);
            
        }
        
        [HttpGet("GetBySaleOrderId/{id}")]
        public async Task<IActionResult> GetBySaleOrderId(int id)
        {
          
                var result = await _deliveryOrderRepository.GetBySaleOrderIdAsync(id);
                return Ok(result);
          
        }
    }
}