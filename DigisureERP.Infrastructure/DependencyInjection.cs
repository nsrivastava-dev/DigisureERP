using DigisureERP.Application.Interfaces.MATERIAL.Activity;
using DigisureERP.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DigisureERP.Infrastructure;

public static partial class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        AddGeneralServices(services);
        AddFinanceServices(services);
        AddGateServices(services);
        AddHRMSServices(services);
        AddMaterialServices(services);
        AddSalesServices(services);

        // Register HttpClient
        services.AddHttpClient();

        // Register one shared instance for direct SMTP and background processing
        services.AddSingleton<EmailBackgroundService>();

        services.AddHostedService(sp =>
            sp.GetRequiredService<EmailBackgroundService>());

        services.AddScoped<IEnquiryPdfService, EnquiryPdfService>();

        return services;
    }

    static partial void AddGeneralServices(IServiceCollection services);
    static partial void AddFinanceServices(IServiceCollection services);
    static partial void AddGateServices(IServiceCollection services);
    static partial void AddHRMSServices(IServiceCollection services);
    static partial void AddMaterialServices(IServiceCollection services);
    static partial void AddSalesServices(IServiceCollection services);
}