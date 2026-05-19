using System.Net;
using ClosedXML.Excel;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.CustomerSpecialPrice;
using CMG_Retail_ERP_Service.Repositories.CustomerSpecialPrice.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMG_Retail_ERP_API.Controllers.v1
{
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]
    [Tags("02.3 WholeSale - Customer Special Price")]
    public class CustomerSpecialPriceController : ControllerBase
    {
        private readonly ICustomerSpecialPriceRepository _repository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CustomerSpecialPriceController(
            ICustomerSpecialPriceRepository repository,
            IHttpContextAccessor httpContextAccessor)
        {
            _repository = repository;
            _httpContextAccessor = httpContextAccessor;
        }

        // --------------------------------------------------
        // LIST
        // --------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            string? search,
            [FromQuery] PaginationFilter pageFilter)
        {
            try
            {
                var validFilter = new PaginationFilter(
                    pageFilter.PageNo, pageFilter.PageSize);

                var result = await _repository.GetAllAsync(search, validFilter);
                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest();
            }
        }

        // --------------------------------------------------
        // GET BY ID
        // --------------------------------------------------
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            try
            {
                var result = await _repository.GetByIdAsync(id);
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
            catch (Exception)
            {
                return StatusCode(
                    (int)HttpStatusCode.InternalServerError,
                    "An unexpected error occurred while retrieving data.");
            }
        }

        // --------------------------------------------------
        // CREATE
        // --------------------------------------------------
        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync(
            [FromBody] CustomerSpecialPriceWriteDto dto)
        {
            try
            {
                var result = await _repository.CreateAsync(dto);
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
            catch (Exception)
            {
                return StatusCode(
                    (int)HttpStatusCode.InternalServerError,
                    "An unexpected error occurred during creation.");
            }
        }

        // --------------------------------------------------
        // UPDATE
        // --------------------------------------------------
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateAsync(
            int id,
            [FromBody] CustomerSpecialPriceUpdateDto dto)
        {
            try
            {
                var result = await _repository.UpdateAsync(id, dto);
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
            catch (Exception)
            {
                return StatusCode(
                    (int)HttpStatusCode.InternalServerError,
                    "An unexpected error occurred during update.");
            }
        }
        
        
        [HttpPut("UpdateStatusBatch")]
        public async Task<IActionResult> UpdateStatusBatch(
            [FromBody] CustomerSpecialPriceUpdateStatusBatchDto dto)
        {   
            try
            {
                await _repository.UpdateStatusByBatch(dto);
                return NoContent(); // 204
            }
            catch (CustomException ex)
            {
                return StatusCode((int)ex.StatusCode, new
                {
                    message = ex.Message,
                    errors = ex.ErrorMessages
                });
            }
            catch (Exception)
            {
                return StatusCode(
                    (int)HttpStatusCode.InternalServerError,
                    "An unexpected error occurred during update.");
            }
        }


        [HttpGet("ImportCustomerSpecialPrice")]
        public async Task<IActionResult> GetAllImportCustomerSpecialPriceAsync(
           string? search,
           [FromQuery] PaginationFilter pageFilter)
        {
            try
            {
                var validFilter = new PaginationFilter(
                    pageFilter.PageNo, pageFilter.PageSize);

                var result = await _repository.GetAllImportCustomerSpecialPriceAsync(search, validFilter);
                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest();
            }
        }


        [HttpPost("importCustomerSpecialPrice")]
        public async Task<IActionResult> ImportCustomerSpecialPrice([FromForm] CustomerSpecialPriceWriteDto request)
        {
            // 1. Validation: Ensure we have the "Master" data
            if (string.IsNullOrEmpty(request.RuleDescription) || request.CustomerId == 0)
            {
                return BadRequest("Missing required Master information (Description or Customer).");
            }

            // 2. Choice Path A: File Upload (Excel)
            if (request.Files != null && request.Files.Count > 0)
            {
                // Get the actual file from the IFormCollection
                var file = request.Files[0]; 
        
                if (!file.FileName.EndsWith(".xlsx"))
                    return BadRequest("Please upload a valid Excel (.xlsx) file.");

                // Call a helper method to turn Excel rows into your Detail DTOs
                var excelItems = ProcessExcelFile(file);
                 request.Items.AddRange(excelItems);
                var result = await _repository.CreateFromImportAsync(request, file.FileName);

            }
            
            if (!request.Items.Any())
            {
                return BadRequest("No items found to process (File was empty and no manual items provided).");
            }

          


            // 4. Pass the final list to your existing Logic/Repository
            // await _service.SaveSpecialPrices(request);

            return Ok(new { message = $"Successfully processed {request.Items.Count} items." });
        }
        
        
        private List<CustomerSpecialPriceDetailWriteDto> ProcessExcelFile(IFormFile file)
        {
            var items = new List<CustomerSpecialPriceDetailWriteDto>();

            using (var stream = file.OpenReadStream())
            {
                using (var workbook = new XLWorkbook(stream))
                {
                    var worksheet = workbook.Worksheet(1); // Get the first sheet
                    var rows = worksheet.RangeUsed().RowsUsed().Skip(1); // Skip Header

                    foreach (var row in rows)
                    {

                        items.Add(new CustomerSpecialPriceDetailWriteDto
                        {
                            // Assuming your Excel columns are: A=SKU, B=Price, etc.
                            ItemCode = row.Cell(1).GetValue<string>(),
                            NewPrice = row.Cell(2).GetValue<decimal>(),
                            // Add other fields based on your Excel template
                        });
                    }
                }
            }
            return items;
        }


        [HttpGet("CheckCustomerSpecial/{cusId}")]
        public async Task<IActionResult> CheckCustomerSpecial(int cusId, int ItemId)
        {
            try
            {
                var result = await _repository.CheckCustomerById(cusId,ItemId);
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
            catch (Exception)
            {
                return StatusCode(
                    (int)HttpStatusCode.InternalServerError,
                    "An unexpected error occurred while retrieving data.");
            }
        }
    }
}
