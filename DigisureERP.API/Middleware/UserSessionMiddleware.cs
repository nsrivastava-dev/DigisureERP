using System.Security.Claims;
using DigisureERP.Application.Interfaces;

namespace DigisureERP.API.Middleware;

/// <summary>
/// Runs after UseAuthentication(). For every authenticated request it writes
/// UserId and UserName into SQL Server SESSION_CONTEXT so audit triggers can
/// capture the caller's identity without extra parameters.
/// </summary>
public class UserSessionMiddleware
{
    private readonly RequestDelegate _next;

    public UserSessionMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context, IUnitOfWork uow)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var userId   = int.TryParse(
                context.User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid) ? uid : 0;
            var userName = context.User.FindFirstValue(ClaimTypes.Name) ?? "System";

            if (userId > 0)
                uow.SetUserContext(userId, userName);
        }

        await _next(context);
     }
}
