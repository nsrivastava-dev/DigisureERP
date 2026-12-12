//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.Material.Master;

#region Material_ServiceCategoryExportRow
public class ServiceCategoryExportRow
{
    
    [Display(Name = "Service Category Code")]
    [ExportColumn(1)]
    public string? ScCode { get; set; }

    [Display(Name = "Service Category Name")]
    [ExportColumn(2)]
    public string? ScName { get; set; }

    [Display(Name = "Service Category Percent")]
    [ExportColumn(3)]
    public string? ScPercent { get; set; }
    
}
#endregion

#region Material_ServiceCategoryLookupDto
public class ServiceCategoryLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region Material_ServiceCategoryDto        
public class ServiceCategoryDto
{
        public short ScCode { get; set; }
        public string? ScName { get; set; }
        public decimal? ScPercent { get; set; }
}
#endregion

#region Material_CreateServiceCategoryDto
public class CreateServiceCategoryDto
{
        public short ScCode { get; set; }
        public string? ScName { get; set; }
        public decimal? ScPercent { get; set; }
}
#endregion

#region Material_UpdateServiceCategoryDto
public class UpdateServiceCategoryDto
{
        public string? ScName { get; set; }
        public decimal? ScPercent { get; set; }
}
#endregion        