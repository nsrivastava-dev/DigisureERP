using DigisureERP.Application.Services.Reports.Material;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace DigisureERP.Application;

public static partial class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(DependencyInjection).Assembly);
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        AddGeneralServices(services);
        AddFinanceServices(services);
        AddGateServices(services);
        AddHRMSServices(services);
        AddMaterialServices(services);
        AddSalesServices(services);
 
        return services;
    }

    static partial void AddGeneralServices(IServiceCollection services);
    static partial void AddFinanceServices(IServiceCollection services);
    static partial void AddGateServices(IServiceCollection services);
    static partial void AddHRMSServices(IServiceCollection services);
    static partial void AddMaterialServices(IServiceCollection services);
    static partial void AddSalesServices(IServiceCollection services);


}