//==============================Application@DTOs==============================
//== AUTHOR NAME : Nitesh Srivastava
//== CREATE DATE : 10 Aug 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.MATERIAL.Activity;

#region Material_SupItemExportRow
public class Material_SupItemExportRow
{
        [Display(Name = "Si Supp")]
        [ExportColumn(1)]
        public string SiSupp { get; set; } = string.Empty;
    
        [Display(Name = "Si Item")]
        [ExportColumn(2)]
        public string SiItem { get; set; } = string.Empty;
    
        [Display(Name = "Si Rate")]
        [ExportColumn(3)]
        public decimal? SiRate { get; set; }
    
        [Display(Name = "Si Sp Qty")]
        [ExportColumn(4)]
        public decimal? SiSpQty { get; set; }
    
        [Display(Name = "Si Rj Qty")]
        [ExportColumn(5)]
        public decimal? SiRjQty { get; set; }
    
        [Display(Name = "Si Value")]
        [ExportColumn(6)]
        public decimal? SiValue { get; set; }
    
        [Display(Name = "Si Catg")]
        [ExportColumn(7)]
        public string? SiCatg { get; set; }
    
        [Display(Name = "Si Quality")]
        [ExportColumn(8)]
        public short? SiQuality { get; set; }
    
        [Display(Name = "Si Com Rt")]
        [ExportColumn(9)]
        public short? SiComRt { get; set; }
    
        [Display(Name = "Si Com Dl")]
        [ExportColumn(10)]
        public short? SiComDl { get; set; }
    
        [Display(Name = "Si Blist")]
        [ExportColumn(11)]
        public bool SiBlist { get; set; }
    
        [Display(Name = "Si Delay")]
        [ExportColumn(12)]
        public short? SiDelay { get; set; }
    
        [Display(Name = "Si Type")]
        [ExportColumn(13)]
        public short? SiType { get; set; }
    
        [Display(Name = "Si Packet Size")]
        [ExportColumn(14)]
        public decimal? SiPacketSize { get; set; }
    
        [Display(Name = "Si Contract Rate")]
        [ExportColumn(15)]
        public decimal? SiContractRate { get; set; }
    
        [Display(Name = "Si Preffered Vendor")]
        [ExportColumn(16)]
        public bool? SiPrefferedVendor { get; set; }
}
#endregion

#region Material_SupItemLookupDto
public class Material_SupItemLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region Material_SupItemDto        
public class Material_SupItemDto
{
        public string SiSupp { get; set; } = string.Empty;
        public string SiItem { get; set; } = string.Empty;
        public decimal? SiRate { get; set; }
        public decimal? SiSpQty { get; set; }
        public decimal? SiRjQty { get; set; }
        public decimal? SiValue { get; set; }
        public string? SiCatg { get; set; }
        public short? SiQuality { get; set; }
        public short? SiComRt { get; set; }
        public short? SiComDl { get; set; }
        public bool SiBlist { get; set; }
        public short? SiDelay { get; set; }
        public short? SiType { get; set; }
        public decimal? SiPacketSize { get; set; }
        public decimal? SiContractRate { get; set; }
        public bool? SiPrefferedVendor { get; set; }
}
#endregion

#region Material_CreateSupItemDto
public class Material_CreateSupItemDto
{
        public string SiSupp { get; set; } = string.Empty;
        public string SiItem { get; set; } = string.Empty;
        public decimal? SiRate { get; set; }
        public decimal? SiSpQty { get; set; }
        public decimal? SiRjQty { get; set; }
        public decimal? SiValue { get; set; }
        public string? SiCatg { get; set; }
        public short? SiQuality { get; set; }
        public short? SiComRt { get; set; }
        public short? SiComDl { get; set; }
        public bool SiBlist { get; set; }
        public short? SiDelay { get; set; }
        public short? SiType { get; set; }
        public decimal? SiPacketSize { get; set; }
        public decimal? SiContractRate { get; set; }
        public bool? SiPrefferedVendor { get; set; }
}
#endregion

#region Material_UpdateSupItemDto
public class Material_UpdateSupItemDto
{
        public decimal? SiRate { get; set; }
        public decimal? SiSpQty { get; set; }
        public decimal? SiRjQty { get; set; }
        public decimal? SiValue { get; set; }
        public string? SiCatg { get; set; }
        public short? SiQuality { get; set; }
        public short? SiComRt { get; set; }
        public short? SiComDl { get; set; }
        public bool SiBlist { get; set; }
        public short? SiDelay { get; set; }
        public short? SiType { get; set; }
        public decimal? SiPacketSize { get; set; }
        public decimal? SiContractRate { get; set; }
        public bool? SiPrefferedVendor { get; set; }
}
#endregion        