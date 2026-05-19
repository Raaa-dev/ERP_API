using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Permission;
using CMG_Retail_ERP_Service.Repositories.Permission.Dto;
using CMG_Retail_ERP_Service.Repositories.PermissionGroup.Dto;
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

    [Tags("20.5 User Management - Permissions")]

    public class PermissionController : ControllerBase
    {
        private readonly IPermissionRepository _permissionRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PermissionController(IPermissionRepository permissionRepository, IHttpContextAccessor httpContextAccessor)
        {
            _permissionRepository = permissionRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpGet]
        [SwaggerOperation("Get a list of Permission.")]
        public async Task<IActionResult> GetAllAsync(string? search, [FromQuery] PaginationFilter pageFilter, [FromQuery] PermissionFilter Filter)
        {
            try
            {
                var validFilter = new PaginationFilter(pageFilter.PageNo, pageFilter.PageSize);
                var result = await _permissionRepository.GetAllAsync(search, validFilter, Filter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [HttpGet("GetById/{id}")]
        [SwaggerOperation(Summary = "Get by permission id.")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            try
            {
                var result = await _permissionRepository.GetByIdAsync(id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost("Create")]
        [SwaggerOperation(Summary = "Create a new Permission.")]
        public async Task<IActionResult> CreateAsync([FromBody] PermissionWriteDto dto)
        {
            try
            {
                var result = await _permissionRepository.CreateAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [SwaggerOperation("Assign user multi permission.")]
        [HttpPost("AssignUserMultiPermission")]
        public async Task<IActionResult> AssignUserMultiPermissionAsync([FromBody] UserPermissionWriteMultiDto dto)
        {
            try
            {
                var result = await _permissionRepository.AssignUserMultiPermissionAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("Update/{id}")]
        //[SwaggerOperation(Summary = "Accept the User by id.")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] PermissionUpdateDto dto)
        {
            try
            {
                var result = await _permissionRepository.UpdateAsync(id, dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [SwaggerOperation("List permissions for a user.")]
        [HttpGet("ListUserPermissions/{userId}")]
        public async Task<IActionResult> ListUserPermissionsAsync(int userId)
        {
            try
            {
                var result = await _permissionRepository.ListUserPermissionsAsync(userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    
    }
}
