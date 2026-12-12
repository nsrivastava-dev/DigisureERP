using DigisureERP.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Principal;
using HrmsService = DigisureERP.Application.Services.HRMS.Master;
using HRMSReportService = DigisureERP.Application.Services.Reports.HRMS;
using HrmsActivitiesService = DigisureERP.Application.Services.HRMS.Activities;
using DigisureERP.Application.Services.HRMS.Activities;

namespace DigisureERP.Application;

public static partial class DependencyInjection
{
    static partial void AddHRMSServices(IServiceCollection services)
    {
        // HRMS registrations
        services.AddScoped<HrmsService.LocationService>();
        services.AddScoped<HrmsService.GradeService>();
        services.AddScoped<HrmsService.DepartmentService>();
        services.AddScoped<HrmsService.SectionService>();

        services.AddScoped<HrmsService.CategoryService>();
        services.AddScoped<HrmsService.MiscMasterService>();
        services.AddScoped<HrmsService.DesignationService>();

        services.AddScoped<HrmsService.BankService_HRMS>();
        services.AddScoped<HrmsService.EmployeeService>();
        services.AddScoped<HrmsService.LoanTypeService>();
        services.AddScoped<HrmsService.SHeadsService>();
        services.AddScoped<HrmsService.LHeadsService>();
        services.AddScoped<HrmsService.LeaveRulesService>();
        services.AddScoped<HrmsService.ShiftService>();
        services.AddScoped<HrmsService.HolidayService>();
        services.AddScoped<HrmsService.PrintSalaryHeadsService>();
        services.AddScoped<HrmsService.ClassService>();
        services.AddScoped<HrmsService.LeaveCategoryService>();
        services.AddScoped<HrmsService.LeavingReasonService>();
        services.AddScoped<HRMSReportService.HRMSReportService>();

        // Activities Service

        services.AddScoped<HrmsActivitiesService.EmployeeAccountsService>();
        services.AddScoped<HrmsActivitiesService.EmployeeDetailsService>();
        services.AddScoped<HrmsActivitiesService.LoansService>();
        services.AddScoped<HrmsActivitiesService.LoanRecoveryService>();
        services.AddScoped<HrmsActivitiesService.EmployeeLeaveService>();
        services.AddScoped<HrmsActivitiesService.LeaveSlipService>();
        services.AddScoped<HrmsActivitiesService.OtherAdvanceService>();
        services.AddScoped<HrmsActivitiesService.OutDutyService>();
        services.AddScoped<HrmsActivitiesService.OvertimeService>();
    }
}