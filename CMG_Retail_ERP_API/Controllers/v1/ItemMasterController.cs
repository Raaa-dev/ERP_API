using System.Net;
using CMG_Retail_ERP_API.Attributes;
using CMG_Retail_ERP_Service.Enums;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;

using CMG_Retail_ERP_Service.Repositories.CreditTerm;
using CMG_Retail_ERP_Service.Repositories.CreditTerm.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemMaster;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.StockAvailability.Dto;
using CMG_Retail_ERP_Service.Repositories.Tax.Dto;
using CMG_Retail_ERP_Service.Services.POS;
using CMG_Retail_ERP_Service.Services.POS.Dto;
using CMG_Retail_ERP_Service.Services.POS.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace CMG_Retail_ERP_API.Controllers.v1
{
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]

    [Tags("01.4.1 Master Data - Item Master - Item")]

    public class ItemMasterController : ControllerBase
    {
        private readonly IItemMasterRepository _Repository;


        public ItemMasterController(IItemMasterRepository Repository)
        {
            _Repository = Repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(string? search, [FromQuery] PaginationFilter pageFilter, [FromQuery] ItemMasterFilterDto filter)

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

        [HttpGet("GetAllItem")]
        public async Task<IActionResult> GetAllItemAsync(string? search, [FromQuery] PaginationFilter pageFilter, [FromQuery] ItemMasterFilterDto filter)

        {
            try
            {
                var validFilter = new PaginationFilter(pageFilter.PageNo, pageFilter.PageSize);
                var result = await _Repository.GetAllItemAsync(search, validFilter, filter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }


        [HttpGet("GetAllBySupplier")]
        public async Task<IActionResult> GetAllBySupplierAsync(string? search, [FromQuery] PaginationFilter pageFilter, [FromQuery] ItemMasterFilterDto filter)

        {
            try
            {
                var validFilter = new PaginationFilter(pageFilter.PageNo, pageFilter.PageSize);
                var result = await _Repository.GetAllBySupplierAsync(search, validFilter, filter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpGet("GetAllByDivision")]
        public async Task<IActionResult> GetAllByDivisionAsync(string? search, [FromQuery] PaginationFilter pageFilter, [FromQuery] ItemMasterFilterDto filter)

        {
            try
            {
                var validFilter = new PaginationFilter(pageFilter.PageNo, pageFilter.PageSize);
                var result = await _Repository.GetAllByDivisionAsync(search, validFilter, filter);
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

       

        [HttpPost("Create")]

        #region POS Sync Block using POS sync attribute
        // if the sync process need to send the payload, use POSSyncWithPayload attribute which require a mapper type which created to map between response payload of this endpoint to a payload of POS request
        // all mappers to use with pos sync must extend from POSSyncMapper<TIn,T>, TIn is a reponse payload of the endpoint, T is a payload of POS request
        // if the sync process dosn't need the payload, use POSSync Attribute
        // both attributes requires one parameter to tell wich sync action or operation is going to be performed
        //[POSSyncWithPayload<POSItemSyncRequestMapper>(POSSyncActions.CreateItem)]
        #endregion

        public async Task<IActionResult> CreateAsync([FromBody] ItemMasterWriteDto dto)
        {
            try
            {
                var result = await _Repository.CreateAsync(dto);


                #region POS Sync Block Helper
                // if item must be synced with the specific stores, stores have to be injected to http context items if using pos sync attribute
                // if stores aren't injected, it will be synced to all available stores which set in settings config
                // the way to get the stores below just be temporary as a sample, it need to be update how to get those stores
                string[] stores = result.ItemStoreMaps?.Select(s => s.Store.StoreCode.ToString()).ToArray() ?? [];
                if (HttpContext.Items.ContainsKey("tenants")) HttpContext.Items["tenants"] = stores;
                else HttpContext.Items.Add("tenants", stores);
                #endregion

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

        [HttpPut("PosSyncStatus")]
        public async Task<IActionResult> PosSyncStatusAsync([FromQuery] string storeCode, [FromBody] string[] itemCodes, CancellationToken token = default)
        {
            try
            {
                var res = await _Repository.PosSyncStatusAsync(storeCode, itemCodes, token);
                return Ok(res);
            }
            catch (Exception)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, "An unexpected error occurred during sync status.");
            }
        }


        [HttpPut("Update/{id}")]

        #region POS Sync Block using POS sync attribute
        // if the sync process need to send the payload, use POSSyncWithPayload attribute which require a mapper type which created to map between response payload of this endpoint to a payload of POS request
        // all mappers to use with pos sync must extend from POSSyncMapper<TIn,T>, TIn is a reponse payload of the endpoint, T is a payload of POS request
        // if the sync process dosn't need the payload, use POSSync Attribute
        // both attributes requires one parameter to tell wich sync action or operation is going to be performed
        //[POSSyncWithPayload<POSItemSyncRequestMapper>(POSSyncActions.UpdateItem)]
        #endregion

        public async Task<IActionResult> UpdateAsync(int id, [FromBody] ItemMasterUpdateDto dto)
        {
            try
            {
                var result = await _Repository.UpdateAsync(id, dto);
                // Successful creation usually returns 201 Created or 200 OK/201 Created

                #region POS Sync Block Helper
                // if item must be synced with the specific stores, stores have to be injected to http context items if using pos sync attribute
                // if stores aren't injected, it will be synced to all available stores which set in settings config
                // the way to get the stores below just be temporary as a sample, it need to be update how to get those stores
                string[] stores = result.ItemStoreMaps?.Select(s => s.Store.StoreCode.ToString()).ToArray() ?? [];
                if (HttpContext.Items.ContainsKey("tenants")) HttpContext.Items["tenants"] = stores;
                else HttpContext.Items.Add("tenants", stores);
                #endregion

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


        [HttpPost("CreateItemImage")]
        public async Task<IActionResult> CreateItemImageAsync([FromForm] ItemImageWriteDto dto)
        {
            try
            {
                var result = await _Repository.CreateItemImageAsync(dto);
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

        [HttpGet("GetAllItemImage")]
        public async Task<IActionResult> GetAllItemImageAsync(string? search, [FromQuery] PaginationFilter pageFilter, [FromQuery] ItemImageFilterDto filter)

        {
            try
            {
                var validFilter = new PaginationFilter(pageFilter.PageNo, pageFilter.PageSize);
                var result = await _Repository.GetAllItemImageAsync(search, validFilter, filter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpDelete("DeleteItemImage")]
        [SwaggerOperation(Summary = "Delete a item image by ID.")]
        public async Task<IActionResult> DeleteItemImageAsync([FromBody] List<int> itemImageId)
        {
            try
            {
                var result = await _Repository.DeleteItemImageAsync(itemImageId);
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

        [HttpPut("UpdateStatus")]
        public async Task<IActionResult> UpdateStatusAsync([FromBody] ItemStatusUpdateDto dto)
        {


            try
            {
                var result = await _Repository.UpdateStatusAsync(dto);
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


        [HttpGet("GetInventoryStockBalance")]
        public async Task<IActionResult> GetInventoryStockBalance(
            [FromQuery] int itemId,
            [FromQuery] string batchNumber)

        {
            try
            {
                var result = await _Repository.GetInventoryStockBalance(itemId, batchNumber);
                return Ok(result);
            }
            // 1. Catch your specific exception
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
                return StatusCode((int)HttpStatusCode.InternalServerError, "An unexpected error occurred during creation.");
            }


        }


        [HttpGet("InventoryBatchGetAll")]
        public async Task<IActionResult> InventoryBatchGetAllAsync(string? search, [FromQuery] PaginationFilter pageFilter, [FromQuery] InventoryBatchFilterDto filter)

        {
            try
            {
                var validFilter = new PaginationFilter(pageFilter.PageNo, pageFilter.PageSize);
                var result = await _Repository.GetAllInventoryBatchAsync(search, validFilter, filter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }




    }
}
