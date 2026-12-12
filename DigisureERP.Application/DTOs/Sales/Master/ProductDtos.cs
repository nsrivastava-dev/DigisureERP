//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.DTOs.Sales.Master;

#region Sales_ProductDto        
public class Sales_ProductDto
{
        public byte PdCode { get; set; }
        public string PdName { get; set; } = string.Empty;
        public decimal? PdAvgRate { get; set; }
        public byte PdType { get; set; }
        public int? PdInternalChallanNo { get; set; }
        public int? PdExternalChallanNo { get; set; }
        public string? PdSaleAcCode { get; set; }
        public string? PdTransferAcCode { get; set; }
        public string? PdQuantity { get; set; }
        public string? PdDefaultStockCode { get; set; }
        public byte? PdDefaultGrade { get; set; }
        public string? PdHsnNo { get; set; }
        public decimal? PdTaxRate { get; set; }
        public string? PdUom { get; set; }
        public bool? PdIsServiceType { get; set; }
        public bool? PdEInvoiceApplicable { get; set; }
        public string? PDSTANDARDREMARK { get; set; }
}
#endregion

#region Sales_CreateProductDto
public class Sales_CreateProductDto
{
        public byte PdCode { get; set; }
        public string PdName { get; set; } = string.Empty;
        public decimal? PdAvgRate { get; set; }
        public byte PdType { get; set; }
        public int? PdInternalChallanNo { get; set; }
        public int? PdExternalChallanNo { get; set; }
        public string? PdSaleAcCode { get; set; }
        public string? PdTransferAcCode { get; set; }
        public string? PdQuantity { get; set; }
        public string? PdDefaultStockCode { get; set; }
        public byte? PdDefaultGrade { get; set; }
        public string? PdHsnNo { get; set; }
        public decimal? PdTaxRate { get; set; }
        public string? PdUom { get; set; }
        public bool? PdIsServiceType { get; set; }
        public bool? PdEInvoiceApplicable { get; set; }
}
#endregion

#region Sales_UpdateProductDto
public class Sales_UpdateProductDto
{
        public string PdName { get; set; } = string.Empty;
        public decimal? PdAvgRate { get; set; }
        public byte PdType { get; set; }
        public int? PdInternalChallanNo { get; set; }
        public int? PdExternalChallanNo { get; set; }
        public string? PdSaleAcCode { get; set; }
        public string? PdTransferAcCode { get; set; }
        public string? PdQuantity { get; set; }
        public string? PdDefaultStockCode { get; set; }
        public byte? PdDefaultGrade { get; set; }
        public string? PdHsnNo { get; set; }
        public decimal? PdTaxRate { get; set; }
        public string? PdUom { get; set; }
        public bool? PdIsServiceType { get; set; }
        public bool? PdEInvoiceApplicable { get; set; }
}
#endregion        