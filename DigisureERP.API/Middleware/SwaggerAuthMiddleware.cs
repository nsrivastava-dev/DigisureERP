namespace DigisureERP.API.Middleware
{
    public class SwaggerAuthMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<SwaggerAuthMiddleware> _logger;

        public SwaggerAuthMiddleware(RequestDelegate next, ILogger<SwaggerAuthMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Protect both Swagger UI and Swagger JSON
            if (context.Request.Path.StartsWithSegments("/swagger", StringComparison.OrdinalIgnoreCase))
            {
                // Allow only if authenticated via session
                if (context.Session.GetString("SwaggerAuthenticated") == "true")
                {
                    await _next(context);
                    return;
                }

                // Block access to Swagger JSON and UI if not authenticated
                if (context.Request.Path.StartsWithSegments("/swagger/v1/swagger.json", StringComparison.OrdinalIgnoreCase))
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsync("Unauthorized");
                    return;
                }

                // Redirect UI to login
                context.Response.Redirect("/swagger-auth");
                return;
            }

            await _next(context);
        }
    }

}
