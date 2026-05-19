using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.CheckingDevice.Dto;
using CMG_Retail_ERP_Service.Repositories.DeviceToken;
using CMG_Retail_ERP_Service.Repositories.DeviceToken.Dto;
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

    [Tags("20.2 User Management - Device Token")]

    public class DeviceTokenController : ControllerBase
    {
        private readonly IDeviceTokenRepository _deviceTokenRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DeviceTokenController(IDeviceTokenRepository deviceTokenRepository, IHttpContextAccessor httpContextAccessor)
        {
            _deviceTokenRepository = deviceTokenRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpGet]
        [SwaggerOperation("Get a list of DeviceToken.")]
        public async Task<IActionResult> GetAllAsync(string? search, [FromQuery] PaginationFilter pageFilter, [FromQuery] DeviceTokenFilterDto filter)

        {
            try
            {
                var validFilter = new PaginationFilter(pageFilter.PageNo, pageFilter.PageSize);
                var result = await _deviceTokenRepository.GetAllAsync(search, validFilter, filter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }


        [HttpGet("GetById/{id}")]
        [SwaggerOperation(Summary = "Get DeviceToken by id.")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            try
            {
                var result = await _deviceTokenRepository.GetByIdAsync(id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }

        [HttpPost("Create")]
        [SwaggerOperation(Summary = "Create a new DeviceToken.")]
        public async Task<IActionResult> CreateAsync([FromBody] DeviceTokenWriteDto dto)
        {
            try
            {
                var createdBy = _httpContextAccessor.HttpContext.User.Identity.Name;
                var result = await _deviceTokenRepository.CreateAsync(dto, createdBy);
                return Ok(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPut("Update/{id}")]
        //[SwaggerOperation(Summary = "Accept the DeviceToken by id.")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] DeviceTokenUpdateDto dto)
        {
            try
            {
                var updatedBy = _httpContextAccessor.HttpContext.User.Identity.Name;
                var result = await _deviceTokenRepository.UpdateAsync(id, dto, updatedBy);
                return Ok(result);
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }

        [HttpPost("CheckingDevice")]
        [SwaggerOperation(Summary = "Register DeviceToken.")]
        public async Task<IActionResult> CheckingDeviceAsync([FromBody] RegisterDeviceRequestDto dto)
        {
            try
            {
               
                var result = await _deviceTokenRepository.CheckingDeviceAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost("Logout")]
        [SwaggerOperation(Summary = "Clear (delete) device token.")]
        public async Task<IActionResult> ClearDeviceTokenAsync([FromQuery] string deviceId)
        {
            try
            {
                var result = await _deviceTokenRepository.ClearDeviceTokenAsync( deviceId);


                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, BaseResponse<string>.Fail(500, $"Internal server error: {ex.Message}"));
            }
        }


    }
}
