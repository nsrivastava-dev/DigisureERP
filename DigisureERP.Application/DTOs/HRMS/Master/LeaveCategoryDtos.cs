//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.HRMS.Master;

#region HRMS_LeaveCategoryExportRow
public class HRMS_LeaveCategoryExportRow
{
    //======= Row Number 1 ===========
    [Display(Name = "Leave Category Code")]
    [ExportColumn(1)]
    public string? LeaveCategoryCode { get; set; }


    //======= Row Number 2 ===========
    [Display(Name = "Leave Category Name")]
    [ExportColumn(2)]
    public string? LeaveCategoryName { get; set; }


    //======= Row Number 3 ===========
    [Display(Name = "Sick Leave Not Allowed")]
    [ExportColumn(3)]
    public bool? SickLeaveNotAllowed { get; set; }
}
#endregion

#region HRMS_LeaveCategoryLookupDto
public class HRMS_LeaveCategoryLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region HRMS_LeaveCategoryDto        
public class HRMS_LeaveCategoryDto
{
        public string LcCode { get; set; } = string.Empty;
        public string LcName { get; set; } = string.Empty;
        public bool? LcSlNotAllow { get; set; }
}
#endregion

#region HRMS_CreateLeaveCategoryDto
public class HRMS_CreateLeaveCategoryDto
{
        public string LcCode { get; set; } = string.Empty;
        public string LcName { get; set; } = string.Empty;
        public bool? LcSlNotAllow { get; set; }
}
#endregion

#region HRMS_UpdateLeaveCategoryDto
public class HRMS_UpdateLeaveCategoryDto
{
    public string LcCode { get; set; } = string.Empty;
    public string LcName { get; set; } = string.Empty;
    public bool? LcSlNotAllow { get; set; }
}
#endregion        