using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.User;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using CMG_Retail_ERP_Service.Repositories.Role.Dto;
using CMG_Retail_ERP_Service.Repositories.Role;
using CMG_Retail_ERP_Service.Repositories.RolePermission;
using CMG_Retail_ERP_Service.Repositories.RolePermission.Dto;
using Microsoft.AspNetCore.Authorization;
using CMG_Retail_ERP_Service.Exceptions;
using System.Net;

namespace CMG_Retail_ERP_API.Controllers.v1
{
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]

    [Tags("20.6 User Management - Roles")]

    public class RoleController : ControllerBase
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IRolePermissionRepository _rolePermissionRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public RoleController(IRoleRepository roleRepository, IRolePermissionRepository rolePermissionRepository, IHttpContextAccessor httpContextAccessor)
        {
 
            _roleRepository = roleRepository;
            _rolePermissionRepository = rolePermissionRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpGet]
        [SwaggerOperation("Get a list of roles.")]
        public async Task<IActionResult> GetAllAsync(string? search, [FromQuery] PaginationFilter pageFilter, [FromQuery] RoleFilterDto roleFilter)

        {
            try
            {
                var validFilter = new PaginationFilter(pageFilter.PageNo, pageFilter.PageSize);
                var result = await _roleRepository.GetAllAsync(search, validFilter, roleFilter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }


        [HttpGet("GetById/{id}")]
        [SwaggerOperation(Summary = "Get Role by id.")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            try
            {
                var result = await _roleRepository.GetByIdAsync(id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpPost("Create")]
        [SwaggerOperation(Summary = "Create a new Role.")]
        public async Task<IActionResult> CreateAsync([FromBody] RoleWriteDto dto)
        {
            try
            {
                var result = await _roleRepository.CreateAsync(dto);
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

        [HttpPost("AssignUserMultiRole")]
        [SwaggerOperation("Assign user multi role.")]
        public async Task<IActionResult> AssignUserMultiRoleAsync([FromBody] UserRoleWriteMultiDto dto)
        {
            try
            {
                var result = await _roleRepository.AssignUserMultiRoleAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPut("Update/{id}")]
        //[SwaggerOperation(Summary = "Accept the User by id.")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] RoleUpdateDto dto)
        {
            

            try
            {
                var result = await _roleRepository.UpdateAsync(id, dto);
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

        [HttpGet("ListUserRole/{userId}")]
        [SwaggerOperation("list role for user.")]
        public async Task<IActionResult> ListUserRoleAsync(int userId)
        {
            try
            {
                var result = await _roleRepository.ListUserRoleAsync(userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


       


        [HttpGet("ListRolePermission/{roleId}")]
        [SwaggerOperation("list role permission.")]
        public async Task<IActionResult> ListRolePermissionAsync(int roleId)
        {
            try
            {
                var result = await _rolePermissionRepository.ListRolePermissionAsync(roleId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost("AssignRoleMultiPermission")]
        [SwaggerOperation("Assign role multi permission.")]
        public async Task<IActionResult> AssignRoleMultiPermissionAsync([FromBody] RolePermissionWriteMultiDto dto)
        {
            try
            {
                var result = await _rolePermissionRepository.AssignRoleMultiPermissionAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
