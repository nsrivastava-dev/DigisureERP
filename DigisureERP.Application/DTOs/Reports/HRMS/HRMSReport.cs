
using System;

namespace DigisureERP.Application.DTOs.Reports.HRMS
{
    #region Employee Register

    public class EmployeeRegisterReportRequestDto
    {
        public int? RenderingType { get; set; }
        public int? ReportCode { get; set; }
        public string? Year { get; set; }
        public int? Month { get; set; }
        public string? FromDate { get; set; }

        public string? TillDate { get; set; }

        public string? EmployeeCode { get; set; }
    }
    #region Employee Register 
    public class EmployeeRegisterReportResponseDto
    {
        public string? E_CODE { get; set; }
        public string? E_NAME { get; set; }
        public string? E_FIRST_NAME { get; set; }
        public string? E_MIDDLE_NAME { get; set; }
        public string? E_LAST_NAME { get; set; }
        public string? E_FATHER { get; set; }

        public DateTime? E_DOB { get; set; }
        public DateTime? E_DOJ { get; set; }
        public DateTime? E_CON_DATE { get; set; }
        public DateTime? E_DOR { get; set; }

        public string? E_PADD { get; set; }
        public string? E_CADD { get; set; }

        public string? E_SECTION { get; set; }
        public string? E_GRADE { get; set; }
        public decimal? E_BASIC { get; set; }

        public string? E_PAN_NO { get; set; }
        public string? E_ACCOUNT { get; set; }
        public string? E_CATEGORY { get; set; }
        public string? E_DESIG { get; set; }
        public int? E_PAY_MODE { get; set; }

        public int? E_SEX { get; set; }
        public int? E_WEEKLY_OFF { get; set; }

        public bool? E_OVER_TIME { get; set; }
        public decimal? E_OVER_TIME_RATE { get; set; }

        public int? E_MARRIED { get; set; }
        public string? E_BLOOD_GROUP { get; set; }
        public decimal? E_CARD_NUMBER { get; set; }

        public bool? E_SEASONAL { get; set; }
        public int? E_SKILL_TYPE { get; set; }
        public string? E_CLASS { get; set; }

        public bool? E_NON_PF { get; set; }
        public string? E_Shift_Start { get; set; }
        public string? e_pfno { get; set; }
        public string? e_bank { get; set; }

        public decimal? E_OF_Season_Basic { get; set; }
        public string? E_DEPARTMENT { get; set; }

        public bool? E_Club_Member { get; set; }

        public string? E_Guardian_Name { get; set; }
        public string? E_Guardian_Add { get; set; }
        public string? E_Guardian_Relation { get; set; }

        public string? E_Shift_Start_OffSeason { get; set; }
        public int? E_WEEKLY_OFF_OffSeason { get; set; }

        public bool? E_LeaveCF_Not_Applicable { get; set; }

        public string? E_Mobile_No { get; set; }
        public string? E_IFSC_CODE { get; set; }
        public int? E_Card_type { get; set; }

        public string? EmailAddress { get; set; }

        public string? E_UAN_Number { get; set; }
        public string? E_Aadhar_No { get; set; }
        // 
        public int? E_Location { get; set; }

        public string? ManagerCode { get; set; }

        public bool? IsManager { get; set; }
        public string? E_ER_CODE { get; set; }
        public bool? IsTimeOfficeUser { get; set; }

        // Shift Details
        public string? ST_CODE { get; set; }
        public string? ST_NAME { get; set; }
        public int? ST_START { get; set; }
        public int? ST_END { get; set; }
        public int? ST_BREAK_START { get; set; }
        public int? ST_BREAK_END { get; set; }

        public bool? ST_GENERAL_SHIFT { get; set; }
        public string? st_next_shift { get; set; }
        public bool? ST_Break_Applicable { get; set; }
    }
    #endregion
    #endregion

    #region Employee_CTC

    public class EmployeeCTCReportResponseDto
    {
        public string? Employee_Code { get; set; }
        public string? Employee_Name { get; set; }
        public string? Date_Of_Joining { get; set; }

        public string? Shift_Code { get; set; }
        public string? Shift_Name { get; set; }
        public int? Shift_Start_Time { get; set; }
        public int? Shift_End_Time { get; set; }

        public string? Grade_Code { get; set; }
        public string? Grade_Name { get; set; }

        public string? Category_Code { get; set; }
        public string? Category_Name { get; set; }

        public int? Location_Code { get; set; }
        public string? Location_Name { get; set; }

        public string? Department_Code { get; set; }
        public string? Department_Name { get; set; }

        public string? Designation_Code { get; set; }
        public string? Designation_Name { get; set; }

        public string? Section_Code { get; set; }
        public string? Section_Name { get; set; }

        public string? Job_Role { get; set; }

        public decimal? Basic_Salary { get; set; }

        public int? Variable_Dearness_Allowance { get; set; }
        public int? Fixed_DA { get; set; }
        public int? House_Rent_Allowance { get; set; }
        public int? Medical_Allowance { get; set; }
        public int? Transport_Allowance { get; set; }
        public int? Special_Allowance { get; set; }

        public int? Employer_PF_Contribution { get; set; }

        public decimal? Monthly_CTC { get; set; }
    }
    #endregion


    #region Employee Salary
    public class SalaryRegisterReportResponseDto
    {
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }

        public string? Grade { get; set; }
        public string? Designation { get; set; }
        public string? Category { get; set; }
        public string? Location { get; set; }
        public string? Department { get; set; }
        public string? Section { get; set; }

        public decimal? CTCPerMonthly { get; set; }

        public decimal? CalanderDays { get; set; }
        public decimal? LWPDays { get; set; }
        public decimal? PaidOffDays { get; set; }
        public decimal? PayableDays { get; set; }
        public decimal? ArrearDays { get; set; }

