using SalesInterface = DigisureERP.Application.Interfaces.Sales.Master;

namespace DigisureERP.Application.Interfaces;

public partial interface IUnitOfWork
{
    #region Sales

    #region Master

    SalesInterface.IBankRepository Bank { get; }
    SalesInterface.IPartyTypeRepository PartyType { get; }
    SalesInterface.IPartyRepository Party { get; }
    SalesInterface.IProductRepository product { get; }
    SalesInterface.IProductAccountsRepository productaccounts { get; }
    SalesInterface.IProductGradeRepository productgrade { get; }
    SalesInterface.IScrapRepository scrap { get; }
    SalesInterface.IStockRepository stock { get; }
    SalesInterface.IValidRoAoRepository validroao { get; }


    #endregion

    #endregion
}