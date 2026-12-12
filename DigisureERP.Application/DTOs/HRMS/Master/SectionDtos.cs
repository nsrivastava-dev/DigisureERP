//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 27 Jun 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.HRMS.Master;

#region HRMS_SectionExportRow
public class HRMS_SectionExportRow
{
    [Display(Name = "Section Code")]
    [ExportColumn(1)]
    public string? SCode { get; set; }

    [Display(Name = "Section Name")]
    [ExportColumn(2)]
    public string? SName { get; set; }

    [Display(Name = "Departmen Name")]
    [ExportColumn(3)]
    public string? SDepartment { get; set; }

    [Display(Name = "Man Power")]
    [ExportColumn(4)]
    public int? SManpower { get; set; }

    [Display(Name = "Festival Not Allowed")]
    [ExportColumn(5)]
    public bool? SFestivalNotAllowed { get; set; }
}
#endregion

#region HRMS_SectionLookupDto
public class HRMS_SectionLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion


#region HRMS_SectionDto        
public class HRMS_SectionDto
{
        public string SCode { get; set; } = string.Empty;
        public string? SName { get; set; }
        public string? SDepartment { get; set; }
        public int? SManpower { get; set; }
        public bool? SFestivalNotAllowed { get; set; }
        public string? DepartmentName { get; set; }    
}
#endregion

#region HRMS_CreateSectionDto
public class HRMS_CreateSectionDto
{
        public string SCode { get; set; } = string.Empty;
        public string? SName { get; set; }
        public string? SDepartment { get; set; }
        public int? SManpower { get; set; }
        public bool? SFestivalNotAllowed { get; set; }
}
#endregion

#region HRMS_UpdateSectionDto
public class HRMS_UpdateSectionDto
{
    public string SCode { get; set; } = string.Empty;
    public string? SName { get; set; }
    public string? SDepartment { get; set; }
    public int? SManpower { get; set; }
    public bool? SFestivalNotAllowed { get; set; }
}
#endregion        