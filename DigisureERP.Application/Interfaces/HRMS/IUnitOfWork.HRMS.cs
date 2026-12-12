using HrmsInterface = DigisureERP.Application.Interfaces.HRMS.Master;
using HrmsActivitiesInterface = DigisureERP.Application.Interfaces.HRMS.Activities;

namespace DigisureERP.Application.Interfaces;

public partial interface IUnitOfWork
{
    #region HRMS

    #region Master

    HrmsInterface.ILocationRepository location { get; }
    HrmsInterface.IGradeRepository grade { get; }
    HrmsInterface.IDepartmentRepository department { get; }
    HrmsInterface.ISectionRepository section { get; }
    HrmsInterface.IMiscMasterRepository miscMaster { get; }
    HrmsInterface.ICategoryRepository category { get; }
    HrmsInterface.IDesignationRepository designation { get; }
    HrmsInterface.IBankRepository_HRMS hrms_bank { get; }
    HrmsInterface.IEmployeeRepository employee { get; }
    HrmsInterface.ILoanTypeRepository loantype { get; }
    HrmsInterface.ISHeadsRepository sheads { get; }
    HrmsInterface.ILHeadsRepository lheads { get; }
    HrmsInterface.ILeaveRulesRepository leaverules { get; }
    HrmsInterface.IShiftRepository shift { get; }
    HrmsInterface.IHolidayRepository holiday { get; }
    HrmsInterface.IPrintSalaryHeadsRepository printsalaryheads { get; }
    HrmsInterface.IClassRepository _class { get; }
    HrmsInterface.ILeaveCategoryRepository leavecategory { get; }
    HrmsInterface.ILeavingReasonRepository leavingreason { get; }

    #endregion


    #region Activities 

    HrmsActivitiesInterface.IEmployeeAccountsRepository employeeAccounts { get; }
    HrmsActivitiesInterface.IEmployeeDetailsRepository employeeDetails { get; }
    HrmsActivitiesInterface.IEmployeeLeaveRepository employeeLeave { get; }
    HrmsActivitiesInterface.ILoansRepository loans { get; }
    HrmsActivitiesInterface.ILoanRecoveryRepository loanrecovery { get; }
    HrmsActivitiesInterface.ILeaveSlipRepository leaveSlip { get; }
    HrmsActivitiesInterface.IOtherAdvanceRepository otherAdvance { get; }
    HrmsActivitiesInterface.IOutDutyRepository outDuty { get; }


    #endregion

    #endregion
}