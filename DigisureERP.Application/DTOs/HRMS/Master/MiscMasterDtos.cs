//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 27 Jun 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.HRMS.Master;

#region HRMS_MiscMasterExportRow
public class HRMS_MiscMasterExportRow
{
    //======= Row Number 1 ===========
    [Display(Name = "Misc Master Code")]
    [ExportColumn(1)]
    public string? MiscMasterCode { get; set; }


    //======= Row Number 2 ===========
    [Display(Name = "Misc Master Name")]
    [ExportColumn(2)]
    public string? MiscMasterName { get; set; }


    //======= Row Number 3 ===========
    [Display(Name = "Misc Master Type")]
    [ExportColumn(3)]
    public byte MiscMasterType { get; set; }


    //======= Row Number 4 ===========
    [Display(Name = "Misc Master Fare")]
    [ExportColumn(4)]
    public decimal? MiscMasterFare { get; set; }
}
#endregion

#region HRMS_MiscMasterLookupDto
public class HRMS_MiscMasterLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region HRMS_MiscMasterDto        
public class HRMS_MiscMasterDto
{
    public string MsCode { get; set; } = string.Empty;
    public string MsName { get; set; } = string.Empty;
    public byte MsType { get; set; }
    public decimal? MsFare { get; set; }
}
#endregion

#region HRMS_CreateMiscMasterDto
public class HRMS_CreateMiscMasterDto
{
    public string MsCode { get; set; } = string.Empty;
    public string MsName { get; set; } = string.Empty;
    public byte MsType { get; set; }
    public decimal? MsFare { get; set; }
}
#endregion

#region HRMS_UpdateMiscMasterDto
public class HRMS_UpdateMiscMasterDto
{
    public string MsCode { get; set; } = string.Empty;
    public string MsName { get; set; } = string.Empty;
    public byte MsType { get; set; }
    public decimal? MsFare { get; set; }
}
#endregion        