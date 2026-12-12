using DigisureERP.Application.Interfaces;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Application.Interfaces.Finance.Master;
using DigisureERP.Domain.Entities.Finance.Master;
using DigisureERP.Infrastructure.Repositories;
using DigisureERP.Infrastructure.Repositories.Finance.Master;
using FinanceInterface = DigisureERP.Application.Interfaces.Finance.Master;
using FinanceRepository = DigisureERP.Infrastructure.Repositories.Finance.Master;
using FinanceactivitesRepository = DigisureERP.Infrastructure.Repositories.Finance.Activities;
using DigisureERP.Domain.Entities.Finance.Activities;

namespace DigisureERP.Infrastructure.Persistence;

public partial class UnitOfWork
{

    public ICostCentreRepository CostCentre { get; private set; } = null!;

    public IReportRepository Reports { get; private set; } = null!;

    public IMainCostHeadRepository MainCostHeads { get; private set; } = null!;

    public IDetailCostHeadRepository DetailCostHeads { get; private set; } = null!;

    public ICostCentreRepository CostCentres { get; private set; } = null!;

    public FinanceInterface.IBsplHeadRepository BsplHeads { get; private set; } = null!;

    public FinanceInterface.IAccountTypeRepository AccountTypes { get; private set; } = null!;

    public FinanceInterface.ICostOfProductionRepository CostOfProductions { get; private set; } = null!;


    public IAccountsRepository accounts { get; private set; } = null!;

    public IPartyTypeRepository_Finance partytype_Finance { get; private set; } = null!;
    public ITransactionTypeRepository_Finance transactiontype_Finance { get; private set; } = null!;
    public IBankRepository_Finance bank_Finance { get; private set; } = null!;
    public IBsheetRepository bsheet { get; private set; } = null!;
    public INarrationsRepository narrations { get; private set; } = null!;
    public IFaBlockRepository fablock { get; private set; } = null!;
    public IFaLocationRepository falocation { get; private set; } = null!;
    public IVoucherTypeRepository vouchertype { get; private set; } = null!;

    public FinanceInterface.ILedgerRepository Ledgers { get; private set; } = null!;

    // Activites
        public IPartyRepository party { get; private set; } = null!;
        public IVoucherRepository voucher { get; private set; } = null!;
        public IVoucherDetailRepository voucherDetail { get; private set; } = null!;
        public IBankStatementRepository bankStatement { get; private set; } = null!;
        public ICopAccountRepository copAccount { get; private set; } = null!;
        public IBankChequeRepository bankCheque { get; private set; } = null!;
        public ITdsRegisterRepository tdsRegister { get; private set; } = null!;

        public IFixedAssetRepository fixedAsset { get; private set; } = null!;
        public IFixedAssetDetailRepository fixedAssetDetail { get; private set; } = null!;
        public IFixedAssetSaleRepository fixedAssetSale { get; private set; } = null!;
        public IFixedAssetAdditionRepository fixedAssetAddition { get; private set; } = null!;

    partial void InitializeFinanceRepositories()
    {

        CostCentre = new CostCentreRepository(_ctx);

        MainCostHeads = new MainCostHeadRepository(_ctx);

        DetailCostHeads = new DetailCostHeadRepository(_ctx);

        CostCentres = new CostCentreRepository(_ctx);

        BsplHeads = new FinanceRepository.BsplHeadRepository(_ctx);

        AccountTypes = new FinanceRepository.AccountTypeRepository(_ctx);

        CostOfProductions = new FinanceRepository.CostOfProductionRepository(_ctx);

        Ledgers = new FinanceRepository.LedgerRepository(_ctx);


        Reports = new ReportRepository(_ctx);
        accounts = new AccountsRepository(_ctx);
        partytype_Finance = new PartyTypeRepository_Finance(_ctx);
        transactiontype_Finance = new TransactionTypeRepository_Finance(_ctx);
        bank_Finance = new BankRepository_Finance(_ctx);
        bsheet = new BsheetRepository(_ctx);
        narrations = new NarrationsRepository(_ctx);
        fablock = new FaBlockRepository(_ctx);
        falocation = new FaLocationRepository(_ctx);
        vouchertype = new VoucherTypeRepository(_ctx);

         //======= Activities ==========
        party = new FinanceactivitesRepository.PartyRepository(_ctx);
        voucher = new FinanceactivitesRepository.VoucherRepository(_ctx);
        voucherDetail = new FinanceactivitesRepository.VoucherDetailRepository(_ctx);
        bankStatement = new FinanceactivitesRepository.BankStatementRepository(_ctx);
        copAccount = new FinanceactivitesRepository.CopAccountRepository(_ctx);
        bankCheque = new FinanceactivitesRepository.BankChequeRepository(_ctx);
        tdsRegister = new FinanceactivitesRepository.TdsRegisterRepository(_ctx);
        fixedAsset = new FinanceactivitesRepository.FixedAssetRepository(_ctx);
        fixedAssetDetail = new FinanceactivitesRepository.FixedAssetDetailRepository(_ctx);
        fixedAssetSale = new FinanceactivitesRepository.FixedAssetSaleRepository(_ctx);
        fixedAssetAddition = new FinanceactivitesRepository.FixedAssetAdditionRepository(_ctx);


    }
}