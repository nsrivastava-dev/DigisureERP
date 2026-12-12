//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 27 Jun 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.HRMS.Master;

#region HRMS_CategoryExportRow
public class HRMS_CategoryExportRow
{
    //======= Row Number 1 ===========
    [Display(Name = "Category Code")]
    [ExportColumn(1)]
    public string? CategoryCode { get; set; }

    //======= Row Number 2 ===========
    [Display(Name = "Category Name")]
    [ExportColumn(2)]
    public string? CategoryName { get; set; }

    //======= Row Number 3 ===========
    [Display(Name = "Man Power")]
    [ExportColumn(3)]
    public int? ManPower { get; set; }

    //======= Row Number 4 ===========
    [Display(Name = "Minimum Experiance")]
    [ExportColumn(4)]
    public int? MinimumExperiance { get; set; }

    //======= Row Number 5 ===========
    [Display(Name = "Ideal Experiance")]
    [ExportColumn(5)]
    public int? IdealExperiance { get; set; }

    //======= Row Number 6 ===========
    [Display(Name = "Professional Experiance")]
    [ExportColumn(6)]
    public int? ProfessionalExperiance { get; set; }

    //======= Row Number 7 ===========
    [Display(Name = "PF Limit Flag")]
    [ExportColumn(7)]
    public bool? PFLimitFlag { get; set; }

    //======= Row Number 8 ===========
    [Display(Name = "Daily Paid")]
    [ExportColumn(8)]
    public bool? DailyPaid { get; set; }

    //======= Row Number 9 ===========
    [Display(Name = "Daily Paid Rate")]
    [ExportColumn(9)]
    public decimal? DailyPaidRate { get; set; }

    //======= Row Number 10 ===========
    [Display(Name = "No Holiday On Rest")]
    [ExportColumn(10)]
    public bool? NoHolidayOnRest { get; set; }

    //======= Row Number 11 ===========
    [Display(Name = "PF Amount")]
    [ExportColumn(11)]
    public decimal? PFAmount { get; set; }

    //======= Row Number 12 ===========
    [Display(Name = "Bonus Percent")]
    [ExportColumn(12)]
    public decimal? BonusPercent { get; set; }
}
#endregion

#region HRMS_CategoryLookupDto
public class HRMS_CategoryLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region HRMS_CategoryDto        
public class HRMS_CategoryDto
{
        public string CCode { get; set; } = string.Empty;
        public string? CName { get; set; }
        public int? CManpower { get; set; }
        public byte? CExpMin { get; set; }
        public byte? CExpIdeal { get; set; }
        public byte? CExpPref { get; set; }
        public bool? CPfLimitFlag { get; set; }
        public bool? CDailyPaid { get; set; }
        public decimal? CDailyPaidRate { get; set; }
        public bool? CNoHolidayOnRest { get; set; }
        public decimal? CPfAmount { get; set; }
        public decimal? CBonusPercent { get; set; }
}
#endregion

#region HRMS_CreateCategoryDto
public class HRMS_CreateCategoryDto
{
        public string CCode { get; set; } = string.Empty;
        public string? CName { get; set; }
        public int? CManpower { get; set; }
        public byte? CExpMin { get; set; }
        public byte? CExpIdeal { get; set; }
        public byte? CExpPref { get; set; }
        public bool? CPfLimitFlag { get; set; }
        public bool? CDailyPaid { get; set; }
        public decimal? CDailyPaidRate { get; set; }
        public bool? CNoHolidayOnRest { get; set; }
        public decimal? CPfAmount { get; set; }
        public decimal? CBonusPercent { get; set; }
}
#endregion

#region HRMS_UpdateCategoryDto
public class HRMS_UpdateCategoryDto
{
        public string CCode { get; set; } = string.Empty;
        public string? CName { get; set; }
        public int? CManpower { get; set; }
        public byte? CExpMin { get; set; }
        public byte? CExpIdeal { get; set; }
        public byte? CExpPref { get; set; }
        public bool? CPfLimitFlag { get; set; }
        public bool? CDailyPaid { get; set; }
        public decimal? CDailyPaidRate { get; set; }
        public bool? CNoHolidayOnRest { get; set; }
        public decimal? CPfAmount { get; set; }
        public decimal? CBonusPercent { get; set; }
}
#endregion        