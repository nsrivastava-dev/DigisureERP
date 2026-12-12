//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.HRMS.Master;

#region HRMS_SHeadsExportRow
public class HRMS_SHeadsExportRow
{
    [Display(Name = "Salary Head Code")]
    [ExportColumn(1)]
    public string? ShCode { get; set; }

    [Display(Name = "Salary Head Name")]
    [ExportColumn(2)]
    public string? ShName { get; set; }

    [Display(Name = "Nature")]
    [ExportColumn(3)]
    public byte ShNature { get; set; }

    [Display(Name = "Type")]
    [ExportColumn(4)]
    public bool ShType { get; set; }

    //======= Row Number 5 ===========
    [Display(Name = "ShAcCode")]
    [ExportColumn(5)]
    public string? ShAcCode { get; set; }

    //======= Row Number 6 ===========
    [Display(Name = "ShDcCode")]
    [ExportColumn(6)]
    public string? ShDcCode { get; set; }

    //======= Row Number 7 ===========
    [Display(Name = "ShCcCode")]
    [ExportColumn(7)]
    public short? ShCcCode { get; set; }

    //======= Row Number 8 ===========
    [Display(Name = "Short Name")]
    [ExportColumn(8)]
    public string? ShortName { get; set; }

    //======= Row Number 9 ===========
    [Display(Name = "Multi Factor")]
    [ExportColumn(9)]
    public decimal? MultiFactor { get; set; }

    //======= Row Number 10 ===========
    [Display(Name = "Applicable Department")]
    [ExportColumn(10)]
    public string? ApplicableDepartment { get; set; }

    //======= Row Number 11 ===========
    [Display(Name = "Head Type")]
    [ExportColumn(11)]
    public byte? HeadType { get; set; }

    //======= Row Number 12 ===========
    [Display(Name = "Print Order")]
    [ExportColumn(12)]
    public byte? PrintOrder { get; set; }

    //======= Row Number 13 ===========
    [Display(Name = "Working Days")]
    [ExportColumn(13)]
    public bool? WorkingDays { get; set; }

    //======= Row Number 14 ===========
    [Display(Name = "Days Entry")]
    [ExportColumn(14)]
    public bool? DaysEntry { get; set; }

    //======= Row Number 15 ===========
    [Display(Name = "Employee Wise")]
    [ExportColumn(15)]
    public bool? EmployeeWise { get; set; }

    //======= Row Number 16 ===========
    [Display(Name = "Bonus Percent")]
    [ExportColumn(16)]
    public string? BonusPercent { get; set; }

    //======= Row Number 17 ===========
    [Display(Name = "Consider For Income Tax")]
    [ExportColumn(17)]
    public bool? ConsiderForIncomeTax { get; set; }

    //======= Row Number 18 ===========
    [Display(Name = "Deduction From Earning")]
    [ExportColumn(18)]
    public bool? DeductionFromEarning { get; set; }

    //======= Row Number 19 ===========
    [Display(Name = "Exclude Leave")]
    [ExportColumn(19)]
    public bool? ExcludeLeave { get; set; }

    //======= Row Number 20 ===========
    [Display(Name = "Consider For Over Time")]
    [ExportColumn(21)]
    public bool? ConsiderForOverTime { get; set; }

    //======= Row Number 21 ===========
    [Display(Name = "Based On")]
    [ExportColumn(22)]
    public bool? BasedOn { get; set; }


}
#endregion

#region HRMS_SHeadsLookupDto
public class HRMS_SHeadsLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region HRMS_SHeadsDto        
public class HRMS_SHeadsDto
{
        public string ShCode { get; set; } = string.Empty;
        public string ShName { get; set; } = string.Empty;
        public byte ShNature { get; set; }
        public bool ShType { get; set; }
        public bool? ShWorkingDays { get; set; }
        public bool? ShDaysEntry { get; set; }
        public string? ShAcCode { get; set; }
        public string? ShDcCode { get; set; }
        public short? ShCcCode { get; set; }
        public bool? ShEmpWise { get; set; }
        public string ShShortName { get; set; } = string.Empty;
        public decimal? ShMultiFactor { get; set; }
        public bool? ShConsiderForIncometax { get; set; }
        public bool? ShConsiderForIncomtax { get; set; }
        public bool? ShDeductionFromEarning { get; set; }
        public bool? ShExcludeLeave { get; set; }
        public string? ShApplicableDept { get; set; }
        public bool? ShConsiderForOverTime { get; set; }
        public byte? ShHeadType { get; set; }
        public byte? ShPrintOrder { get; set; }
        public bool? ShBasedOn { get; set; }
}
#endregion

#region HRMS_CreateSHeadsDto
public class HRMS_CreateSHeadsDto
{
        public string ShCode { get; set; } = string.Empty;
        public string ShName { get; set; } = string.Empty;
        public byte ShNature { get; set; }
        public bool ShType { get; set; }
        public bool? ShWorkingDays { get; set; }
        public bool? ShDaysEntry { get; set; }
        public string? ShAcCode { get; set; }
        public string? ShDcCode { get; set; }
        public short? ShCcCode { get; set; }
        public bool? ShEmpWise { get; set; }
        public string ShShortName { get; set; } = string.Empty;
        public decimal? ShMultiFactor { get; set; }
        public bool? ShConsiderForIncometax { get; set; }
        public bool? ShConsiderForIncomtax { get; set; }
        public bool? ShDeductionFromEarning { get; set; }
        public bool? ShExcludeLeave { get; set; }
        public string? ShApplicableDept { get; set; }
        public bool? ShConsiderForOverTime { get; set; }
        public byte? ShHeadType { get; set; }
        public byte? ShPrintOrder { get; set; }
        public bool? ShBasedOn { get; set; }
}
#endregion

#region HRMS_UpdateSHeadsDto
public class HRMS_UpdateSHeadsDto
{
    public string ShCode { get; set; } = string.Empty;
    public string ShName { get; set; } = string.Empty;
    public byte ShNature { get; set; }
    public bool ShType { get; set; }
    public bool? ShWorkingDays { get; set; }
    public bool? ShDaysEntry { get; set; }
    public string? ShAcCode { get; set; }
    public string? ShDcCode { get; set; }
    public short? ShCcCode { get; set; }
    public bool? ShEmpWise { get; set; }
    public string ShShortName { get; set; } = string.Empty;
    public decimal? ShMultiFactor { get; set; }
    public bool? ShConsiderForIncometax { get; set; }
    public bool? ShConsiderForIncomtax { get; set; }
    public bool? ShDeductionFromEarning { get; set; }
    public bool? ShExcludeLeave { get; set; }
    public string? ShApplicableDept { get; set; }
    public bool? ShConsiderForOverTime { get; set; }
    public byte? ShHeadType { get; set; }
    public byte? ShPrintOrder { get; set; }
    public bool? ShBasedOn { get; set; }
}
#endregion        