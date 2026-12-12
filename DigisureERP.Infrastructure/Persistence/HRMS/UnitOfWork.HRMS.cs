using DigisureERP.Domain.Entities.HRMS.Master;
using HrmsInterface = DigisureERP.Application.Interfaces.HRMS.Master;
using HrmsRepository = DigisureERP.Infrastructure.Repositories.HRMS.Master;
using HrmsActivitesInterface = DigisureERP.Application.Interfaces.HRMS.Activities;
using HrmsActivitesRepository = DigisureERP.Infrastructure.Repositories.HRMS.Activities;

namespace DigisureERP.Infrastructure.Persistence;

public partial class UnitOfWork
{
    public HrmsInterface.ILocationRepository location { get; private set; } = null!;
    public HrmsInterface.IGradeRepository grade { get; private set; } = null!;
    public HrmsInterface.IDepartmentRepository department { get; private set; } = null!;
    public HrmsInterface.ISectionRepository section { get; private set; } = null!;
    public HrmsInterface.IMiscMasterRepository miscMaster { get; private set; } = null!;
    public HrmsInterface.ICategoryRepository category { get; private set; } = null!;
    public HrmsInterface.IDesignationRepository designation { get; private set; } = null!;
    public HrmsInterface.IBankRepository_HRMS hrms_bank { get; private set; } = null!;
    public HrmsInterface.IEmployeeRepository employee { get; private set; } = null!;
    public HrmsInterface.ILoanTypeRepository loantype { get; private set; } = null!;
    public HrmsInterface.ISHeadsRepository sheads { get; private set; } = null!;
    public HrmsInterface.ILHeadsRepository lheads { get; private set; } = null!;
    public HrmsInterface.ILeaveRulesRepository leaverules { get; private set; } = null!;
    public HrmsInterface.IShiftRepository shift { get; private set; } = null!;
    public HrmsInterface.IHolidayRepository holiday { get; private set; } = null!;
    public HrmsInterface.IPrintSalaryHeadsRepository printsalaryheads { get; private set; } = null!;
    public HrmsInterface.IClassRepository _class { get; private set; } = null!;
    public HrmsInterface.ILeaveCategoryRepository leavecategory { get; private set; } = null!;
    public HrmsInterface.ILeavingReasonRepository leavingreason { get; private set; } = null!;

    // Activities  
    public HrmsActivitesInterface.IEmployeeAccountsRepository employeeAccounts { get; private set; } = null!;
    public HrmsActivitesInterface.IEmployeeDetailsRepository employeeDetails { get; private set; } = null!;
    public HrmsActivitesInterface.ILoansRepository loans { get; private set; } = null!;
    public HrmsActivitesInterface.ILoanRecoveryRepository loanrecovery { get; private set; } = null!;
    public HrmsActivitesInterface.IEmployeeLeaveRepository employeeLeave { get; private set; } = null!;
    public HrmsActivitesInterface.ILeaveSlipRepository leaveSlip { get; private set; } = null!;
    public HrmsActivitesInterface.IOtherAdvanceRepository otherAdvance { get; private set; } = null!;
    public HrmsActivitesInterface.IOutDutyRepository outDuty { get; private set; } = null!;



    partial void InitializeHRMSRepositories()
    {
        location = new HrmsRepository.LocationRepository(_ctx);
        grade = new HrmsRepository.GradeRepository(_ctx);
        department = new HrmsRepository.DepartmentRepository(_ctx);
        section = new HrmsRepository.SectionRepository(_ctx);
        miscMaster = new HrmsRepository.MiscMasterRepository(_ctx);
        category = new HrmsRepository.CategoryRepository(_ctx);
        designation = new HrmsRepository.DesignationRepository(_ctx);
        hrms_bank = new HrmsRepository.BankRepository_HRMS(_ctx);
        employee = new HrmsRepository.EmployeeRepository(_ctx);
        loantype = new HrmsRepository.LoanTypeRepository(_ctx);
        sheads = new HrmsRepository.SHeadsRepository(_ctx);
        lheads = new HrmsRepository.LHeadsRepository(_ctx);
        leaverules = new HrmsRepository.LeaveRulesRepository(_ctx);
        shift = new HrmsRepository.ShiftRepository(_ctx);
        holiday = new HrmsRepository.HolidayRepository(_ctx);
        printsalaryheads = new HrmsRepository.PrintSalaryHeadsRepository(_ctx);
        _class = new HrmsRepository.ClassRepository(_ctx);
        leavecategory = new HrmsRepository.LeaveCategoryRepository(_ctx);
        leavingreason = new HrmsRepository.LeavingReasonRepository(_ctx);


        // Activities 

        employeeAccounts = new HrmsActivitesRepository.EmployeeAccountsRepository(_ctx);
        employeeDetails = new HrmsActivitesRepository.EmployeeDetailsRepository(_ctx);
        loans = new HrmsActivitesRepository.LoansRepository(_ctx);
        loanrecovery = new HrmsActivitesRepository.LoanRecoveryRepository(_ctx);
        employeeLeave = new HrmsActivitesRepository.EmployeeLeaveRepository(_ctx);
        leaveSlip = new HrmsActivitesRepository.LeaveSlipRepository(_ctx);
        otherAdvance = new HrmsActivitesRepository.OtherAdvanceRepository(_ctx);
        outDuty = new HrmsActivitesRepository.OutDutyRepository(_ctx);
    }
}