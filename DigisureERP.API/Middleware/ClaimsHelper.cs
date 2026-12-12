using Microsoft.AspNetCore.Hosting;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace DigisureERP.API.Middleware
{
    public static class ClaimsHelper
    {
        public static string GetEmployeeId(this ClaimsPrincipal user)
        {
            return user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                   ?? user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                   ?? string.Empty;
        }
    }

    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
                context.Response.StatusCode = 500;
                context.Response.ContentType = "application/json";

                // In Development: expose the real error for debugging
                var env = context.RequestServices.GetService<IWebHostEnvironment>();
                var message = (env?.IsDevelopment() == true)
                    ? $"Error: {ex.Message} | Inner: {ex.InnerException?.Message}"
                    : "An internal error occurred.";

                await context.Response.WriteAsJsonAsync(new { success = false, message });
            }
        }
    }
}
