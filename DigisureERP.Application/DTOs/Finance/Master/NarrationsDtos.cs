//==============================Application@DTOs==============================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.Finance.Master;

#region Finance_NarrationsExportRow
public class Finance_NarrationsExportRow
{
        [Display(Name = "N Code")]
        [ExportColumn(1)]
        public int NCode { get; set; }
    
        [Display(Name = "N Ac Code")]
        [ExportColumn(2)]
        public string? NAcCode { get; set; }
    
        [Display(Name = "N C Detail")]
        [ExportColumn(3)]
        public string? NCDetail { get; set; }
    
        [Display(Name = "N C Code")]
        [ExportColumn(4)]
        public short? NCCode { get; set; }
    
        [Display(Name = "N Text1")]
        [ExportColumn(5)]
        public string? NText1 { get; set; }
    
        [Display(Name = "N Text2")]
        [ExportColumn(6)]
        public string? NText2 { get; set; }
    
        [Display(Name = "N Text3")]
        [ExportColumn(7)]
        public string? NText3 { get; set; }
    
        [Display(Name = "N Db Cr")]
        [ExportColumn(8)]
        public bool? NDbCr { get; set; }
    
        [Display(Name = "N Op Bal")]
        [ExportColumn(9)]
        public decimal? NOpBal { get; set; }
    
        [Display(Name = "N Op Qty")]
        [ExportColumn(10)]
        public decimal? NOpQty { get; set; }
    
        [Display(Name = "N Estimate")]
        [ExportColumn(11)]
        public decimal? NEstimate { get; set; }
}
#endregion

#region Finance_NarrationsLookupDto
public class Finance_NarrationsLookupDto
{
    public int? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region Finance_NarrationsDto        
public class Finance_NarrationsDto
{
        public int NCode { get; set; }
        public string? NAcCode { get; set; }
        public string? NCDetail { get; set; }
        public short? NCCode { get; set; }
        public string? NText1 { get; set; }
        public string? NText2 { get; set; }
        public string? NText3 { get; set; }
        public bool? NDbCr { get; set; }
        public decimal? NOpBal { get; set; }
        public decimal? NOpQty { get; set; }
        public decimal? NEstimate { get; set; }
}
#endregion

#region Finance_CreateNarrationsDto
public class Finance_CreateNarrationsDto
{
        public int NCode { get; set; }
        public string? NAcCode { get; set; }
        public string? NCDetail { get; set; }
        public short? NCCode { get; set; }
        public string? NText1 { get; set; }
        public string? NText2 { get; set; }
        public string? NText3 { get; set; }
        public bool? NDbCr { get; set; }
        public decimal? NOpBal { get; set; }
        public decimal? NOpQty { get; set; }
        public decimal? NEstimate { get; set; }
}
#endregion

#region Finance_UpdateNarrationsDto
public class Finance_UpdateNarrationsDto
{
        public string? NAcCode { get; set; }
        public string? NCDetail { get; set; }
        public short? NCCode { get; set; }
        public string? NText1 { get; set; }
        public string? NText2 { get; set; }
        public string? NText3 { get; set; }
        public bool? NDbCr { get; set; }
        public decimal? NOpBal { get; set; }
        public decimal? NOpQty { get; set; }
        public decimal? NEstimate { get; set; }
}
#endregion        