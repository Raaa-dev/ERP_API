using System.Net;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Repositories.Authentication;
using CMG_Retail_ERP_Service.Repositories.Authentication.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemCategory.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMG_Retail_ERP_API.Controllers.v1
{
    [Route("api/v{version:apiVersion}")]
    [ApiController]
    [ApiVersion("1.0")]

    [Tags("20.3 User Management - Login")]

    public class LoginController : ControllerBase
    {
        private readonly IAuthRepository _authRepository;

        public LoginController(IAuthRepository authRepository)
        {
            _authRepository = authRepository;
        }


        [Authorize]
        [HttpPost("Logout")]
        public IActionResult Logout()
        {

            try
            {
                Response.Cookies.Delete("jwt");

                return Ok(new { message = "Logout successful" });
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        [AllowAnonymous]
        [HttpPost("Login/Identity")]
        public async Task<IActionResult> LoginIdentity([FromBody] LoginIdentityDto dto)
        {
            var result = await _authRepository.LoginIdentity(dto);

            if (result.Success)
            {
                return Ok(result); // Returns 200 OK
            }

            // 🚨 CHECK THE STATUS CODE FROM THE SERVICE DTO:
            if (result.StatusCode == HttpStatusCode.BadRequest)
            {
                return BadRequest(result); // Returns 400 Bad Request
            }
            else if (result.StatusCode == HttpStatusCode.Unauthorized)
            {
                return Unauthorized(result); // Returns 401 Unauthorized (for inactive user)
            }

            // Fallback for general failure
            return StatusCode((int)result.StatusCode, result);



        }

        [AllowAnonymous]
        [HttpPost("Login/System")]
        public async Task<IActionResult> LoginSystem([FromBody] LoginDto dto)
        {
            var result = await _authRepository.LoginSystem(dto);

            if (!result.Success)
            {
                return Unauthorized(new { message = result.Message });
            }
            else
            { return Ok(result); }



        }

        [Authorize]
        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPasswordAsync([FromBody] ResetPasswordDto dto)
        {
            try
            {
                var result = await _authRepository.ResetPasswordAsync(dto);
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

        [AllowAnonymous]
        [HttpPost("Login")] // The single endpoint the frontend will call
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            // 🚨 Assumes you have implemented the consolidated Login method in AuthRepository.
            var result = await _authRepository.Login(dto);

            if (result.Success)
            {
                // Successful login (either Identity or System validated the user)
                return Ok(result); // Returns 200 OK with token and user data
            }

            // Handle all failure types from the unified repository logic
            // The repository should return an appropriate StatusCode on failure.
            // If StatusCode is not set, default to Unauthorized (401) or Bad Request (400)

            // This handles explicit status codes set in the repository (e.g., 400, 401)
            if (result.StatusCode != 0 && result.StatusCode != HttpStatusCode.OK)
            {
                return StatusCode((int)result.StatusCode, new { message = result.Message });
            }

            // Default failure response for invalid credentials
            return Unauthorized(new { message = result.Message ?? "Invalid credentials." });
        }

    }
}
