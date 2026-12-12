//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.DTOs.Sales.Master;

#region Sales_ScrapDto        
public class Sales_ScrapDto
{
        public string ScCode { get; set; } = string.Empty;
        public string ScName { get; set; } = string.Empty;
        public decimal? ScNormalOpeningQty { get; set; }
        public decimal? ScModvatOpeningQty { get; set; }
        public decimal? ScNormalOpeningAmt { get; set; }
        public decimal? ScModvatOpeningAmt { get; set; }
        public string? ScUom { get; set; }
        public bool? ScTcsApply { get; set; }
        public string? ScAcCode { get; set; }
        public string? ScDtlCode { get; set; }
        public short? ScCcCode { get; set; }
        public bool? ScStockItem { get; set; }
        public string? ScHsnNo { get; set; }
        public decimal? ScSgstPercent { get; set; }
        public decimal? ScCgstPercent { get; set; }
        public decimal? ScIgstPercent { get; set; }
}
#endregion

#region Sales_CreateScrapDto
public class Sales_CreateScrapDto
{
        public string ScCode { get; set; } = string.Empty;
        public string ScName { get; set; } = string.Empty;
        public decimal? ScNormalOpeningQty { get; set; }
        public decimal? ScModvatOpeningQty { get; set; }
        public decimal? ScNormalOpeningAmt { get; set; }
        public decimal? ScModvatOpeningAmt { get; set; }
        public string? ScUom { get; set; }
        public bool? ScTcsApply { get; set; }
        public string? ScAcCode { get; set; }
        public string? ScDtlCode { get; set; }
        public short? ScCcCode { get; set; }
        public bool? ScStockItem { get; set; }
        public string? ScHsnNo { get; set; }
        public decimal? ScSgstPercent { get; set; }
        public decimal? ScCgstPercent { get; set; }
        public decimal? ScIgstPercent { get; set; }
}
#endregion

#region Sales_UpdateScrapDto
public class Sales_UpdateScrapDto
{
        public string ScName { get; set; } = string.Empty;
        public decimal? ScNormalOpeningQty { get; set; }
        public decimal? ScModvatOpeningQty { get; set; }
        public decimal? ScNormalOpeningAmt { get; set; }
        public decimal? ScModvatOpeningAmt { get; set; }
        public string? ScUom { get; set; }
        public bool? ScTcsApply { get; set; }
        public string? ScAcCode { get; set; }
        public string? ScDtlCode { get; set; }
        public short? ScCcCode { get; set; }
        public bool? ScStockItem { get; set; }
        public string? ScHsnNo { get; set; }
        public decimal? ScSgstPercent { get; set; }
        public decimal? ScCgstPercent { get; set; }
        public decimal? ScIgstPercent { get; set; }
}
#endregion        