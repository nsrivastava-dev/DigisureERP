using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.DTOs.Reports.Sales
{

    #region SIR Register
    
    public class SIRRegisterReportRequestDto
    {
        public string? DateFrom { get; set; }
        public string? DateTill { get; set; }
        public string? StockDate { get; set; }
        public byte? ProductCode { get; set; }
        public string? TaxInvoiceNumber { get; set; }
        public int? ProductType { get; set; }
        public int? RenderingType { get; set; }
        public int? ReportCode { get; set; }
        public string? PartyCode { get; set; }
        public string? InvoiceDate { get; set; }
        public int? DealNumber { get; set; }
        public int? AgentCode { get; set; }
        public int? SaleOrderNumber { get; set; }

    }
    public class SIRRegisterReportResponseDto
    {
        public string? PlantName { get; set; }
        public string? DataPeriodName { get; set; }
        public string? InvoiceNo { get; set; }
        public string? ProductCode { get; set; }

        public string? TaxInvoiceNumber { get; set; }
        public string? PRENUM { get; set; }

        public string? InvoiceDate { get; set; }
        public string? InvoiceMonth { get; set; }

        public string? PartyType { get; set; }
        public string? PartyTypeName { get; set; }

        public int? AgentCode { get; set; }
        public string? AgentName { get; set; }

        public int? SaleAdviceNo { get; set; }
        public string? SaleAdviceDueDateFrom { get; set; }
        public string? SaleAdviceDueDateTo { get; set; }

        public int? PartyCode { get; set; }
        public string? PartyName { get; set; }
        public string? PartyCity { get; set; }
        public int? StateCode { get; set; }
        public string? PartyState { get; set; }
        public string? PartyGSTIN { get; set; }
        public string? PartyPanNo { get; set; }
        public string? Country { get; set; }

        public string? RTGSDate { get; set; }
        public int? PaymentReceiptNo { get; set; }

        public string? PONo { get; set; }
        public decimal PaymentReceived { get; set; }
        public decimal PartyBalance { get; set; }

        public int? ShipToPartyCode { get; set; }
        public string? ShipToPartyName { get; set; }
        public string? ShipCity { get; set; }

        public string? Season { get; set; }

        public decimal? TotalTax { get; set; }

        public decimal Penalty { get; set; }
        public decimal Insurance { get; set; }

        public decimal TCSRate { get; set; }
        public decimal TCSAmount { get; set; }

        public decimal? Freight { get; set; }
        public decimal? NetValue { get; set; }

        public string? ProductGroup { get; set; }
        public string? ProductGrade { get; set; }
        public string? UOM { get; set; }

        public decimal PacketQuantity { get; set; }

        public decimal? ProductQuantity { get; set; }
        public string? ProductRate { get; set; }
        public decimal? ProductAmount { get; set; }

        public decimal? CGSTRate { get; set; }
        public decimal? SGSTRate { get; set; }
        public decimal? IGSTRate { get; set; }

        public decimal CGSTAmount { get; set; }
        public decimal SGSTAmount { get; set; }
        public decimal IGSTAmount { get; set; }

        public decimal ActualRate { get; set; }

        public string? Location { get; set; }
        public int? LoadingSlipNo { get; set; }
        public string? VehicleNo { get; set; }
        public int? GRNo { get; set; }

        public string? TransportMode { get; set; }
        public string? TransporterName { get; set; }

        public string? GrossWeightDate { get; set; }
        public string? TareWeightDate { get; set; }

        public decimal? GrossWeight { get; set; }
        public decimal? TareWeight { get; set; }
        public decimal? NetWeight { get; set; }

        public string? EntryGatePassNo { get; set; }
        public string? EWAYBillNo { get; set; }
        public string? MF4No { get; set; }
    }

    #endregion

    #region SIR Register 1

    public class SIRRegisterReportResponseDto1
    {
        public string? PlantName { get; set; }
        public string? DataPeriodName { get; set; }
        public string? InvoiceNo { get; set; }
        public string? ProductCode { get; set; }

        public string? TaxInvoiceNumber { get; set; }
        public string? PRENUM { get; set; }

        public string? InvoiceDate { get; set; }
        public string? InvoiceMonth { get; set; }

        public string? PartyType { get; set; }
        public string? PartyTypeName { get; set; }

        public int? AgentCode { get; set; }
        public string? AgentName { get; set; }

        public int? SaleAdviceNo { get; set; }
        public string? SaleAdviceDueDateFrom { get; set; }
        public string? SaleAdviceDueDateTo { get; set; }

        public int? PartyCode { get; set; }
        public string? PartyName { get; set; }
        public string? PartyCity { get; set; }
        public int? StateCode { get; set; }
        public string? PartyState { get; set; }
        public string? PartyGSTIN { get; set; }
        public string? PartyPanNo { get; set; }
        public string? Country { get; set; }

        public string? RTGSDate { get; set; }
        public int? PaymentReceiptNo { get; set; }

        public string? PONo { get; set; }
        public decimal PaymentReceived { get; set; }
        public decimal PartyBalance { get; set; }

        public int? ShipToPartyCode { get; set; }
        public string? ShipToPartyName { get; set; }
        public string? ShipCity { get; set; }

        public string? Season { get; set; }

        public decimal? TotalTax { get; set; }

        public decimal Penalty { get; set; }
        public decimal Insurance { get; set; }

        public decimal TCSRate { get; set; }
        public decimal TCSAmount { get; set; }

        public decimal? Freight { get; set; }
        public decimal? NetValue { get; set; }

        public string? ProductGroup { get; set; }
        public string? ProductGrade { get; set; }
        public string? UOM { get; set; }

        public decimal PacketQuantity { get; set; }

        public decimal? ProductQuantity { get; set; }
        public string? ProductRate { get; set; }
        public decimal? ProductAmount { get; set; }

        public decimal? CGSTRate { get; set; }
        public decimal? SGSTRate { get; set; }
        public decimal? IGSTRate { get; set; }

        public decimal CGSTAmount { get; set; }
        public decimal SGSTAmount { get; set; }
        public decimal IGSTAmount { get; set; }

        public decimal ActualRate { get; set; }

        public string? Location { get; set; }
        public int? LoadingSlipNo { get; set; }
        public string? VehicleNo { get; set; }
        public int? GRNo { get; set; }

        public string? TransportMode { get; set; }
        public string? TransporterName { get; set; }

        public string? GrossWeightDate { get; set; }
        public string? TareWeightDate { get; set; }

        public decimal? GrossWeight { get; set; }
        public decimal? TareWeight { get; set; }
        public decimal? NetWeight { get; set; }

        public string? EntryGatePassNo { get; set; }
        public string? EWAYBillNo { get; set; }
        public string? MF4No { get; set; }
    }


    #endregion

    #region Sugar Sale Account Register

    public class SugarSaleAccountRegisterReportResponseDto
    {
        public int? Invoice_Number { get; set; }
        public string? Invoice_Date { get; set; }
        public string? PRENUM { get; set; }
        public string? PRENUM_DATE { get; set; }
        public string? DO_NUMBER { get; set; }

        public int? Party_Code { get; set; }
        public string? Party_Name { get; set; }
        public string? Party_City { get; set; }
        public string? Party_ECC_NO { get; set; }

        public string? Vehicle_Number { get; set; }
        public string? Destination { get; set; }
        public int? Sale_Type { get; set; }
        public int? Commison { get; set; }

        public int? PR_Number { get; set; }
        public string? PR_DATE { get; set; }

        public decimal DraftAmount { get; set; }
        public decimal CashAmount { get; set; }
        public decimal Invoice_Amount { get; set; }
        public decimal TCS_Value { get; set; }

        public int? Agent_Code { get; set; }
        public string? Agent_Name { get; set; }

        public string? Product_Name { get; set; }
        public string? Product_Grade { get; set; }
        public string? Product_Units { get; set; }
        public decimal Product_Qty { get; set; }
        public string? Product_Rate { get; set; }
    }

    #endregion

    #region Stock Status

    public class StockStatusReportResponseDto
    {
        public string? PlantName { get; set; }
        public string? Season { get; set; }
        public int? Product_Code { get; set; }
        public string? Product_Name { get; set; }
        public int? Grade_Code { get; set; }
        public string? Grade_Name { get; set; }
        public string? Stock_Name { get; set; }
        public string? Godown { get; set; }
        public string? StorageLocation { get; set; }
        public string? Tank_Type { get; set; }
        public string? HSN_Code { get; set; }
        public decimal Product_Units { get; set; }
        public decimal Op_Stock_Qty { get; set; }
        public decimal Prodction_Qty { get; set; }
        public decimal Product_Dispatch_Qty { get; set; }
        public decimal ClosingStock { get; set; }
    }

    #endregion

    #region Sugar Sale Register
    public class SugarSaleRegisterReportResponseDto
    {
        public int Invoice_Number { get; set; }
        public string? Invoice_Date { get; set; }
        public string? PRENUM { get; set; }
        public string? PRENUM_DATE { get; set; }
        public string? DO_NUMBER { get; set; }

        public int? Party_Code { get; set; }
        public string? Party_Name { get; set; }
        public string? Party_City { get; set; }
        public string? Party_ECC_NO { get; set; }
        public string? Vehicle_Number { get; set; }

        public decimal? Assessable_Value { get; set; }
        public decimal? SGST { get; set; }
        public decimal? CGST { get; set; }
        public decimal? IGST { get; set; }
        public decimal? TDS_Value { get; set; }
        public decimal? TCS_Value { get; set; }
        public decimal? Penalty_Amt { get; set; }
        public decimal? Total_Value { get; set; }

        public int? Agent_Code { get; set; }
        public string? Agent_Name { get; set; }

        public string? Product_Name { get; set; }
        public string? Product_Grade { get; set; }       
        public decimal? Product_Units { get; set; }
        public decimal Product_Qty { get; set; }
        public decimal? Product_Rate { get; set; }
    }
    #endregion

    #region Sale Advice
    public class SalesAdviceReportResponseDto
    {
        public string? PlantName { get; set; }

        public string? AgentName { get; set; }

        public int? SA_AGENT { get; set; }

        public int? AgentAdviceNumber { get; set; }

        public string? AgentAdviceDate { get; set; }

        public string? DateFrom { get; set; }

        public string? DateTill { get; set; }

        public string? SaletAdviceDueDate { get; set; }

        public string? ApprovedBy { get; set; }

        public string? HOApprovalDate { get; set; }

        public string? Product { get; set; }

        public string? ProductGrade { get; set; }

        public decimal Amemdent { get; set; }

        public string? Version { get; set; }

        public string? Season { get; set; }

        public string? Remark { get; set; }

        public string? Rate { get; set; }

        public decimal QuantityInQTL { get; set; }

        public decimal Dispatch { get; set; }
        public int? InvoiceQuantity { get; set; }

        public decimal BalanceQuantityInQTL { get; set; }
        public string? CreatedBy { get; set; }
        public string? CreatedAt { get; set; }
        public string? ApprovalStatus { get; set; }
    }
    #endregion


    #region PartyLedgerBalance
    public class SalesPartyLedgerBalanceResponseDto
    {
        public string? PlantName { get; set; }
        public string? PartyCode { get; set; }
        public string? PartyName { get; set; }
        public string? PartyAcCode { get; set; }

        public DateTime? TransactionDate { get; set; }

        public string? TransactionType { get; set; }
        public string? TransactionNumber { get; set; }

        public decimal OpeningDr { get; set; }
        public decimal OpeningCr { get; set; }

        public decimal DebitAmount { get; set; }
        public decimal CreditAmount { get; set; }

        public decimal BalanceAmount { get; set; }     // new
        public decimal TDSAmount { get; set; }         // new
        public string? Mode { get; set; }              // new
    }
    #endregion


    #region ClosingSugarStock

    public class SalesClosingSugarStockResponseDto
    {
        public string? ST_SEASON { get; set; }
        public string? ST_GODOWN { get; set; }
        public string? ST_NAME { get; set; }
        public string? PG_NAME { get; set; }
        public decimal? OpeningQty { get; set; }
        public decimal? Production { get; set; }
        public decimal? Dispatch { get; set; }
        public decimal? ClosingStock { get; set; }
        public decimal? GradeWiseTotal { get; set; }
    }

    #endregion

    #region Agentwise Despatch Free Sale Sugar

    public class AgentwiseDespatchFreeSaleSugarReportRequestDto
    {
        public string? InvoiceFromDate { get; set; }
        public string? InvoiceToDate { get; set; }
      
    }
    public class AgentwiseDespatchFreeSaleSugarReportResponseDto
    {
        public string? AgentName { get; set; }
        public int? AdviceNo { get; set; }
        public string? Date { get; set; }
        public decimal? Qty { get; set; }
        public string? Grade { get; set; }
        public decimal? Rate { get; set; }
        public decimal? TodayLift { get; set; }
        public int? TodateLift { get; set; }
        public decimal? BalanceQty { get; set; }
        public string? Validity { get; set; }
        public decimal? DoRecd { get; set; }
        public decimal? DoReqd { get; set; }
    }


    #endregion


    #region Release Order Sales Summary

    public class ReleaseOrderSalesSummaryReportResponseDto
    {
        public string? FREE { get; set; }

        public string? RONUMBER { get; set; }

        public decimal Normal { get; set; }

        public decimal? Addl { get; set; }

        public decimal? DispatchToday { get; set; }

        public decimal? DispatchTodate { get; set; }

        public decimal? ReturnStock { get; set; }

        public decimal? Balance { get; set; }
    }

    #endregion


    #region  Agent Sale Summary
    public class AgentSaleSummaryReportResponseDto
    {
        public string? Season { get; set; }
        public string Product { get; set; }
        public int AdviceNumber { get; set; }
        public string? AgentName { get; set; }
        public string? Grade { get; set; }
        public decimal? Rate { get; set; }
        public string Validity { get; set; }
        public decimal Sold { get; set; }
        public decimal? TodayLift { get; set; }
        public int TodateLift { get; set; }
        public int ReturnStock { get; set; }
        public decimal? Balance { get; set; }
    }
    #endregion


    #region Product Type Sale Summary
    public class ProductTypeSaleSummaryReportResponseDto
    {
        public string PdName { get; set; }
        public string? StSeason { get; set; }
        public string? StGodown { get; set; }
        public string? StName { get; set; }
        public string? PgName { get; set; }

        public decimal? OpeningQty { get; set; }
        public decimal? ProductionToday { get; set; }
        public decimal? ProductionTodate { get; set; }
        public decimal? DispatchToday { get; set; }
        public decimal? DispatchTodate { get; set; }
        public decimal? ClosingStock { get; set; }
    }

    #endregion


    #region Sale Order Report
    public class SaleOrderReportResponseDto
    {
        public string? PlantName { get; set; }
        public string? PartyName { get; set; }
        public int? SO_PARTY { get; set; }
        public int? PartySaleOrderNumber { get; set; }
        public string? SaleOrderDate { get; set; }
        public string? DateFrom { get; set; }
        public string? DateTill { get; set; }
        public string? ApprovedBy { get; set; }
        public string? HOApprovalDate { get; set; }
        public string? Product { get; set; }
        public string? ProductGrade { get; set; }
        public decimal Amemdent { get; set; }
        public int SrNo { get; set; }
        public string? Version { get; set; }
        public string? Season { get; set; }
        public string? Remark { get; set; }
        public string? Rate { get; set; }
        public decimal QuantityInQTL { get; set; }
        public decimal Dispatch { get; set; }
        public decimal InvoiceQuantity { get; set; }
        public decimal BalanceQuantityInQTL { get; set; }
        public string? CreatedBy { get; set; }
        public string? CreatedAt { get; set; }
        public string? ApprovalStatus { get; set; }
    }
    #endregion

    #region Daily Production Report
    public class DailyProductionReportResponseDto
    {
        public string date { get; set; }
        public string SeasonName { get; set; }
        public string Product { get; set; }
        public int? Grade { get; set; }
        public string? ProductGradeName { get; set; }
        public string? Godown { get; set; }
        public decimal? QuantityInQuintal { get; set; }
    }

    #endregion

}
