//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.HRMS.Master;

#region HRMS_ShiftExportRow
public class HRMS_ShiftExportRow
{
    [Display(Name = "Shift Code")]
    [ExportColumn(1)]
    public string? ShiftCode { get; set; }

    [Display(Name = "Shift Name")]
    [ExportColumn(2)]
    public string? ShiftName { get; set; }

    [Display(Name = "Shift Start")]
    [ExportColumn(3)]
    public short StartStart { get; set; }

    [Display(Name = "Shift End")]
    [ExportColumn(4)]
    public short StartEnd { get; set; }

    [Display(Name = "Break Start")]
    [ExportColumn(5)]
    public short? BreakStart { get; set; }

    [Display(Name = "Break End")]
    [ExportColumn(6)]
    public short? BreakEnd { get; set; }

    [Display(Name = "General Shift")]
    [ExportColumn(7)]
    public bool? GeneralShift { get; set; }

    [Display(Name = "Next Shift")]
    [ExportColumn(8)]
    public string? NextShift { get; set; }

    [Display(Name = "Break Applicable")]
    [ExportColumn(9)]
    public bool? BreakApplicable { get; set; }
}
#endregion

#region HRMS_ShiftLookupDto
public class HRMS_ShiftLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region HRMS_ShiftDto        
public class HRMS_ShiftDto
{
        public string StCode { get; set; } = string.Empty;
        public string StName { get; set; } = string.Empty;
        public short StStart { get; set; }
        public short StEnd { get; set; }
        public short? StBreakStart { get; set; }
        public short? StBreakEnd { get; set; }
        public bool? StGeneralShift { get; set; }
        public string? StNextShift { get; set; }
        public bool? StBreakApplicable { get; set; }
}
#endregion

#region HRMS_CreateShiftDto
public class HRMS_CreateShiftDto
{
        public string StCode { get; set; } = string.Empty;
        public string StName { get; set; } = string.Empty;
        public short StStart { get; set; }
        public short StEnd { get; set; }
        public short? StBreakStart { get; set; }
        public short? StBreakEnd { get; set; }
        public bool? StGeneralShift { get; set; }
        public string? StNextShift { get; set; }
        public bool? StBreakApplicable { get; set; }
}
#endregion

#region HRMS_UpdateShiftDto
public class HRMS_UpdateShiftDto
{
    public string StCode { get; set; } = string.Empty;
    public string StName { get; set; } = string.Empty;
    public short StStart { get; set; }
    public short StEnd { get; set; }
    public short? StBreakStart { get; set; }
    public short? StBreakEnd { get; set; }
    public bool? StGeneralShift { get; set; }
    public string? StNextShift { get; set; }
    public bool? StBreakApplicable { get; set; }
}
#endregion        