using GateInterface = DigisureERP.Application.Interfaces.Gate.Master;
using GateActivityInterface = DigisureERP.Application.Interfaces.Gate.Activities;

namespace DigisureERP.Application.Interfaces;

public partial interface IUnitOfWork
{
    #region Gate

    #region Master

    GateInterface.Gate_IEmployeeRepository Employee { get; }
    GateInterface.Gate_IUsersRepository User { get; }
    GateInterface.Gate_ISupplierRepository Supplier { get; }
    GateInterface.Gate_IItemRepository Item { get; }
    GateInterface.Gate_ITransactionTypeRepository TransactionType { get; }


    #endregion


    #region Activities
    GateActivityInterface.Gate_IVisitorRepository Visitor { get; }

    GateActivityInterface.Gate_ITruckSlipRepository TruckSlip { get; }
    GateActivityInterface.Gate_ITruckSlipDetailRepository TruckSlipDetail { get; }
    #endregion

    #endregion
}