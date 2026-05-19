using System;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace CMG_Retail_ERP_Service.Middlewares
{
    public class ApiSecurityMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ApiSecuritySettings _settings;

        public ApiSecurityMiddleware(RequestDelegate next, IOptions<ApiSecuritySettings> settings)
        {
            _next = next;
            _settings = settings.Value;
        }

        public async Task Invoke(HttpContext context)
        {
            var path = context.Request.Path.Value ?? "";

            // 1️⃣ Skip Swagger, SignalR, and health checks
            if (path.StartsWith("/swagger") ||
                path.StartsWith("/hubs") ||
                path.Equals("/health") ||
                path.Equals("/favicon.ico"))
            {
                await _next(context);
                return;
            }

            // 2️⃣ Skip OPTIONS requests (CORS preflight)
            if (context.Request.Method == HttpMethods.Options)
            {
                await _next(context);
                return;
            }

            // 3️⃣ IP Block List Check
            if (_settings.IpBlockList != null && _settings.IpBlockList.Count > 0)
            {
                var clientIp = context.Connection.RemoteIpAddress?.ToString();

                if (!string.IsNullOrEmpty(clientIp) &&
                    _settings.IpBlockList.Contains(clientIp))
                {
                    await WriteJsonError(context, 403, "IP is blocked");
                    return;
                }
            }

            // 4️⃣ IP Allow List Check
            if (_settings.IpAllowList != null && _settings.IpAllowList.Count > 0)
            {
                var clientIp = context.Connection.RemoteIpAddress?.ToString();

                // Allow wildcard: 172.17.6.*
                bool allowed = _settings.IpAllowList.Any(allowedPattern =>
                {
                    if (allowedPattern.EndsWith(".*"))
                    {
                        var prefix = allowedPattern.Replace(".*", "");
                        return clientIp?.StartsWith(prefix) ?? false;
                    }
                    return clientIp == allowedPattern;
                });

                if (!allowed)
                {
                    await WriteJsonError(context, 403, "IP not allowed");
                    return;
                }
            }

            // 5️⃣ User-Agent Validation
            if (_settings.EnableUserAgentValidation)
            {
                var agent = context.Request.Headers["User-Agent"].ToString();

                if (!string.IsNullOrEmpty(agent))
                {
                    bool match = _settings.RequiredUserAgents
                        .Any(ua => agent.Contains(ua, StringComparison.OrdinalIgnoreCase));

                    if (!match)
                    {
                        await WriteJsonError(context, 403, "User-Agent not allowed");
                        return;
                    }
                }
            }

            // Continue to next middleware
            await _next(context);
        }

        private async Task WriteJsonError(HttpContext context, int statusCode, string message)
        {
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            var payload = JsonSerializer.Serialize(new
            {
                success = false,
                status = statusCode,
                message
            });

            await context.Response.WriteAsync(payload);
        }
    }
}
