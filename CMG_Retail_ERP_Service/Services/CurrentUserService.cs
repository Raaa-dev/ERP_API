using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace CMG_Retail_ERP_Service.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        // Helper property to safely access the ClaimsPrincipal
        private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

        // FIX: Check for "sub" first, as it contains the required User ID ("90019217").
        // We leave the old check as a fallback just in case.
        public string? UserId =>
            User?.FindFirstValue("sub") ?? // Check for OIDC standard 'sub' (User ID)
            User?.FindFirstValue(ClaimTypes.NameIdentifier); // Fallback to the .NET constant

        // UserName maps to the "name" schema URI
        public string? UserName =>
            User?.FindFirstValue(ClaimTypes.Name); // Maps to "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"

        // NOTE: The "DisplayName" and "MobilePhone" claims are MISSING from your provided token.
        // These properties will return null.

        public string? DisplayName =>
            User?.FindFirstValue("DisplayName");

        public string? MobilePhone =>
            User?.FindFirstValue(ClaimTypes.MobilePhone);
    }
}