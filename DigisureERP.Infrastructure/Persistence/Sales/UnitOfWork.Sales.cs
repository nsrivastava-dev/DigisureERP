using SalesInterface = DigisureERP.Application.Interfaces.Sales.Master;
using ActvitySalesInterface = DigisureERP.Application.Interfaces.Sales.Activities;
using SalesRepository = DigisureERP.Infrastructure.Repositories.Sales.Master;
using ActivitySalesRepository = DigisureERP.Infrastructure.Repositories.Sales.Activities;

namespace DigisureERP.Infrastructure.Persistence;

public partial class UnitOfWork
{
    public SalesInterface.IBankRepository Bank { get; private set; } = null!;
    public SalesInterface.IPartyTypeRepository PartyType { get; private set; } = null!;
    public SalesInterface.IPartyRepository Party { get; private set; } = null!;

    public SalesInterface.IProductRepository product { get; private set; } = null!;
    public SalesInterface.IProductAccountsRepository productaccounts { get; private set; } = null!;
    public SalesInterface.IProductGradeRepository productgrade { get; private set; } = null!;
    public SalesInterface.IScrapRepository scrap { get; private set; } = null!;
    public SalesInterface.IStockRepository stock { get; private set; } = null!;
    public SalesInterface.IValidRoAoRepository validroao { get; private set; } = null!;
    //Activities
    public ActvitySalesInterface.ISaleAdviceRepository saleadvice { get; private set; } = null!;
    public ActvitySalesInterface.ISaleOrderRepository saleorder { get; private set; } = null!;
    public ActvitySalesInterface.ISalePaymentReceiptRepository paymentreceipt { get; private set; } = null!;
    public ActvitySalesInterface.ISugarLoadingSlipEntryRepository sugarloadingslipentry { get; private set; } = null!;


    partial void InitializeSalesRepositories()
    {
        Bank = new SalesRepository.BankRepository(_ctx);
        PartyType = new SalesRepository.PartyTypeRepository(_ctx);
        Party = new SalesRepository.PartyRepository(_ctx);

        product = new SalesRepository.ProductRepository(_ctx);
        productaccounts = new SalesRepository.ProductAccountsRepository(_ctx);
        productgrade = new SalesRepository.ProductGradeRepository(_ctx);
        scrap = new SalesRepository.ScrapRepository(_ctx);
        stock = new SalesRepository.StockRepository(_ctx);
        validroao = new SalesRepository.ValidRoAoRepository(_ctx);
        // Activities
        saleadvice = new ActivitySalesRepository.SaleAdviceRepository(_ctx);
        saleorder = new ActivitySalesRepository.SaleOrderRepository(_ctx);
        paymentreceipt = new ActivitySalesRepository.SalePaymentReceiptRepository(_ctx);
        sugarloadingslipentry = new ActivitySalesRepository.SugarLoadingSlipEntryRepository(_ctx);


    }
}