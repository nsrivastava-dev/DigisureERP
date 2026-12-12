using SalesService = DigisureERP.Application.Services.Sales.Master;
using ActivitySalesService = DigisureERP.Application.Services.Sales.Activities;
using Microsoft.Extensions.DependencyInjection;
using SalesReportService = DigisureERP.Application.Services.Reports.Sales;
using DigisureERP.Application.Services.Reports.Finance;
using DigisureERP.Application.Services.Sales.Activities;

namespace DigisureERP.Application;

public static partial class DependencyInjection
{
    static partial void AddSalesServices(IServiceCollection services)
    {
        services.AddScoped<SalesService.BankService>();
        services.AddScoped<SalesService.PartyTypeService>();
        services.AddScoped<SalesService.PartyService>();
        services.AddScoped<SalesService.ProductService>();
        services.AddScoped<SalesService.ProductAccountsService>();
        services.AddScoped<SalesService.ProductGradeService>();
        services.AddScoped<SalesService.ScrapService>();
        services.AddScoped<SalesService.StockService>();
        services.AddScoped<SalesService.ValidRoAoService>();
        // Activities
        services.AddScoped<ActivitySalesService.SaleAdviceService>();
        services.AddScoped<ActivitySalesService.SaleOrderService>();
        services.AddScoped<ActivitySalesService.SalePaymentReceiptService>();
        services.AddScoped<ActivitySalesService.SugarLoadingSlipEntryService>();
        services.AddScoped<ActivitySalesService.SaleAdviceApprovalService>();
        services.AddScoped<ActivitySalesService.SaleOrderApprovalService>();
        services.AddScoped<SalesReportService.SalesReportService>();
    }
}