using System.Net;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Authentication.Dto;
using CMG_Retail_ERP_Service.Repositories.User;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.UserDevice;
using CMG_Retail_ERP_Service.Repositories.UserDevice.Dto;
using CMG_Retail_ERP_Service.Repositories.UserPermission;
using CMG_Retail_ERP_Service.Repositories.UserPermission.Dto;
using CMG_Retail_ERP_Service.Repositories.UserRole;
using CMG_Retail_ERP_Service.Repositories.UserRole.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace CMG_Retail_ERP_API.Controllers.v1
{
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]

    [Tags("20.1 User Management - Users")]


    public class UserController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserRepository _userRepository;
        private readonly IUserDeviceRepository _userDeviceRepository;
        private readonly IUserPermissionRepository _userPermissionRepository;
        private readonly IUserRoleRepository _userRoleRepository;

        public UserController(IUserRepository userRepository, IUserDeviceRepository userDeviceRepository, IUserPermissionRepository userPermissionRepository, IUserRoleRepository userRoleRepository, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _userRepository = userRepository;
            _userDeviceRepository = userDeviceRepository;
            _userPermissionRepository = userPermissionRepository;
            _userRoleRepository = userRoleRepository;
        }

        [HttpGet]
        [SwaggerOperation("Get a list of users.")]
        public async Task<IActionResult> GetAllAsync(string? search, [FromQuery] PaginationFilter pageFilter, [FromQuery] UserFilterDto userFilter)
        {
            try
            {
                var validFilter = new PaginationFilter(pageFilter.PageNo, pageFilter.PageSize);
                var result = await _userRepository.GetAllAsync(search, validFilter, userFilter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet("UserDeviceLog")]
        [SwaggerOperation("Get a list of user device logs.")]
        public async Task<IActionResult> GetAllUserDeviceLogAsync(string? search, [FromQuery] PaginationFilter pageFilter, [FromQuery] UserDeviceLogFilterDto userFilter)
        {
            try
            {
                var validFilter = new PaginationFilter(pageFilter.PageNo, pageFilter.PageSize);
                var result = await _userRepository.GetAllUserDeviceLogAsync(search, validFilter, userFilter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [HttpGet("GetById/{id}")]
        [SwaggerOperation(Summary = "Get User by id.")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            try
            {
                var result = await _userRepository.GetByIdAsync(id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

       

      

        [HttpPost("Create")]
        [SwaggerOperation(Summary = "Create a new User.")]
        public async Task<IActionResult> CreateAsync([FromBody] UserWriteDto dto)
        {
            try
            {
                var result = await _userRepository.CreateAsync(dto);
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

            //try
            //{
            //    var result = await _userRepository.CreateAsync(dto);
            //    return Ok(result);
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}
        }

        [HttpPost("CreateIdentity")]
        [SwaggerOperation(Summary = "Create a new User Identity.")]
        public async Task<IActionResult> CreateIdentityAsync([FromBody] UserIdentityWriteDto dto)
        {
            try
            {
                var result = await _userRepository.CreateIdentityAsync(dto);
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

            //try
            //{
            //    var result = await _userRepository.CreateIdentityAsync(dto);
            //    return Ok(result);
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}
        }

        [HttpPut("Update/{id}")]
        //[SwaggerOperation(Summary = "Accept the User by id.")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] UserUpdateDto dto)
        {
            try
            {
                var result = await _userRepository.UpdateAsync(id, dto);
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

            //try
            //{
            //    var result = await _userRepository.UpdateAsync(id, dto);
            //    return Ok(result);
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}

        }

  


        ///******************user device*****************


        [HttpGet("UserDevice/GetById/{userId}/{deviceTokenId}")]
        public async Task<ActionResult<UserDeviceDetailDto>> GetByIdAsync(int? userId, int? deviceTokenId)
        {
            try
            {
                var userDeviceDto = await _userDeviceRepository.GetByIdAsync(userId, deviceTokenId);
                return Ok(userDeviceDto);
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }

        [HttpPost("UserDevice/Create")]
        public async Task<ActionResult<UserDeviceReadDto>> CreateAsync([FromBody] UserDeviceWriteDto dto)
        {
            try
            {
                var userDeviceDto = await _userDeviceRepository.CreateAsync(dto);
                return Ok(userDeviceDto);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost("{userId}/Signature")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadSignature(int userId, IFormFile file)
        {
            var result = await _userRepository.UploadSignatureAsync(userId, file);
            return Ok(result);
        }

        //*********************user permission*****************

        // GET: api/UserDevice/{userId}/{deviceTokenId}
        [HttpGet("UserPermision/GetById/{userId}/{permissionId}")]
        public async Task<ActionResult<UserPermissionReadDetailDto>> GetUserPermissionByIdAsync(int? userId, int? permissionId)
        {
            try
            {
                var userPermission = await _userPermissionRepository.GetByIdAsync(userId, permissionId);
                return Ok(userPermission);
            }
            catch (Exception)
            {
                throw;

            }
        }

        [HttpPost("UserPermission/Create")]
        public async Task<ActionResult<UserPermissionReadDto>> CreateAsync([FromBody] UserPermissionWriteDto dto)
        {
            try
            {
                var userPermission = await _userPermissionRepository.CreateAsync(dto);
                return Ok(userPermission);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet("UserRole/GetById/{userId}/{roleId}")]
        public async Task<ActionResult<UserRoleReadDetailDto>> GetUserRoleByIdAsync(int? userId, int? roleId)
        {
            try
            {
                var userRole = await _userRoleRepository.GetByIdAsync(userId, roleId);
                return Ok(userRole);
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }

        [HttpPost("UserRole/Create")]
        public async Task<ActionResult<UserRoleReadDto>> CreateAsync([FromBody] UserRoleWriteDto dto)
        {
            try
            {
                var userRole = await _userRoleRepository.CreateAsync(dto);
                return Ok(userRole);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        [HttpGet("DownloadUserSystemTemplate")]
        [SwaggerOperation(Summary = "Download User System Sample Template")]
        public async Task<FileResult> DownloadUserSystemSampleTemplate(DateOnly dateFrom, DateOnly dateTo)
        {
            var stream = await _userRepository.DownloadUserSystemSampleTemplate(dateFrom, dateTo);
            var fileName = $"UserSystemTemplate.xlsx";
            return File(stream, "application/octet-stream", fileName);
        }

        [HttpGet("DownloadUserIdentityTemplate")]
        [SwaggerOperation(Summary = "Download User Identity Sample Template")]
        public async Task<FileResult> DownloadUserIdentitySampleTemplate(DateOnly dateFrom, DateOnly dateTo)
        {
            var stream = await _userRepository.DownloadUserIdentitySampleTemplate(dateFrom, dateTo);
            var fileName = $"UserIdentityTemplate.xlsx";
            return File(stream, "application/octet-stream", fileName);
        }


        [HttpPost("BulkUploadUserSystem")]
        [SwaggerOperation(Summary = "Bulk Upload User Data.")]
        public async Task<IActionResult> UploadBulkUserSystemDataAsExcel(IFormFile file)
        {
            try
            {
                var result = await _userRepository.UploadBulkUserSystemDataAsExcel(file);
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

        [HttpPost("BulkUploadUserIdentity")]
        [SwaggerOperation(Summary = "Bulk Upload User Data.")]
        public async Task<IActionResult> UploadBulkUserIdentityDataAsExcel(IFormFile file)
        {
            try
            {
                var result = await _userRepository.UploadBulkUserIdentityDataAsExcel(file);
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

        [HttpPost("PendingBulkUploadUserSystem")]
        public async Task<IActionResult> PendingBulkUploadUserSystem(IFormFile file)
        {
            try
            {
                var result = await _userRepository.PendingBulkUploadUserSystem(file);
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

        [HttpPost("PendingBulkUploadUserIdentity")]
        public async Task<IActionResult> PendingBulkUploadUserIdentity(IFormFile file)
        {
            try
            {
                var result = await _userRepository.PendingBulkUploadUserIdentity(file);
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

        [HttpPost("ApproveImportLogUserSystem")]
        [SwaggerOperation(Summary = "Apple Bulk Upload User System Data.")]
        public async Task<IActionResult> ApproveImportLogUserSystem(int importLogId)
        {
            try
            {
                var result = await _userRepository.ApproveImportLogUserSystem(importLogId);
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

      


        [HttpPost("ApproveImportLogUserIdentity")]
        [SwaggerOperation(Summary = "Apple Bulk Upload User Identity Data.")]
        public async Task<IActionResult> ApproveImportLogUserIdentity(int importLogId)
        {
            try
            {
                var result = await _userRepository.ApproveImportLogUserIdentity(importLogId);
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


      



    }
}
