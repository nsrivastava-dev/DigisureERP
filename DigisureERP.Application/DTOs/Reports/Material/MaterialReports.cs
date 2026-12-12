using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.DTOs.Reports.Material
{

    #region Material Purchase Order Details

    public class PurchaseOrderDetailsReportRequestDto
    {
        public string? DateFrom { get; set; }
        public string? DateTill { get; set; }
        public int? OrderType { get; set; }
        public int? RenderingType { get; set; }
        public int? ReportCode { get; set; }
    }
    public class PurchaseOrderDetailsReportResponseDto
    {
        public decimal PurchaseNumber { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public string? Party_Name { get; set; }
        public decimal PurchaseOrderAmount { get; set; }
        public string? Payment_Term_Condition { get; set; }
        public decimal Material_Receipt_Amount { get; set; }
        public decimal Bill_Passed_After_GI { get; set; }
    }

    #endregion



    #region Material Purchase Order LOI

    public class PurchaseOrderLOIReportResponseDto
    {
        public int Order_Type_Code { get; set; }
        public string? Order_Type_Name { get; set; }
        public string? Order_Number { get; set; }
        public DateTime? Order_Date { get; set; }
        public string? LOI_Ref { get; set; }
        public string? Supplier_Code { get; set; }
        public string? Supplier_Name { get; set; }
        public string? Supplier_Address { get; set; }
        public string? Supplier_Contact { get; set; }

    }

    #endregion

    #region Material Contractor Chargeable 
    public class ContractorChargeableReportResponseDto
    {
        public string? IssueDate { get; set; }

        public string? InvoiceNo { get; set; }

        public string? ItemCode { get; set; }

        public string? ItemName { get; set; }

        public string? UOM { get; set; }

        public decimal? Quantity { get; set; }

        public string? ContactorName { get; set; }
    }

    #endregion

    #region Material Indent 
    public class IndentReportResponseDto
    {
        public string? IssueDate { get; set; }

        public string? ItemCode { get; set; }

        public string? ItemName { get; set; }

        public string? UOM { get; set; }

        public decimal? IssuedQuantity { get; set; }

        public decimal? Rate { get; set; }

        public decimal? Amount { get; set; }

        public string? CostCentre { get; set; }
        public string? CostCentreName { get; set; }

        public string? ExpenseIndentBy { get; set; }

        public string? ExpenseName { get; set; }
    }

    #endregion

    #region Material NRGP_RGP
    public class NRGP_RGPReportResponseDto
    {
        public string? Challan_NO { get; set; }
        public string? ChalanDate { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? VendorGSTNo { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? Value { get; set; }
        public string? ReceiptQty { get; set; }
        public string? Balance { get; set; }
        public string? ReceivedDate { get; set; }
        public string? ResponsiblePerson { get; set; }
        public string? NatureOfJob { get; set; }
        public string? Remarks { get; set; }
    }

    #endregion



    #region Material Pending PO
    public class PendingPOReportResponseDto
    {
        public int? PurchaseOrderNumber { get; set; }
        public string? PoType { get; set; }
        public string? PurchaseOrderDate { get; set; }
        public string? DeliveryDate { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public decimal? Freight { get; set; }
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }
        public string? UOM { get; set; }
        public decimal? Qty { get; set; }
        public decimal? BasicRate { get; set; }
        public decimal? BasicCost { get; set; }
        public decimal? ReceiptQty { get; set; }
        public decimal? BalancePOQty { get; set; }
        public string? Indent_No { get; set; }
        public string? Indentor_Code { get; set; }
        public string? Indentor_Name { get; set; }
    }

    #endregion

    #region Material Pending PR
    public class PendingPRReportResponseDto
    {
        public int? ItemNoForPurchaseRequisition { get; set; }
        public string? PurchaseRequisitionNo { get; set; }
        public DateTime? RequisitionDate { get; set; }
        public string? IndentType { get; set; }
        public string? PONo { get; set; }
        public string? ItemCode { get; set; }
        public string? ItemDescription { get; set; }
        public decimal? ReceiptQty { get; set; }
        public decimal? PriceInPR { get; set; }
        public decimal? TotalItemValue { get; set; }
        public decimal? InPoQty { get; set; }
        public decimal? BalanceItemQty { get; set; }
        public string? WBSElement { get; set; }
        public DateTime? ItemDeliveryDate { get; set; }
        public string? Category { get; set; }
        public string? RequistionerName { get; set; }
        public string? ReleaseStatus { get; set; }
        public DateTime? ReleaseDate { get; set; }
    }

    #endregion


    #region Material Receipt Register
    public class ReceiptRegisterReportResponseDto
    {
        public DateTime? ReceiptDate { get; set; }
        public string? MaterialCode { get; set; }
        public string? MaterialDescription { get; set; }
        public string? UOM { get; set; }
        public decimal? Quantity { get; set; }
        public string? PurchaseOrder { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? BillNo { get; set; }
        public DateTime? BillDate { get; set; }
        public string? Department { get; set; }
        public string? Remarks { get; set; }
    }

    #endregion


    #region Material Stock Inventory
    public class StockInventoryReportResponseDto
    {
        public string? Plant { get; set; }
        public string? Material { get; set; }
        public string? MaterialDescription { get; set; }
        public string? Loc { get; set; }
        public string? CategoryName { get; set; }
        public string? DescrOfStorageLoc { get; set; }
    }
    #endregion


    #region Material Stock Ledger Summary
    public class StockLedgerSummaryReportResponseDto
    {
        public DateTime Date { get; set; }
        public decimal OpeningStock { get; set; }
        public decimal OpeningValue { get; set; }
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public decimal ReceivedQuantity { get; set; }
        public decimal ReceivedValue { get; set; }
        public decimal IssueQuantity { get; set; }
        public decimal IssueValue { get; set; }
        public decimal BalanceQuantity { get; set; }
        public decimal BalanceValue { get; set; }
    }
    #endregion


    #region Material Purchase Order Register
    public class PurchaseOrderRegisterReportResponseDto
    {
        public string? PoDate { get; set; }
        public int PoNumber { get; set; }
        public int? IndentNumber { get; set; }
        public string VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string ItemCode { get; set; }
        public string? ItemName { get; set; }
        public string Uom { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? Rate { get; set; }
        public decimal? Discount { get; set; }
        public string? Value { get; set; }
        public string? DeliveryDate { get; set; }
    }

    #endregion


    #region Quotation Comparative Report

    public class QuotationComparativeReportRequestDto
    {
        public string? DateFrom { get; set; }
        public string? DateTill { get; set; }
        public int? IndNo { get; set; }
        public int? DataPeriod { get; set; }
    }

    public class QuotationComparativeReportRowDto
    {
        public int IndNo { get; set; }
        public DateTime? IndDate { get; set; }
        public short IndDataPeriod { get; set; }
        public string? IndCostCode { get; set; }
        public string? IndCostName { get; set; }
        public string? IndIndentor { get; set; }
        public string? IndEmpName { get; set; }

        public int ItemSrNo { get; set; }
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }
        public string? ItemUOM { get; set; }
        public decimal? ItemQty { get; set; }
        public string? ItemSpec { get; set; }

        public string? QuotSupp { get; set; }
        public string? SuppName { get; set; }
        public string? SuppCity { get; set; }
        public string? QuotNo { get; set; }
        public DateTime? QuotDate { get; set; }
        public int? QuotEnqNo { get; set; }
        public short? QuotEnqDataPeriod { get; set; }
        public int QuotNego { get; set; }
        public decimal? QuotQty { get; set; }
        public decimal? QuotARate { get; set; }
        public decimal? QuotDisc { get; set; }
        public decimal? QuotRate { get; set; }
        public decimal? QuotLandingRate { get; set; }
        public decimal? QuotPacking { get; set; }
        public decimal? QuotForwarding { get; set; }
        public decimal? QuotInsurance { get; set; }
        public decimal? QuotFreight { get; set; }
        public decimal? QuotMisc { get; set; }
        public string? QuotDeliveryPeriod { get; set; }
        public string? QuotPaymentPeriod { get; set; }
        public decimal? QuotTot { get; set; }
        public bool QuotCancel { get; set; }
        public decimal? QuotModvat { get; set; }
        public decimal? QuotHigherEdCess { get; set; }
        public decimal? QuotGSTRate { get; set; }
        public int? LastPONo { get; set; }
        public DateTime? LastPODate { get; set; }
        public string? LastPOSuppName { get; set; }
    }

    #endregion


    #region Stock Position Receipt Issue Report

    public class StockPositionReportRequestDto
    {
        public string? DateFrom { get; set; }
        public string? DateTill { get; set; }
    }

    public class StockPositionReportRowDto
    {
        public long SrNo { get; set; }
        public string? InvGroupCode { get; set; }
        public string? InvGroupName { get; set; }
        public string? MainGroupCode { get; set; }
        public string? MainGroupName { get; set; }
        public string? CategoryCode { get; set; }
        public string? CategoryName { get; set; }
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }
        public string? ItemUom { get; set; }
        public decimal AverageRate { get; set; }
        public decimal MinLevel { get; set; }
        public decimal MaxLevel { get; set; }
        public decimal ReorderLevel { get; set; }
        public decimal OpeningQty { get; set; }
        public decimal OpeningAmt { get; set; }
        public decimal ReceiptQty { get; set; }
        public decimal ReceiptAmt { get; set; }
        public decimal IssueQty { get; set; }
        public decimal IssueAmt { get; set; }
        public decimal ClosingQty { get; set; }
        public decimal ClosingAmt { get; set; }
    }

    #endregion


}
