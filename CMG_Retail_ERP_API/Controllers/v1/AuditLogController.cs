using System.Net;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.AuditLog;
using CMG_Retail_ERP_Service.Repositories.AuditLog.Dto;
using CMG_Retail_ERP_Service.Repositories.Brand;
using CMG_Retail_ERP_Service.Repositories.Brand.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemSegment;
using CMG_Retail_ERP_Service.Repositories.ItemSegment.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemSubCategory;
using CMG_Retail_ERP_Service.Repositories.ItemSubCategory.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMG_Retail_ERP_API.Controllers.v1
{
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]

    [Tags("30.1 Other - Audit Log")]

    public class AuditLogController : ControllerBase
    {
        private readonly IAuditLogRepository _Repository;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public AuditLogController(IAuditLogRepository Repository, IHttpContextAccessor httpContextAccessor)
        {

            _Repository = Repository;
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(string? search, [FromQuery] PaginationFilter pageFilter, [FromQuery] AuditLogFilterDto filter)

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
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }




    }
}
