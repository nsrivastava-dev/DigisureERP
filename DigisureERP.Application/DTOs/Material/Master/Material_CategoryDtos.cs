//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.Material.Master;

#region Material_CategoryExportRow
public class Material_CategoryExportRow
{
    
    [Display(Name = "Category Code")]
    [ExportColumn(1)]
    public string? CgCode { get; set; }

    [Display(Name = "Category Name")]
    [ExportColumn(2)]
    public string? CgName { get; set; }

    [Display(Name = "Main Group")]
    [ExportColumn(3)]
    public string? CgMgroup { get; set; }
    
}
#endregion

#region Material_CategoryLookupDto
public class Material_CategoryLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region Material_CategoryDto        
public class Material_CategoryDto
{
        public string CgCode { get; set; } = string.Empty;
        public string? CgName { get; set; }
        public string CgMgroup { get; set; } = string.Empty;
        public string? CgOldCode { get; set; }
        public string? CgAchead { get; set; }
        public string? CgDtlCode { get; set; }
        public short? CgCcCode { get; set; }
        public string? CgConsumptionAcCode { get; set; }
}
#endregion

#region Material_CreateCategoryDto
public class Material_CreateCategoryDto
{
        public string CgCode { get; set; } = string.Empty;
        public string? CgName { get; set; }
        public string CgMgroup { get; set; } = string.Empty;
        public string? CgOldCode { get; set; }
        public string? CgAchead { get; set; }
        public string? CgDtlCode { get; set; }
        public short? CgCcCode { get; set; }
        public string? CgConsumptionAcCode { get; set; }
}
#endregion

#region Material_UpdateCategoryDto
public class Material_UpdateCategoryDto
{
        public string? CgName { get; set; }
        public string CgMgroup { get; set; } = string.Empty;
        public string? CgOldCode { get; set; }
        public string? CgAchead { get; set; }
        public string? CgDtlCode { get; set; }
        public short? CgCcCode { get; set; }
        public string? CgConsumptionAcCode { get; set; }
}
#endregion        