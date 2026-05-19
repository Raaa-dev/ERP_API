using System.Net;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Repositories.Sales;
using CMG_Retail_ERP_Service.Repositories.Sales.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMG_Retail_ERP_API.Controllers.v1;

[Authorize]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
[Tags("07.1.1 Sales - General - Stock")]
public class SalesController(ISalesRepository repo) : ControllerBase
{
    private readonly ISalesRepository _repo = repo;
    [HttpGet("CheckStock")]
    [ProducesResponseType<ItemStockDto[]>(StatusCodes.Status200OK)]
    public async Task<IActionResult> CheckStockAsync(string barcode, string storeCode, CancellationToken token = default)
    {
        try
        {
            var result = await _repo.CheckStockAsync(barcode, storeCode, token);
            return Ok(result);
        }
        catch (CustomException e)
        {
            return StatusCode((int)e.StatusCode, new
            {
                message = e.Message,
                errors = e.ErrorMessages // Include detailed messages if available
            });
        }
        catch (Exception e)
        {
            return StatusCode((int)HttpStatusCode.InternalServerError, "An unexpected error occurred during creation.");
        }
    }
    [HttpPost("SaveInvoices")]
    [ProducesResponseType<SaveInvoicesDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> SaveInvoicesAsync([FromBody]SaveInvoiceRequestDto[] invoices, CancellationToken token = default)
    {
        try
        {
            var result = await _repo.SaveInvoices(invoices, token);
            return Ok(result);
        }
        catch (CustomException e)
        {
            return StatusCode((int)e.StatusCode, new
            {
                message = e.Message,
                errors = e.ErrorMessages // Include detailed messages if available
            });
        }
        catch (Exception e)
        {
            return StatusCode((int)HttpStatusCode.InternalServerError, "An unexpected error occurred during creation.");
        }
    }
}
