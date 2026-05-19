using System.Net;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Company;
using CMG_Retail_ERP_Service.Repositories.Company.Dto;
using CMG_Retail_ERP_Service.Repositories.Country;
using CMG_Retail_ERP_Service.Repositories.Country.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMG_Retail_ERP_API.Controllers.v1
{
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]

    [Tags("01.1.1 Master Data - General - Company")]

    public class CompanyController : ControllerBase
    {
        private readonly ICompanyRepository _companyRepository;

        public CompanyController(ICompanyRepository companyRepository)
        {
            _companyRepository = companyRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(string? search, [FromQuery] PaginationFilter pageFilter, [FromQuery] CompanyFilterDto filter)
        {
            try
            {
                var validFilter = new PaginationFilter(pageFilter.PageNo, pageFilter.PageSize);
                var result = await _companyRepository.GetAllAsync(search, validFilter, filter);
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
                var result = await _companyRepository.GetByIdAsync(id);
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
                return BadRequest(ex);
            }
        }
        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] CompanyWriteDto dto)
        {
            try
            {
                var result = await _companyRepository.CreateAsync(dto);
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
                return StatusCode((int)HttpStatusCode.InternalServerError, $"An unexpected error occurred during creation. {ex.Message}");
            }
        }
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] CompanyUpdateDto dto)
        {
            try
            {
                var result = await _companyRepository.UpdateAsync(id, dto);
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
                return StatusCode((int)HttpStatusCode.InternalServerError, $"An unexpected error occurred during creation. {ex.Message}");
            }
        }
    }

}
