//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.Material.Master;

#region Material_IGroupExportRow
public class IGroupExportRow
{

    [Display(Name = "Inventory Code")]
    [ExportColumn(1)]
    public string? IgCode { get; set; }

    [Display(Name = "Inventory Name")]
    [ExportColumn(2)]
    public string? IgName { get; set; }

    [Display(Name = "Account Head")]
    [ExportColumn(3)]
    public string? IgAchead { get; set; }

    [Display(Name = "Long Name")]
    [ExportColumn(4)]
    public string? IgLongName { get; set; }
}
#endregion

#region Material_IGroupLookupDto
public class IGroupLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region Material_IGroupDto        
public class IGroupDto
{
        public string IgCode { get; set; } = string.Empty;
        public string IgName { get; set; } = string.Empty;
        public string? IgAchead { get; set; }
        public string? IgLongName { get; set; }
}
#endregion

#region Material_CreateIGroupDto
public class CreateIGroupDto
{
        public string IgCode { get; set; } = string.Empty;
        public string IgName { get; set; } = string.Empty;
        public string? IgAchead { get; set; }
        public string? IgLongName { get; set; }
}
#endregion

#region Material_UpdateIGroupDto
public class UpdateIGroupDto
{
        public string IgName { get; set; } = string.Empty;
        public string? IgAchead { get; set; }
        public string? IgLongName { get; set; }
}
#endregion        