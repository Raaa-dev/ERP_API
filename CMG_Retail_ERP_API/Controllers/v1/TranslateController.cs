using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.ApprovalLog;

using CMG_Retail_ERP_Service.Repositories.Translate.Dto;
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

    [Tags("30.6 Other - Translate")]

    public class TranslateController : ControllerBase
    {
        private readonly ITranslateRepository _translatelLogRepository;

        public TranslateController(ITranslateRepository translatelLogRepository)
        {
            _translatelLogRepository = translatelLogRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(string? search, [FromQuery] PaginationFilter pageFilter)
        {
            try
            {
                var validFilter = new PaginationFilter(pageFilter.PageNo, pageFilter.PageSize);
                var result = await _translatelLogRepository.GetAllAsync(search, validFilter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet("GetById/{id}")]

        public async Task<IActionResult> GetByIdAsync(int id)
        {
            try
            {
                var result = await _translatelLogRepository.GetByIdAsync(id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost("Create")]
        [SwaggerOperation(Summary = "Create a new Tranlate .")]

        public async Task<IActionResult> CreateAsync([FromBody] TranslateWriteDto dto)
        {
            try
            {
                var result = await _translatelLogRepository.CreateAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    
       


    }
}
