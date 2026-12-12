using GateService = DigisureERP.Application.Services.Gate.Master;
using GateActivitiesService = DigisureERP.Application.Services.Gate.Activities;
using Microsoft.Extensions.DependencyInjection;
using HRMSReportService = DigisureERP.Application.Services.Reports.HRMS;
using DigisureERP.Application.Services;

namespace DigisureERP.Application;

public static partial class DependencyInjection
{
    static partial void AddGateServices(IServiceCollection services)
    {
        services.AddScoped<GateService.Gate_EmployeeService>();
        services.AddScoped<GateService.Gate_UserService>();
        services.AddScoped<GateService.Gate_SupplierService>();
        services.AddScoped<GateService.Gate_ItemService>();
        services.AddScoped<GateService.Gate_TransactionTypeService>();
        services.AddScoped<GateActivitiesService.Gate_VisitorService>();
        services.AddScoped<GateActivitiesService.Gate_TruckSlipService>();
        //services.AddScoped<GateActivitiesService.Gate_TruckSlipDetailService>();
    }
}