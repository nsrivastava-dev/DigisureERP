//==============================Application@DTOs==============================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.Finance.Master;

#region Finance_FaLocationExportRow
public class Finance_FaLocationExportRow
{
        [Display(Name = "L Code")]
        [ExportColumn(1)]
        public byte LCode { get; set; }
    
        [Display(Name = "L Name")]
        [ExportColumn(2)]
        public string? LName { get; set; }
}
#endregion

#region Finance_FaLocationLookupDto
public class Finance_FaLocationLookupDto
{
    public int? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region Finance_FaLocationDto        
public class Finance_FaLocationDto
{
        public byte LCode { get; set; }
        public string? LName { get; set; }
}
#endregion

#region Finance_CreateFaLocationDto
public class Finance_CreateFaLocationDto
{
        public byte LCode { get; set; }
        public string? LName { get; set; }
}
#endregion

#region Finance_UpdateFaLocationDto
public class Finance_UpdateFaLocationDto
{
        public string? LName { get; set; }
}
#endregion        