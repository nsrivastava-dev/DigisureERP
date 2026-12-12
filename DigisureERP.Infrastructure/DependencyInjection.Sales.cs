using SalesInterface = DigisureERP.Application.Interfaces.Sales.Master;
using ActivitySalesInterface = DigisureERP.Application.Interfaces.Sales.Activities;
using SalesRepository = DigisureERP.Infrastructure.Repositories.Sales.Master;
using ActivitySalesRepository = DigisureERP.Infrastructure.Repositories.Sales.Activities;
using Microsoft.Extensions.DependencyInjection;
using SalesReportInterface = DigisureERP.Application.Interfaces.Reports.Sales;
using SalesReportsRepository = DigisureERP.Infrastructure.Repositories.Reports.Sales;
using DigisureERP.Application.Interfaces.Sales.Activities;
using DigisureERP.Application.Services.Sales.Activities;
using DigisureERP.Infrastructure.Repositories.Sales.Activities;
namespace DigisureERP.Infrastructure;

public static partial class DependencyInjection
{
    static partial void AddSalesServices(IServiceCollection services)
    {
        services.AddScoped<
            SalesInterface.IBankRepository,
            SalesRepository.BankRepository>();

        services.AddScoped<
            SalesInterface.IPartyTypeRepository,
            SalesRepository.PartyTypeRepository>();
        services.AddScoped<SalesInterface.IPartyRepository, SalesRepository.PartyRepository>();
        services.AddScoped<SalesInterface.IProductRepository, SalesRepository.ProductRepository>();
        services.AddScoped<SalesInterface.IProductAccountsRepository, SalesRepository.ProductAccountsRepository>();
        services.AddScoped<SalesInterface.IProductGradeRepository, SalesRepository.ProductGradeRepository>();
        services.AddScoped<SalesInterface.IScrapRepository, SalesRepository.ScrapRepository>();
        services.AddScoped<SalesInterface.IStockRepository, SalesRepository.StockRepository>();
        services.AddScoped<SalesInterface.IValidRoAoRepository, SalesRepository.ValidRoAoRepository>();
        // Activities
        services.AddScoped<ActivitySalesInterface.ISaleAdviceRepository, ActivitySalesRepository.SaleAdviceRepository>();
        services.AddScoped<ActivitySalesInterface.ISaleOrderRepository, ActivitySalesRepository.SaleOrderRepository>();
        services.AddScoped<ActivitySalesInterface.ISalePaymentReceiptRepository, ActivitySalesRepository.SalePaymentReceiptRepository>();
        services.AddScoped<ActivitySalesInterface.ISugarLoadingSlipEntryRepository, ActivitySalesRepository.SugarLoadingSlipEntryRepository>();
        services.AddScoped<ActivitySalesInterface.ISaleAdviceApprovalRepository, ActivitySalesRepository.SaleAdviceApprovalRepository>();
        services.AddScoped<SalesReportInterface.ISalesReportRepository, SalesReportsRepository.SalesReportRepository>();
        services.AddScoped<ISaleOrderApprovalRepository, SaleOrderApprovalRepository>();


    }
}