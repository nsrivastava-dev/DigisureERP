using DigisureERP.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Principal;
using HrmsInterface = DigisureERP.Application.Interfaces.HRMS.Master;
using HrmsRepository = DigisureERP.Infrastructure.Repositories.HRMS.Master;
using HRMSReportInterface = DigisureERP.Application.Interfaces.Reports.HRMS;
using HRMSReportsRepository = DigisureERP.Infrastructure.Repositories.Reports.HRMS;
using HrmsActivitesInterface = DigisureERP.Application.Interfaces.HRMS.Activities;
using HrmsActivitesRepository = DigisureERP.Infrastructure.Repositories.HRMS.Activities;
using DigisureERP.Application.Interfaces.HRMS.Activities;
using DigisureERP.Infrastructure.Repositories.HRMS.Activities;

namespace DigisureERP.Infrastructure;

public static partial class DependencyInjection
{
    static partial void AddHRMSServices(IServiceCollection services)
    {
        // Register HRMS repositories/services
        services.AddScoped<HrmsInterface.ILocationRepository, HrmsRepository.LocationRepository>();
        services.AddScoped<HrmsInterface.IGradeRepository, HrmsRepository.GradeRepository>();
        services.AddScoped<HrmsInterface.IDepartmentRepository, HrmsRepository.DepartmentRepository>();
        services.AddScoped<HrmsInterface.ISectionRepository, HrmsRepository.SectionRepository>();

        services.AddScoped<HrmsInterface.ICategoryRepository, HrmsRepository.CategoryRepository>();
        services.AddScoped<HrmsInterface.IMiscMasterRepository, HrmsRepository.MiscMasterRepository>();
        services.AddScoped<HrmsInterface.IDesignationRepository, HrmsRepository.DesignationRepository>();

        services.AddScoped<HrmsInterface.IBankRepository_HRMS, HrmsRepository.BankRepository_HRMS>();

        services.AddScoped<HrmsInterface.IEmployeeRepository, HrmsRepository.EmployeeRepository>();
        services.AddScoped<HrmsInterface.ILoanTypeRepository, HrmsRepository.LoanTypeRepository>();
        services.AddScoped<HrmsInterface.ISHeadsRepository, HrmsRepository.SHeadsRepository>();
        services.AddScoped<HrmsInterface.ILHeadsRepository, HrmsRepository.LHeadsRepository>();
        services.AddScoped<HrmsInterface.ILeaveRulesRepository, HrmsRepository.LeaveRulesRepository>();
        services.AddScoped<HrmsInterface.IShiftRepository, HrmsRepository.ShiftRepository>();
        services.AddScoped<HrmsInterface.IHolidayRepository, HrmsRepository.HolidayRepository>();
        services.AddScoped<HrmsInterface.IPrintSalaryHeadsRepository, HrmsRepository.PrintSalaryHeadsRepository>();
        services.AddScoped<HrmsInterface.IClassRepository, HrmsRepository.ClassRepository>();
        services.AddScoped<HrmsInterface.ILeaveCategoryRepository, HrmsRepository.LeaveCategoryRepository>();
        services.AddScoped<HrmsInterface.ILeavingReasonRepository, HrmsRepository.LeavingReasonRepository>();
        services.AddScoped<HRMSReportInterface.IHRMSReportRepository, HRMSReportsRepository.HRMSReportRepository>();

        // ActivitiesInterface

        services.AddScoped<HrmsActivitesInterface.IEmployeeAccountsRepository, HrmsActivitesRepository.EmployeeAccountsRepository>();
        services.AddScoped<HrmsActivitesInterface.IEmployeeDetailsRepository, HrmsActivitesRepository.EmployeeDetailsRepository>();
        services.AddScoped<HrmsActivitesInterface.ILoansRepository, HrmsActivitesRepository.LoansRepository>();
        services.AddScoped<HrmsActivitesInterface.ILoanRecoveryRepository, HrmsActivitesRepository.LoanRecoveryRepository>();
        services.AddScoped<HrmsActivitesInterface.IEmployeeLeaveRepository, HrmsActivitesRepository.EmployeeLeaveRepository>();
        services.AddScoped<HrmsActivitesInterface.ILeaveSlipRepository, HrmsActivitesRepository.LeaveSlipRepository>();
        services.AddScoped<HrmsActivitesInterface.IOtherAdvanceRepository, HrmsActivitesRepository.OtherAdvanceRepository>();
        services.AddScoped<HrmsActivitesInterface.IOutDutyRepository, HrmsActivitesRepository.OutDutyRepository>();
        services.AddScoped<HrmsActivitesInterface.IOvertimeRepository, HrmsActivitesRepository.OvertimeRepository>();
    }
}