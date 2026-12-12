using DigisureERP.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DigisureERP.Application;

public static partial class DependencyInjection
{
    static partial void AddGeneralServices(IServiceCollection services)
    {
        services.AddScoped<AuthService>();
        services.AddScoped<UserService>();
        services.AddScoped<RoleService>();
        services.AddScoped<PermissionService>();
        services.AddScoped<EmailTemplateService>();
        services.AddScoped<GreetingService>();
        services.AddScoped<AuditLogService>();
        services.AddScoped<EmailEventsService>();
    }
}