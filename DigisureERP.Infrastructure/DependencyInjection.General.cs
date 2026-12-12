using DigisureERP.Application.Interfaces;
using DigisureERP.Infrastructure.Persistence;
using DigisureERP.Infrastructure.Repositories;
using DigisureERP.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DigisureERP.Infrastructure;

public static partial class DependencyInjection
{
    static partial void AddGeneralServices(IServiceCollection services)
    {
        services.AddSingleton<DbConnectionFactory>();

        services.AddScoped<DapperContext>();

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<ITokenService, JwtTokenService>();

        services.AddScoped<IEmailService, MailService>();

        services.AddScoped<IEmailTemplateRepository, EmailTemplateRepository>();

        services.AddScoped<IEmailQueueRepository, EmailQueueRepository>();

        services.AddScoped<IPasswordResetTokenRepository, PasswordResetTokenRepository>();
        services.AddScoped<IEmailEventsRepository, EmailEventsRepository>();
    }
}