        public decimal? BasicSalary { get; set; }
        public decimal? VDA { get; set; }
        public decimal? FA { get; set; }
        public decimal? Arrear { get; set; }
        public decimal? SpecialAllowance { get; set; }
        public decimal? TransportAllowance { get; set; }
        public decimal? HRA { get; set; }

        public decimal? GrossSalary { get; set; }

        public decimal? Canteen { get; set; }
        public decimal? Charity { get; set; }
        public decimal? Electricity { get; set; }
        public decimal? MiscRecovery { get; set; }
        public decimal? Bus { get; set; }
        public decimal? Vehicle { get; set; }
        public decimal? Club { get; set; }
        public decimal? LIC { get; set; }
        public decimal? HouseRentDeduction { get; set; }
        public decimal? Medical { get; set; }
        public decimal? IncomeTax { get; set; }
        public decimal? EPF { get; set; }
        public decimal? VolPF { get; set; }

        public decimal? TotalDeduction { get; set; }
        public decimal? NetPayable { get; set; }
    }
    #endregion

    #region Provisional Monthly Salary Register

    public class ProvisionalMonthlySalaryRegisterReportResponseDto
    {
        public string? EmployeeCode { get; set; }
        public string? Employee_Name { get; set; }

        public string? Designation { get; set; }
        public string? Category { get; set; }

        public decimal? Rate { get; set; }

        public decimal? Calendar_Days { get; set; }
        public decimal? Salary_Current_Month_LOP_Days { get; set; }
        public decimal? Current_Month_Paid_Off_Days { get; set; }
        public decimal? Salary_Current_Month_Payable_Days { get; set; }

        public decimal? Basic_VDA_FDA_Actual { get; set; }
        public decimal? Basic_Salary_M { get; set; }
        public decimal? VDA { get; set; }
        public decimal? FA { get; set; }

        public decimal? Earning { get; set; }
        public decimal? Total_Amount_Retaining_Earning { get; set; }

        public decimal? Bonus_8_33_Percent { get; set; }
        public decimal? Bonus_20_Percent { get; set; }

        public decimal? Gratuity_Provision { get; set; }
        public decimal? PL_Provision { get; set; }
        public decimal? Retaining_Provision { get; set; }
    }


    #endregion

    #region  EmployeeAttendance Report 
    public class EmployeeAttendanceReportResponseDto
    {
        public string? ForTheMonthOf { get; set; }

        public string? EMP_CODE { get; set; }

        public string? EMP_NAME { get; set; }

        public string? DEPARTMENT { get; set; }

        public string? DESIGNATION { get; set; }

        public string? TOTAL_WORKING_HOURS { get; set; }

        public string? Description { get; set; }

        public string? Day_1 { get; set; }
        public string? Day_2 { get; set; }
        public string? Day_3 { get; set; }
        public string? Day_4 { get; set; }
        public string? Day_5 { get; set; }
        public string? Day_6 { get; set; }
        public string? Day_7 { get; set; }
        public string? Day_8 { get; set; }
        public string? Day_9 { get; set; }
        public string? Day_10 { get; set; }
        public string? Day_11 { get; set; }
        public string? Day_12 { get; set; }
        public string? Day_13 { get; set; }
        public string? Day_14 { get; set; }
        public string? Day_15 { get; set; }
        public string? Day_16 { get; set; }
        public string? Day_17 { get; set; }
        public string? Day_18 { get; set; }
        public string? Day_19 { get; set; }
        public string? Day_20 { get; set; }
        public string? Day_21 { get; set; }
        public string? Day_22 { get; set; }
        public string? Day_23 { get; set; }
        public string? Day_24 { get; set; }
        public string? Day_25 { get; set; }
        public string? Day_26 { get; set; }
        public string? Day_27 { get; set; }
        public string? Day_28 { get; set; }
        public string? Day_29 { get; set; }
        public string? Day_30 { get; set; }
        public string? Day_31 { get; set; }
    }
    #endregion

    #region  Attendance Register Report 
    public class EmployeeAttendanceRegisterReportResponseDto
    {
        public string? ECode { get; set; }
        public string? EName { get; set; }
        public string? EFather { get; set; }
        public string? EPfNo { get; set; }

        public string? DepartmentCode { get; set; }
        public string? DepartmentName { get; set; }
        public string SCode { get; set; }
        public string? SName { get; set; }
        public string? DGName { get; set; }
        public string? GName { get; set; }

        public string? Day_1 { get; set; }
        public string? Day_2 { get; set; }
        public string? Day_3 { get; set; }
        public string? Day_4 { get; set; }
        public string? Day_5 { get; set; }
        public string? Day_6 { get; set; }
        public string? Day_7 { get; set; }
        public string? Day_8 { get; set; }
        public string? Day_9 { get; set; }
        public string? Day_10 { get; set; }
        public string? Day_11 { get; set; }
        public string? Day_12 { get; set; }
        public string? Day_13 { get; set; }
        public string? Day_14 { get; set; }
        public string? Day_15 { get; set; }
        public string? Day_16 { get; set; }
        public string? Day_17 { get; set; }
        public string? Day_18 { get; set; }
        public string? Day_19 { get; set; }
        public string? Day_20 { get; set; }
        public string? Day_21 { get; set; }
        public string? Day_22 { get; set; }
        public string? Day_23 { get; set; }
        public string? Day_24 { get; set; }
        public string? Day_25 { get; set; }
        public string? Day_26 { get; set; }
        public string? Day_27 { get; set; }
        public string? Day_28 { get; set; }
        public string? Day_29 { get; set; }
        public string? Day_30 { get; set; }
        public string? Day_31 { get; set; }
    }
    #endregion
}
