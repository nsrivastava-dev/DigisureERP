using Microsoft.Extensions.DependencyInjection;
using FinanceInterface = DigisureERP.Application.Interfaces.Finance.Master;
using FinanceRepository = DigisureERP.Infrastructure.Repositories.Finance.Master;
using FinanceActivitiesInterface = DigisureERP.Application.Interfaces.Finance.Activities;
using FinanceActivitiesRepository = DigisureERP.Infrastructure.Repositories.Finance.Activities;
using FinanceReportInterface = DigisureERP.Application.Interfaces.Reports.Finance;
using FinanceReportsRepository = DigisureERP.Infrastructure.Repositories.Reports.Finance;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Infrastructure.Repositories.Finance.Activities;

namespace DigisureERP.Infrastructure;

public static partial class DependencyInjection
{
    static partial void AddFinanceServices(IServiceCollection services)
    {
        services.AddScoped<FinanceInterface.IMainCostHeadRepository, FinanceRepository.MainCostHeadRepository>();

        services.AddScoped<FinanceInterface.IDetailCostHeadRepository, FinanceRepository.DetailCostHeadRepository>();

        services.AddScoped<FinanceInterface.ICostCentreRepository, FinanceRepository.CostCentreRepository>();
        services.AddScoped<FinanceInterface.IBsplHeadRepository, FinanceRepository.BsplHeadRepository>();
        services.AddScoped<FinanceInterface.IAccountTypeRepository, FinanceRepository.AccountTypeRepository>();
        services.AddScoped<FinanceInterface.ICostOfProductionRepository, FinanceRepository.CostOfProductionRepository>();


        services.AddScoped<FinanceInterface.ILedgerRepository, FinanceRepository.LedgerRepository>();
        services.AddScoped<FinanceInterface.IAccountsRepository, FinanceRepository.AccountsRepository>();

        services.AddScoped<FinanceInterface.IPartyTypeRepository_Finance, FinanceRepository.PartyTypeRepository_Finance>();
        services.AddScoped<FinanceInterface.ITransactionTypeRepository_Finance, FinanceRepository.TransactionTypeRepository_Finance>();
        services.AddScoped<FinanceInterface.IBankRepository_Finance, FinanceRepository.BankRepository_Finance>();
        services.AddScoped<FinanceInterface.IBsheetRepository, FinanceRepository.BsheetRepository>();
        services.AddScoped<FinanceInterface.INarrationsRepository, FinanceRepository.NarrationsRepository>();
        services.AddScoped<FinanceInterface.IFaBlockRepository, FinanceRepository.FaBlockRepository>();
        services.AddScoped<FinanceInterface.IFaLocationRepository, FinanceRepository.FaLocationRepository>();
        services.AddScoped<FinanceInterface.IVoucherTypeRepository, FinanceRepository.VoucherTypeRepository>();
        services.AddScoped<FinanceInterface.ITrialGroupsRepository, FinanceRepository.TrialGroupsRepository>();

        // == Activities (Transactions) ==
        services.AddScoped<FinanceActivitiesInterface.IPartyRepository, FinanceActivitiesRepository.PartyRepository>();
        services.AddScoped<FinanceActivitiesInterface.IVoucherRepository, FinanceActivitiesRepository.VoucherRepository>();
        services.AddScoped<FinanceActivitiesInterface.IVoucherDetailRepository, FinanceActivitiesRepository.VoucherDetailRepository>();
        services.AddScoped<FinanceActivitiesInterface.IBankStatementRepository, FinanceActivitiesRepository.BankStatementRepository>();
        services.AddScoped<FinanceActivitiesInterface.ICopAccountRepository, FinanceActivitiesRepository.CopAccountRepository>();
        services.AddScoped<FinanceActivitiesInterface.IBankChequeRepository, FinanceActivitiesRepository.BankChequeRepository>();
        services.AddScoped<FinanceActivitiesInterface.ITdsRegisterRepository, FinanceActivitiesRepository.TdsRegisterRepository>();

        services.AddScoped<FinanceActivitiesInterface.IFixedAssetRepository, FinanceActivitiesRepository.FixedAssetRepository>();
        services.AddScoped<FinanceActivitiesInterface.IFixedAssetDetailRepository, FinanceActivitiesRepository.FixedAssetDetailRepository>();
        services.AddScoped<FinanceActivitiesInterface.IFixedAssetSaleRepository, FinanceActivitiesRepository.FixedAssetSaleRepository>();
        services.AddScoped<FinanceActivitiesInterface.IFixedAssetAdditionRepository, FinanceActivitiesRepository.FixedAssetAdditionRepository>();




        services.AddScoped<FinanceReportInterface.IFinanceReportRepository, FinanceReportsRepository.FinanceReportRepository>();

        services.AddScoped<DigisureERP.Application.Interfaces.Finance.Reports.ITrialBalanceRepository,
                           DigisureERP.Infrastructure.Repositories.Finance.Reports.TrialBalanceRepository>();

        services.AddScoped<DigisureERP.Application.Interfaces.Finance.Reports.IAccountStatementRepository,
                           DigisureERP.Infrastructure.Repositories.Finance.Reports.AccountStatementRepository>();

        services.AddScoped<DigisureERP.Application.Interfaces.Finance.Reports.ISubLedgerTrialBalanceRepository,
                           DigisureERP.Infrastructure.Repositories.Finance.Reports.SubLedgerTrialBalanceRepository>();

        services.AddScoped<FinanceActivitiesInterface.IVoucherEntryRepository,
                           FinanceActivitiesRepository.VoucherEntryRepository>();

        services.AddScoped<FinanceActivitiesInterface.IBillRecoRepository,
                           FinanceActivitiesRepository.BillRecoRepository>();

        services.AddScoped<FinanceActivitiesInterface.IBankReconciliationRepository,
                           FinanceActivitiesRepository.BankReconciliationRepository>();

        services.AddScoped<DigisureERP.Application.Interfaces.Finance.Reports.ICashBookRepository,
                           DigisureERP.Infrastructure.Repositories.Finance.Reports.CashBookRepository>();

        services.AddScoped<DigisureERP.Application.Interfaces.Finance.Reports.IBalanceSheetRepository,
                           DigisureERP.Infrastructure.Repositories.Finance.Reports.BalanceSheetRepository>();

        services.AddScoped<DigisureERP.Application.Interfaces.Finance.Reports.IProfitLossRepository,
                           DigisureERP.Infrastructure.Repositories.Finance.Reports.ProfitLossRepository>();

        services.AddScoped<DigisureERP.Application.Interfaces.Finance.Reports.INotesToAccountsRepository,
                           DigisureERP.Infrastructure.Repositories.Finance.Reports.NotesToAccountsRepository>();

        services.AddScoped<FinanceActivitiesInterface.ICanePurchaseImportRepository,
                           FinanceActivitiesRepository.CanePurchaseImportRepository>();

        services.AddScoped<FinanceActivitiesInterface.ICaneSocietyCommissionRepository,
                          FinanceActivitiesRepository.CaneSocietyCommissionRepository>();

        services.AddScoped<FinanceActivitiesInterface.ICaneCouncilRepository,
                          FinanceActivitiesRepository.CaneCouncilRepository>();

        services.AddScoped<ICaneTransporterRepository, CaneTransporterRepository>();
        services.AddScoped<ICaneLoaderRepository, CaneLoaderRepository>();
       

    }
}