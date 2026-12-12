//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.Material.Master;

#region Material_MGroupExportRow
public class MGroupExportRow
{
    
    [Display(Name = "Main Group Code")]
    [ExportColumn(1)]
    public string? MgCode { get; set; }

    [Display(Name = "Main Group Name")]
    [ExportColumn(2)]
    public string? MgName { get; set; }

    [Display(Name = "Invetory Group")]
    [ExportColumn(3)]
    public string? MgIgroup { get; set; }    
}
#endregion

#region Material_MGroupLookupDto
public class MGroupLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region Material_MGroupDto        
public class MGroupDto
{
        public string MgCode { get; set; } = string.Empty;
        public string MgName { get; set; } = string.Empty;
        public string MgIgroup { get; set; } = string.Empty;
        public string? MgOldCode { get; set; }
        public string? MgAchead { get; set; }
        public string? MgCDetail { get; set; }
        public short? MgCCode { get; set; }
}
#endregion

#region Material_CreateMGroupDto
public class CreateMGroupDto
{
        public string MgCode { get; set; } = string.Empty;
        public string MgName { get; set; } = string.Empty;
        public string MgIgroup { get; set; } = string.Empty;
        public string? MgOldCode { get; set; }
        public string? MgAchead { get; set; }
        public string? MgCDetail { get; set; }
        public short? MgCCode { get; set; }
}
#endregion

#region Material_UpdateMGroupDto
public class UpdateMGroupDto
{
        public string MgName { get; set; } = string.Empty;
        public string MgIgroup { get; set; } = string.Empty;
        public string? MgOldCode { get; set; }
        public string? MgAchead { get; set; }
        public string? MgCDetail { get; set; }
        public short? MgCCode { get; set; }
}
#endregion        