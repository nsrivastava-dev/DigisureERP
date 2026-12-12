//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.Material.Master;

#region StatesExportRow
public class StatesExportRow
{
    
    [Display(Name = "State Code")]
    [ExportColumn(1)]
    public string? StCode { get; set; }

    [Display(Name = "State Name")]
    [ExportColumn(2)]
    public string? StName { get; set; }

}
#endregion

#region StatesLookupDto
public class StatesLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region StatesDto        
public class StatesDto
{
        public short StCode { get; set; }
        public string? StName { get; set; }
}
#endregion

#region Material_CreateStatesDto
public class CreateStatesDto
{
        public short StCode { get; set; }
        public string? StName { get; set; }
}
#endregion

#region Material_UpdateStatesDto
public class UpdateStatesDto
{
        public string? StName { get; set; }
}
#endregion        