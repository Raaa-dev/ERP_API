using System.Net;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Brand;
using CMG_Retail_ERP_Service.Repositories.Brand.Dto;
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

    [Tags("01.1.6 Master Data - General - Country")]

    public class CountryController : ControllerBase
    {
        private readonly ICountryRepository _countryRepository;

        public CountryController(ICountryRepository countryRepository)
        {
            _countryRepository = countryRepository;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllAsync(string? search, [FromQuery] PaginationFilter pageFilter, [FromQuery] CountryFilterDto filter)
        {
            try
            {
                var validFilter = new PaginationFilter(pageFilter.PageNo, pageFilter.PageSize);
                var result = await _countryRepository.GetAllAsync(search, validFilter, filter);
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
                var result = await _countryRepository.GetByIdAsync(id);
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
        public async Task<IActionResult> CreateAsync([FromBody] CountryWriteDto dto)
        {
            try
            {
                var result = await _countryRepository.CreateAsync(dto);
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
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] CountryUpdateDto dto)
        {
            try
            {
                var result = await _countryRepository.UpdateAsync(id,dto);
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
