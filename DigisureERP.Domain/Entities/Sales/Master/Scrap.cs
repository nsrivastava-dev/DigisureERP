//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Domain.Entities.Sales.Master;
public class Scrap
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