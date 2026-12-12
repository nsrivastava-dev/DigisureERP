//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 26 Jun 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.HRMS.Master;

#region HRMS_LocationExportRow
public class HRMS_LocationExportRow
{
    //======= Row Number 1 ===========
    [Display(Name = "Location Code")]
    [ExportColumn(1)]
    public int? LocationCode { get; set; }


    //======= Row Number 2 ===========
    [Display(Name = "Location Name")]
    [ExportColumn(2)]
    public string LocationName { get; set; }


    //======= Row Number 3 ===========
    [Display(Name = "Man Power")]
    [ExportColumn(3)]
    public int? ManPower { get; set; }
}
#endregion

#region HRMS_LocationLookupDto
public class HRMS_LocationLookupDto
{
    public int? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region HRMS_LocationDto        
public class HRMS_LocationDto
{
        public int LCode { get; set; }
        public string LName { get; set; } = string.Empty;
        public int? LManpower { get; set; }
}
#endregion

#region HRMS_CreateLocationDto
public class HRMS_CreateLocationDto
{
    public int LCode { get; set; }
    public string LName { get; set; } = string.Empty;
    public int? LManpower { get; set; }
}
#endregion

#region HRMS_UpdateLocationDto
public class HRMS_UpdateLocationDto
{
    public int LCode { get; set; }
    public string LName { get; set; } = string.Empty;
    public int? LManpower { get; set; }
}
#endregion        