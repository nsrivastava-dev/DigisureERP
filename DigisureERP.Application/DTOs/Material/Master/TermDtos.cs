//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.Material.Master;

#region Material_TermExportRow
public class TermExportRow
{
    [Display(Name = "Code")]
    [ExportColumn(1)]
    public string? TrCode { get; set; }

    [Display(Name = "Name")]
    [ExportColumn(2)]
    public string? TrName { get; set; }

    [Display(Name = "Sequence")]
    [ExportColumn(3)]
    public int? TrSeq { get; set; }
}
#endregion

#region Material_TermLookupDto
public class TermLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region Material_TermDto        
public class TermDto
{
        public string TrCode { get; set; } = string.Empty;
        public string? TrName { get; set; }
        public int? TrSeq { get; set; }
}
#endregion

#region Material_CreateTermDto
public class CreateTermDto
{
        public string TrCode { get; set; } = string.Empty;
        public string? TrName { get; set; }
        public int? TrSeq { get; set; }
}
#endregion

#region Material_UpdateTermDto
public class UpdateTermDto
{
        public string? TrName { get; set; }
        public int? TrSeq { get; set; }
}
#endregion        