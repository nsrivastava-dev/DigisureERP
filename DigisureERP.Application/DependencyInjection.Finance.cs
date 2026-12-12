using DigisureERP.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using FinanceService = DigisureERP.Application.Services.Finance.Master;
using FinanceActivitiesService = DigisureERP.Application.Services.Finance.Activities;
using FinanceReportService = DigisureERP.Application.Services.Reports.Finance;
namespace DigisureERP.Application;

public static partial class DependencyInjection
{
    static partial void AddFinanceServices(IServiceCollection services)
    {
        services.AddScoped<FinanceService.CostCentreService>();
        services.AddScoped<FinanceService.MainCostHeadService>();
        services.AddScoped<FinanceService.DetailCostHeadService>();
        services.AddScoped<FinanceService.BsplHeadService>();
        services.AddScoped<FinanceService.AccountTypeService>();
        services.AddScoped<FinanceService.CostOfProductionService>();
        services.AddScoped<FinanceService.LedgerService>();
        services.AddScoped<ReportService>();
        services.AddScoped<FinanceService.AccountsService>();
        services.AddScoped<FinanceService.PartyTypeService_Finance>();
        services.AddScoped<FinanceService.TransactionTypeService_Finance>();
        services.AddScoped<FinanceService.BankService_Finance>();
        services.AddScoped<FinanceService.BsheetService>();
        services.AddScoped<FinanceService.NarrationsService>();
        services.AddScoped<FinanceService.FaBlockService>();
        services.AddScoped<FinanceService.FaLocationService>();
        services.AddScoped<FinanceService.VoucherTypeService>();
        services.AddScoped<FinanceService.TrialGroupsService>();

        services.AddScoped<FinanceActivitiesService.PartyService>();
        services.AddScoped<FinanceActivitiesService.VoucherService>();
        services.AddScoped<FinanceActivitiesService.VoucherDetailService>();
        services.AddScoped<FinanceActivitiesService.BankStatementService>();
        services.AddScoped<FinanceActivitiesService.CopAccountService>();
        services.AddScoped<FinanceActivitiesService.BankChequeService>();
        services.AddScoped<FinanceActivitiesService.TdsRegisterService>();

        services.AddScoped<FinanceActivitiesService.FixedAssetService>();
        services.AddScoped<FinanceActivitiesService.FixedAssetDetailService>();
        services.AddScoped<FinanceActivitiesService.FixedAssetSaleService>();
        services.AddScoped<FinanceActivitiesService.FixedAssetAdditionService>();


        services.AddScoped<FinanceReportService.FinanceReportService>();
        services.AddScoped<DigisureERP.Application.Services.Finance.Reports.TrialBalanceService>();
        services.AddScoped<DigisureERP.Application.Services.Finance.Reports.AccountStatementService>();
        services.AddScoped<DigisureERP.Application.Services.Finance.Reports.SubLedgerTrialBalanceService>();

        services.AddScoped<FinanceActivitiesService.VoucherEntryService>();
        services.AddScoped<FinanceActivitiesService.BankReconciliationService>();

        services.AddScoped<DigisureERP.Application.Services.Finance.Reports.CashBookService>();
        services.AddScoped<DigisureERP.Application.Services.Finance.Reports.BalanceSheetService>();
        services.AddScoped<DigisureERP.Application.Services.Finance.Reports.ProfitLossService>();
        services.AddScoped<DigisureERP.Application.Services.Finance.Reports.NotesToAccountsService>();
    }
}