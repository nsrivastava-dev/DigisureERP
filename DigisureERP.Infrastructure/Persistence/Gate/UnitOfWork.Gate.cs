using GateInterface = DigisureERP.Application.Interfaces.Gate.Master;
using GateActivitiesInterface = DigisureERP.Application.Interfaces.Gate.Activities;
using GateRepository = DigisureERP.Infrastructure.Repositories.Gate.Master;
using GateActivitiesRepository = DigisureERP.Infrastructure.Repositories.Gate.Activities;



namespace DigisureERP.Infrastructure.Persistence;

public partial class UnitOfWork
{
    #region Master
    public GateInterface.Gate_IEmployeeRepository Employee { get; private set; } = null!;
    public GateInterface.Gate_IUsersRepository User { get; private set; } = null!;
    public GateInterface.Gate_ISupplierRepository Supplier { get; private set; } = null!;
    public GateInterface.Gate_IItemRepository Item { get; private set; } = null!;
    public GateInterface.Gate_ITransactionTypeRepository TransactionType { get; private set; } = null!;
    #endregion

    #region Activities
    public GateActivitiesInterface.Gate_IVisitorRepository Visitor { get; private set; } = null!;
    public GateActivitiesInterface.Gate_ITruckSlipRepository TruckSlip { get; private set; } = null!;
    public GateActivitiesInterface.Gate_ITruckSlipDetailRepository TruckSlipDetail { get; private set; } = null!;
    #endregion

    partial void InitializeGateRepositories()
    {
        #region Master
        Employee = new GateRepository.Gate_EmployeeRepository(_ctx);
        User = new GateRepository.Gate_UserRepository(_ctx);
        Supplier = new GateRepository.Gate_SupplierRepository(_ctx);
        Item = new GateRepository.Gate_ItemRepository(_ctx);
        TransactionType = new GateRepository.Gate_TransactionTypeRepository(_ctx);

        #endregion

        #region Activities

        Visitor = new GateActivitiesRepository.Gate_VisitorRepository(_ctx);
        TruckSlip = new GateActivitiesRepository.Gate_TruckSlipRepository(_ctx);
        TruckSlipDetail = new GateActivitiesRepository.Gate_TruckSlipDetailRepository(_ctx);

        #endregion
    }
}