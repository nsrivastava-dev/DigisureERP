//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.HRMS.Master;

#region HRMS_LHeadsExportRow
public class HRMS_LHeadsExportRow
{
    //======= Row Number 1 ===========
    [Display(Name = "Leave Head Code")]
    [ExportColumn(1)]
    public string? LeaveHeadCode { get; set; }


    //======= Row Number 2 ===========
    [Display(Name = "Leave Head Name")]
    [ExportColumn(2)]
    public string? LeaveHeadName { get; set; }


    //======= Row Number 3 ===========
    [Display(Name = "Half Day")]
    [ExportColumn(3)]
    public bool HalfDay { get; set; }


    //======= Row Number 4 ===========
    [Display(Name = "Mark Rest")]
    [ExportColumn(4)]
    public bool? MarkRest { get; set; }
}
#endregion

#region HRMS_LHeadsLookupDto
public class HRMS_LHeadsLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region HRMS_LHeadsDto        
public class HRMS_LHeadsDto
{
        public string LhCode { get; set; } = string.Empty;
        public string LhName { get; set; } = string.Empty;
        public bool LhHalfDay { get; set; }
        public bool? LhMarkRest { get; set; }
}
#endregion

#region HRMS_CreateLHeadsDto
public class HRMS_CreateLHeadsDto
{
        public string LhCode { get; set; } = string.Empty;
        public string LhName { get; set; } = string.Empty;
        public bool LhHalfDay { get; set; }
        public bool? LhMarkRest { get; set; }
}
#endregion

#region HRMS_UpdateLHeadsDto
public class HRMS_UpdateLHeadsDto
{
    public string LhCode { get; set; } = string.Empty;
    public string LhName { get; set; } = string.Empty;
    public bool LhHalfDay { get; set; }
    public bool? LhMarkRest { get; set; }
}
#endregion        