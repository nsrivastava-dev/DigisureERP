using FinanceInterface = DigisureERP.Application.Interfaces.Finance.Master;
using FinanceActivitesInterface = DigisureERP.Application.Interfaces.Finance.Activities;
namespace DigisureERP.Application.Interfaces;

public partial interface IUnitOfWork
{
  
    #region Finance

    #region Master
    FinanceInterface.IMainCostHeadRepository MainCostHeads { get; }
    FinanceInterface.IDetailCostHeadRepository DetailCostHeads { get; }
    FinanceInterface.ICostCentreRepository CostCentres { get; }
    FinanceInterface.IBsplHeadRepository BsplHeads { get; }
    FinanceInterface.IAccountTypeRepository AccountTypes { get; }
    FinanceInterface.ICostOfProductionRepository CostOfProductions { get; }
    FinanceInterface.ILedgerRepository Ledgers { get; }
    IReportRepository Reports { get; }
    FinanceInterface.IAccountsRepository accounts { get; }

    FinanceInterface.IPartyTypeRepository_Finance partytype_Finance { get; }
    FinanceInterface.ITransactionTypeRepository_Finance transactiontype_Finance { get; }
    FinanceInterface.IBankRepository_Finance bank_Finance { get; }
    FinanceInterface.IBsheetRepository bsheet { get; }
    FinanceInterface.INarrationsRepository narrations { get; }
    FinanceInterface.IFaBlockRepository fablock { get; }
    FinanceInterface.IFaLocationRepository falocation { get; }
    FinanceInterface.IVoucherTypeRepository vouchertype { get; }

    // ===== Activites ===========
    FinanceActivitesInterface.IPartyRepository party { get; }
    FinanceActivitesInterface.IVoucherRepository voucher { get; }
    FinanceActivitesInterface.IVoucherDetailRepository voucherDetail { get; }
    FinanceActivitesInterface.IBankStatementRepository bankStatement { get; }
    FinanceActivitesInterface.ICopAccountRepository copAccount { get; }
    FinanceActivitesInterface.IBankChequeRepository bankCheque { get; }
    FinanceActivitesInterface.ITdsRegisterRepository tdsRegister { get; }

    FinanceActivitesInterface.IFixedAssetRepository fixedAsset { get; }
    FinanceActivitesInterface.IFixedAssetDetailRepository fixedAssetDetail { get; }
    FinanceActivitesInterface.IFixedAssetSaleRepository fixedAssetSale { get; }
    FinanceActivitesInterface.IFixedAssetAdditionRepository fixedAssetAddition { get; }

    #endregion

    #endregion
}