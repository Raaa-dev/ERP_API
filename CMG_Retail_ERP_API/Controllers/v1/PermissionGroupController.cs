using System.Security.Cryptography;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.PermissionGroup;
using CMG_Retail_ERP_Service.Repositories.PermissionGroup.Dto;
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

    [Tags("20.4 User Management - Permission Groups")]

    public class PermissionGroupController : ControllerBase
    {
        private readonly IPermissionGroupRepository _permissionGroupRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public PermissionGroupController(IPermissionGroupRepository permissionGroupRepository, IHttpContextAccessor httpContextAccessor)
        {
            _permissionGroupRepository = permissionGroupRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpGet]
        [SwaggerOperation("Get a list of PermissionGroup.")]
        public async Task<IActionResult> GetAllAsync(string? search, [FromQuery] PaginationFilter pageFilter, [FromQuery] PermissionGroupFilterDto Filter)
        {
            try
            {
                var validFilter = new PaginationFilter(pageFilter.PageNo, pageFilter.PageSize);
                var result = await _permissionGroupRepository.GetAllAsync(search, validFilter, Filter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }


        [HttpGet("GetById/{id}")]
        [SwaggerOperation(Summary = "Get by permissionGroup id.")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            try
            {
                var result = await _permissionGroupRepository.GetByIdAsync(id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpPost("Create")]
        [SwaggerOperation(Summary = "Create a new PermissionGroup.")]
        public async Task<IActionResult> CreateAsync([FromBody] PermissionGroupWriteDto dto)
        {
            try
            {
                var result = await _permissionGroupRepository.CreateAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpPut("Update/{id}")]
        //[SwaggerOperation(Summary = "Accept the User by id.")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] PermissionGroupUpdateDto dto)
        {
            try
            {
                var result = await _permissionGroupRepository.UpdateAsync(id, dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

    }

}
