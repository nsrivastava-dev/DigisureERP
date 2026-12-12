using GateInterface = DigisureERP.Application.Interfaces.Gate.Master;
using GateActivitiesInterface = DigisureERP.Application.Interfaces.Gate.Activities;
using GateRepository = DigisureERP.Infrastructure.Repositories.Gate.Master;
using GateActivitiesRepository = DigisureERP.Infrastructure.Repositories.Gate.Activities;
using Microsoft.Extensions.DependencyInjection;

namespace DigisureERP.Infrastructure;

public static partial class DependencyInjection
{
    static partial void AddGateServices(IServiceCollection services)
    {

        #region Master

        services.AddScoped<GateInterface.Gate_IEmployeeRepository, GateRepository.Gate_EmployeeRepository>();
        services.AddScoped<GateInterface.Gate_IUsersRepository, GateRepository.Gate_UserRepository>();
        services.AddScoped<GateInterface.Gate_ISupplierRepository, GateRepository.Gate_SupplierRepository>();
        services.AddScoped<GateInterface.Gate_IItemRepository, GateRepository.Gate_ItemRepository>();
        services.AddScoped<GateInterface.Gate_ITransactionTypeRepository, GateRepository.Gate_TransactionTypeRepository>();

        #endregion
        //services.AddScoped<GateInterface.Gate_ITransactionTypeRepository, GateRepository.Gate_TransactionTypeRepository>();

        #region Activities

        services.AddScoped<GateActivitiesInterface.Gate_IVisitorRepository, GateActivitiesRepository.Gate_VisitorRepository>();

        services.AddScoped<GateActivitiesInterface.Gate_ITruckSlipRepository, GateActivitiesRepository.Gate_TruckSlipRepository>();
        services.AddScoped<GateActivitiesInterface.Gate_ITruckSlipDetailRepository, GateActivitiesRepository.Gate_TruckSlipDetailRepository>();


        #endregion
    }
}