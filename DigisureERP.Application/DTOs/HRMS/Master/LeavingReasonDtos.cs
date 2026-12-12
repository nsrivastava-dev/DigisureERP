//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.HRMS.Master;

#region HRMS_LeavingReasonExportRow
public class HRMS_LeavingReasonExportRow
{
    //======= Row Number 1 ===========
    [Display(Name = "Leaving Reason Code")]
    [ExportColumn(1)]
    public string? LeavingReasonCode { get; set; }


    //======= Row Number 2 ===========
    [Display(Name = "Leaving Reason Name")]
    [ExportColumn(2)]
    public string? LeavingReasonName { get; set; }
}
#endregion

#region HRMS_LeavingReasonLookupDto
public class HRMS_LeavingReasonLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region HRMS_LeavingReasonDto        
public class HRMS_LeavingReasonDto
{
        public string LvCode { get; set; } = string.Empty;
        public string? LvName { get; set; }
}
#endregion

#region HRMS_CreateLeavingReasonDto
public class HRMS_CreateLeavingReasonDto
{
        public string LvCode { get; set; } = string.Empty;
        public string? LvName { get; set; }
}
#endregion

#region HRMS_UpdateLeavingReasonDto
public class HRMS_UpdateLeavingReasonDto
{
    public string LvCode { get; set; } = string.Empty;
    public string? LvName { get; set; }
}
#endregion        