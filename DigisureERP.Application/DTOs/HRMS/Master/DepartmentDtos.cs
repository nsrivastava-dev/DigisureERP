//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 27 Jun 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.HRMS.Master;

#region HRMS_DepartmentExportRow
public class HRMS_DepartmentExportRow
{
    [Display(Name = "Department Code")]
    [ExportColumn(1)]
    public string? DepartmentCode { get; set; }

    [Display(Name = "Department Name")]
    [ExportColumn(2)]
    public string? DepartmentName { get; set; }

    [Display(Name = "Location Code")]
    [ExportColumn(3)]
    public string? LocationCode { get; set; }

    [Display(Name = "Location Name")]
    [ExportColumn(4)]
    public string? LocationName { get; set; }

    [Display(Name = "Head Of Department")]
    [ExportColumn(5)]
    public string? HeadOfDepartment { get; set; }

    [Display(Name = "Man Power")]
    [ExportColumn(6)]
    public int? ManPower { get; set; }
}
#endregion

#region HRMS_DepartmentLookupDto
public class HRMS_DepartmentLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region HRMS_DepartmentDto        
public class HRMS_DepartmentDto
{
    public string DCode { get; set; } = string.Empty;
    public string DName { get; set; } = string.Empty;
    public int? DManpower { get; set; }
    public string? DHead { get; set; }
    public byte? DLocation { get; set; }
    public string? DAcCode { get; set; }
    public string? DDcHead { get; set; }
    public short? DCcCode { get; set; }
    public bool? DPfDebit { get; set; }
    public string? DFinanceDcHead { get; set; }
    public string? LocationName { get; set; }
}
#endregion

#region HRMS_CreateDepartmentDto
public class HRMS_CreateDepartmentDto
{
    public string DCode { get; set; } = string.Empty;
    public string DName { get; set; } = string.Empty;
    public int? DManpower { get; set; }
    public string? DHead { get; set; }
    public byte? DLocation { get; set; }
    public string? DAcCode { get; set; }
    public string? DDcHead { get; set; }
    public short? DCcCode { get; set; }
    public bool? DPfDebit { get; set; }
    public string? DFinanceDcHead { get; set; }
}
#endregion

#region HRMS_UpdateDepartmentDto
public class HRMS_UpdateDepartmentDto
{
    public string DCode { get; set; } = string.Empty;
    public string DName { get; set; } = string.Empty;
    public int? DManpower { get; set; }
    public string? DHead { get; set; }
    public byte? DLocation { get; set; }
    public string? DAcCode { get; set; }
    public string? DDcHead { get; set; }
    public short? DCcCode { get; set; }
    public bool? DPfDebit { get; set; }
    public string? DFinanceDcHead { get; set; }
}
#endregion        

