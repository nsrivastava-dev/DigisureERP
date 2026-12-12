//==============================Application@DTOs==============================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.Finance.Master;

#region Finance_FaBlockExportRow
public class Finance_FaBlockExportRow
{
        [Display(Name = "Fb Code")]
        [ExportColumn(1)]
        public byte FbCode { get; set; }
    
        [Display(Name = "Fb Name")]
        [ExportColumn(2)]
        public string? FbName { get; set; }
    
        [Display(Name = "Fb Rate1")]
        [ExportColumn(3)]
        public decimal? FbRate1 { get; set; }
    
        [Display(Name = "Fb Rate2")]
        [ExportColumn(4)]
        public decimal? FbRate2 { get; set; }
    
        [Display(Name = "Fb Rate3")]
        [ExportColumn(5)]
        public decimal? FbRate3 { get; set; }
    
        [Display(Name = "Fb Rate4")]
        [ExportColumn(6)]
        public decimal? FbRate4 { get; set; }
    
        [Display(Name = "Fb Rate5")]
        [ExportColumn(7)]
        public decimal? FbRate5 { get; set; }
}
#endregion

#region Finance_FaBlockLookupDto
public class Finance_FaBlockLookupDto
{
    public int? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region Finance_FaBlockDto        
public class Finance_FaBlockDto
{
        public byte FbCode { get; set; }
        public string? FbName { get; set; }
        public decimal? FbRate1 { get; set; }
        public decimal? FbRate2 { get; set; }
        public decimal? FbRate3 { get; set; }
        public decimal? FbRate4 { get; set; }
        public decimal? FbRate5 { get; set; }
}
#endregion

#region Finance_CreateFaBlockDto
public class Finance_CreateFaBlockDto
{
        public byte FbCode { get; set; }
        public string? FbName { get; set; }
        public decimal? FbRate1 { get; set; }
        public decimal? FbRate2 { get; set; }
        public decimal? FbRate3 { get; set; }
        public decimal? FbRate4 { get; set; }
        public decimal? FbRate5 { get; set; }
}
#endregion

#region Finance_UpdateFaBlockDto
public class Finance_UpdateFaBlockDto
{
        public string? FbName { get; set; }
        public decimal? FbRate1 { get; set; }
        public decimal? FbRate2 { get; set; }
        public decimal? FbRate3 { get; set; }
        public decimal? FbRate4 { get; set; }
        public decimal? FbRate5 { get; set; }
}
#endregion        