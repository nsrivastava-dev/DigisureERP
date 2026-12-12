//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 11 Aug 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.MATERIAL.Activity;

#region Material_QualityExportRow
public class Material_QualityExportRow
{
        [Display(Name = "Qc Item")]
        [ExportColumn(1)]
        public string QcItem { get; set; } = string.Empty;
    
        [Display(Name = "Qc Param")]
        [ExportColumn(2)]
        public int QcParam { get; set; }
    
        [Display(Name = "Qc Value")]
        [ExportColumn(3)]
        public decimal? QcValue { get; set; }
}
#endregion

#region Material_QualityLookupDto
public class Material_QualityLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region Material_QualityDto        
public class Material_QualityDto
{
        public string QcItem { get; set; } = string.Empty;
        public int QcParam { get; set; }
        public decimal? QcValue { get; set; }
}
#endregion

#region Material_CreateQualityDto
public class Material_CreateQualityDto
{
        public string QcItem { get; set; } = string.Empty;
        public int QcParam { get; set; }
        public decimal? QcValue { get; set; }
}
#endregion

#region Material_UpdateQualityDto
public class Material_UpdateQualityDto
{
        public decimal? QcValue { get; set; }
}
#endregion        