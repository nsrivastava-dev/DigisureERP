//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.HRMS.Master;

#region HRMS_LeaveRulesExportRow
public class HRMS_LeaveRulesExportRow
{
    //======= Row Number 1 ===========
    [Display(Name = "Category")]
    [ExportColumn(1)]
    public string? Category { get; set; }

    //======= Row Number 2 ===========
    [Display(Name = "Leave")]
    [ExportColumn(2)]    
    public string Leave { get; set; } = string.Empty;

    //======= Row Number 3 ===========
    [Display(Name = "Max Leave")]
    [ExportColumn(3)]
    public short MaxLeave { get; set; }


    //======= Row Number 4 ===========
    [Display(Name = "Interval")]
    [ExportColumn(4)]
    public short Interval { get; set; }


    //======= Row Number 5 ===========
    [Display(Name = "Working")]
    [ExportColumn(5)]
    public bool Working { get; set; }


    //======= Row Number 6 ===========
    [Display(Name = "Carry")]
    [ExportColumn(6)]
    public bool? Carry { get; set; }


    //======= Row Number 7 ===========
    [Display(Name = "Excess")]
    [ExportColumn(7)]
    public bool? Excess { get; set; }


    //======= Row Number 8 ===========
    [Display(Name = "Encash")]
    [ExportColumn(8)]
    public bool? Encash { get; set; }


    //======= Row Number 9 ===========
    [Display(Name = "Expiry Date")]
    [ExportColumn(9)]
    public DateTime? ExpiryDate { get; set; }


    //======= Row Number 10 ===========
    [Display(Name = "CR Before")]
    [ExportColumn(10)]
    public bool? CRBefore { get; set; }


    //======= Row Number 11 ===========
    [Display(Name = "Start Active")]
    [ExportColumn(11)]
    public DateTime? StartActive { get; set; }


    //======= Row Number 12 ===========
    [Display(Name = "Max CF")]
    [ExportColumn(12)]
    public short? MaxCF { get; set; }

}
#endregion

#region HRMS_LeaveRulesLookupDto
public class HRMS_LeaveRulesLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region HRMS_LeaveRulesDto        
public class HRMS_LeaveRulesDto
{
    public string LrCategory { get; set; } = string.Empty;
    public string LrLeave { get; set; } = string.Empty;
    public short LrMax { get; set; }
    public short LrInterval { get; set; }
    public bool LrWorking { get; set; }
    public bool? LrCarry { get; set; }
    public bool? LrExcess { get; set; }
    public bool? LrEncash { get; set; }
    public DateTime? LrExpDate { get; set; }
    public bool? LrCrBefore { get; set; }
    public DateTime? LrStartActive { get; set; }
    public short? LrMaxCf { get; set; }
    public string LeaveHeadName { get; set; } = string.Empty;
    public string LeaveCategoryName { get; set; } = string.Empty;
}
#endregion

#region HRMS_CreateLeaveRulesDto
public class HRMS_CreateLeaveRulesDto
{
        public string LrCategory { get; set; } = string.Empty;
        public string LrLeave { get; set; } = string.Empty;
        public short LrMax { get; set; }
        public short LrInterval { get; set; }
        public bool LrWorking { get; set; }
        public bool? LrCarry { get; set; }
        public bool? LrExcess { get; set; }
        public bool? LrEncash { get; set; }
        public DateTime? LrExpDate { get; set; }
        public bool? LrCrBefore { get; set; }
        public DateTime? LrStartActive { get; set; }
        public short? LrMaxCf { get; set; }
}
#endregion

#region HRMS_UpdateLeaveRulesDto
public class HRMS_UpdateLeaveRulesDto
{
    public string LrCategory { get; set; } = string.Empty;
    public string LrLeave { get; set; } = string.Empty;
    public short LrMax { get; set; }
    public short LrInterval { get; set; }
    public bool LrWorking { get; set; }
    public bool? LrCarry { get; set; }
    public bool? LrExcess { get; set; }
    public bool? LrEncash { get; set; }
    public DateTime? LrExpDate { get; set; }
    public bool? LrCrBefore { get; set; }
    public DateTime? LrStartActive { get; set; }
    public short? LrMaxCf { get; set; }
}
#endregion        