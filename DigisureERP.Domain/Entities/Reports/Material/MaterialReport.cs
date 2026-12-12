using DigisureERP.Domain.Entities.Finance.Master;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Domain.Entities.Reports.Material
{

    #region PO Detail

    public class PODetailReportResponse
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



    #region PO LOI
    public class POLOIReportResponse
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



    #region Contractor Chargeable
    public class ContractorChargeableReportResponse
    {
        public DateTime? IssueDate { get; set; }

        public string? InvoiceNo { get; set; }

        public string? ItemCode { get; set; }

        public string? ItemName { get; set; }

        public string? UOM { get; set; }

        public decimal? Quantity { get; set; }

        public string? ContactorName { get; set; }
    }

    #endregion



    #region Material Indent 

    public class IndentReportResponse
    {
        public DateTime? IssueDate { get; set; }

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
    public class NRGP_RGPReportResponse
    {
        public string? Challan_NO { get; set; }
        public DateTime? ChalanDate { get; set; }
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
    public class PendingPOReportResponse
    {
        public string? PurchaseOrderNumber { get; set; }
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
    public class PendingPRReportResponse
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
    public class ReceiptRegisterReportResponse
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
    public class StockInventoryReportResponse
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
    public class StockLedgerSummaryReportResponse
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


    #region Purchase Order Register
    public class PurchaseOrderRegisterReportResponse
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




    }
