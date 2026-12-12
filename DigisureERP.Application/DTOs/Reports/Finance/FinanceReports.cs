using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.DTOs.Reports.Finance
{
    #region Direct Purchase 

    public class DirectPurchaseReportRequestDto
    {
        public string? DateFrom { get; set; }
        public string? DateTill { get; set; }
        public string? VoucherType { get; set; }
        public int? RenderingType { get; set; }
        public int? ReportCode { get; set; }
    }
    public class DirectPurchaseReportResponseDto
    {
        public string? VoucherNumber { get; set; }
        public string? VoucherDate { get; set; }
        public string? VoucherType { get; set; }

        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? GSTNo { get; set; }

        public string? BillNo { get; set; }
        public string? BillDate { get; set; }

        public string? LedgerCode { get; set; }
        public string? LedgerName { get; set; }

        public decimal TaxableValue { get; set; }
        public decimal CGSTValue { get; set; }
        public decimal SGSTValue { get; set; }
        public decimal IGSTValue { get; set; }
        public decimal TotalValue { get; set; }

        public string? NarrationLine1 { get; set; }
        public string? NarrationLine2 { get; set; }
        public string? NarrationLine3 { get; set; }
    }

    #endregion

    #region Sales Register
    public class SalesRegisterReportResponseDto
    {
        public string? Month { get; set; }
        public string? InvType { get; set; }
        public int? LoadingSlipNo { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? InvDate { get; set; }
        public TimeSpan? InvTime { get; set; }

        public int? AccountingDocNo { get; set; }
        public string? AccountingDocDate { get; set; }

        public int? CustomerCode { get; set; }
        public string? CustomerName { get; set; }
        public string? ShipToPartyName { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? CustomerGSTIN { get; set; }

        public int? MatCodeInv { get; set; }
        public string? MatDesInv { get; set; }
        public string? HSNCODE { get; set; }

        public decimal? DeliveryQty { get; set; }
        public decimal? InvoiceRate { get; set; }
        public decimal? AssblValueInv { get; set; }
        public decimal? Insurance { get; set; }

        public string? CGSTRate { get; set; }
        public string? SGSTRate { get; set; }
        public string? IGSTRate { get; set; }

        public decimal? CGSTAmount { get; set; }
        public decimal? SGSTAmount { get; set; }
        public decimal? IGSTAmount { get; set; }

        public decimal? TCSRate { get; set; }
        public string? TCSAmt { get; set; }

        public decimal? TCS26H { get; set; }

        public decimal? NetValueInvAmt { get; set; }
        public decimal? TotalINVWithTCS { get; set; }

        public string? DeliveryVehicleNo { get; set; }

        public string? StorageLocation { get; set; }
        public string? Batch { get; set; }

        public string? SalesOrderNumber { get; set; }
        public decimal? OrderQty { get; set; }

        public string? MasterAgentName { get; set; }
        public string? GLAccount { get; set; }
        public string? GLDescription { get; set; }
    }
    #endregion

    #region Purchase Register
    public class PurchaseRegisterReportResponseDto
    {
        public string? ReturnMonth { get; set; }
        public string? DocumentType { get; set; }

        public int? GINo { get; set; }
        public string? GIDate { get; set; }

        public int? AccountingDocumentNumber { get; set; }
        public string? AccountingDocumentDate { get; set; }

        public int? PONo { get; set; }
        public string? PODate { get; set; }

        public string? VendorInvoicingPartyCode { get; set; }
        public string? VendorInvoicingPartyName { get; set; }

        public string? VendorInvoiceNumber { get; set; }
        public string? VendorInvoiceDate { get; set; }

        public string? Material { get; set; }
        public string? MaterialDescription { get; set; }

        public decimal? Quantity { get; set; }
        public string? UoM { get; set; }

        public decimal? GrossAmount { get; set; }
        public decimal? Freight { get; set; }
        public decimal? PackingForwarding { get; set; }
        public decimal? TaxableValue { get; set; }

        public decimal? GSTRate { get; set; }

        public decimal? CGST { get; set; }
        public decimal? SGST { get; set; }
        public decimal? IGST { get; set; }

        public decimal? CGSTRCM { get; set; }
        public decimal? SGSTRCM { get; set; }
        public decimal? IGSTRCM { get; set; }

        public decimal? CESSAMOUNT { get; set; }

        public decimal? TotalInvoiceAmount { get; set; }

        public string? VendorGSTINO { get; set; }
        public string? GSTVenClassificationDescription { get; set; }

        public string? State { get; set; }
        public string? HSN_SAC { get; set; }

        public string? MSMEINDICATOR { get; set; }
        public string? BPROLEText { get; set; }

        public string? GLCode { get; set; }
        public string? GLDescription { get; set; }

        public string? PaymentDocument { get; set; }
        public string? PaymentDate { get; set; }
        public decimal? PaymentAmount { get; set; }

        public string? AdvanceDocument { get; set; }
        public string? AdvanceDate { get; set; }
        public decimal? AdvanceAmount { get; set; }
    }

    #endregion

    //#region FreightRegister
    //public class FreightRegisterReportResponseDto
    //{
    //    public string? ReturnMonth { get; set; }
    //    public string? DocumentType { get; set; }

    //    public int? GINo { get; set; }
    //    public string? GIDate { get; set; }

    //    public int? AccountingDocumentNumber { get; set; }
    //    public string? AccountingDocumentDate { get; set; }

    //    public int? PONo { get; set; }
    //    public string? PODate { get; set; }

    //    public string? VendorInvoicingPartyCode { get; set; }
    //    public string? VendorInvoicingPartyName { get; set; }

    //    public string? VendorInvoiceNumber { get; set; }
    //    public string? VendorInvoiceDate { get; set; }

    //    public string? Material { get; set; }
    //    public string? MaterialDescription { get; set; }

    //    public decimal? Quantity { get; set; }
    //    public string? UoM { get; set; }

    //    public decimal? GrossAmount { get; set; }
    //    public decimal? Freight { get; set; }
    //    public decimal? PackingForwarding { get; set; }
    //    public decimal? TaxableValue { get; set; }

    //    public decimal? GSTRate { get; set; }

    //    public decimal? CGST { get; set; }
    //    public decimal? SGST { get; set; }
    //    public decimal? IGST { get; set; }

    //    public decimal? CGSTRCM { get; set; }
    //    public decimal? SGSTRCM { get; set; }
    //    public decimal? IGSTRCM { get; set; }

    //    public decimal? CESSAMOUNT { get; set; }

    //    public decimal? TotalInvoiceAmount { get; set; }

    //    public string? VendorGSTINO { get; set; }
    //    public string? GSTVenClassificationDescription { get; set; }

    //    public string? State { get; set; }
    //    public string? HSN_SAC { get; set; }

    //    public string? MSMEINDICATOR { get; set; }
    //    public string? BPROLEText { get; set; }

    //    public string? GLCode { get; set; }
    //    public string? GLDescription { get; set; }

    //    public string? PaymentDocument { get; set; }
    //    public string? PaymentDate { get; set; }
    //    public decimal? PaymentAmount { get; set; }

    //    public string? AdvanceDocument { get; set; }
    //    public string? AdvanceDate { get; set; }
    //    public decimal? AdvanceAmount { get; set; }
    //}
    //#endregion

    #region Freight Regsiter1
    public class FreightRegisterReportResponseDto1
    {
        public long Srno { get; set; }

        public string? BILL_VERIFICATION_DT { get; set; }

        public string? GI_DATE { get; set; }

        public int? GI_NO { get; set; }

        public string? CODE { get; set; }

        public string? PARTY_NAME { get; set; }

        public string? BILL_NUMBER { get; set; }

        public string? BILL_DATE { get; set; }

        public int? VOUCHER_NO { get; set; }

        public decimal? AMOUNT { get; set; }

        public decimal CGST { get; set; }

        public decimal SGST { get; set; }

        public decimal IGST { get; set; }

        public decimal TOTAL { get; set; }
    }

    #endregion

}
