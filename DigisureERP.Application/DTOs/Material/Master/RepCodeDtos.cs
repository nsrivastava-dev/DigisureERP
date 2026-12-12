//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.Material.Master;

#region Material_RepCodeExportRow
public class RepCodeExportRow
{
    [Display(Name = "Name")]
    [ExportColumn(1)]
    public string? RpName { get; set; }

    [Display(Name = "Description")]
    [ExportColumn(2)]
    public string? RpDesc { get; set; }

    [Display(Name = "Additional")]
    [ExportColumn(3)]
    public string? RpAdnl { get; set; }
}
#endregion

#region Material_RepCodeLookupDto
public class RepCodeLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region Material_RepCodeDto        
public class RepCodeDto
{
        public int RpCode { get; set; }
        public string RpName { get; set; } = string.Empty;
        public string? RpDesc { get; set; }
        public string? RpAdnl { get; set; }
}
#endregion

#region Material_CreateRepCodeDto
public class CreateRepCodeDto
{
        public int RpCode { get; set; }
        public string RpName { get; set; } = string.Empty;
        public string? RpDesc { get; set; }
        public string? RpAdnl { get; set; }
}
#endregion

#region Material_UpdateRepCodeDto
public class UpdateRepCodeDto
{
        public string RpName { get; set; } = string.Empty;
        public string? RpDesc { get; set; }
        public string? RpAdnl { get; set; }
}
#endregion        