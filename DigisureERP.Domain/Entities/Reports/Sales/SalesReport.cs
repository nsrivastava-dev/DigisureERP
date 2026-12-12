using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Domain.Entities.Reports.Sales
{

    #region SIR Register Report
    public class SIRRegisterReportResponse
    {
        public string? PlantName { get; set; }
        public string? DataPeriod { get; set; }
        public string? InvoiceNo { get; set; }
        public string? ProductCode { get; set; }

        public string? TaxInvoiceNumber { get; set; }
        public string? PRENUM { get; set; }

        public string? InvoiceDate { get; set; }
        public string? InvoiceMonth { get; set; }

        public string? PartyType { get; set; }
        public string? PartyTypeName { get; set; }

        public string? AgentCode { get; set; }
        public string? AgentName { get; set; }

        public string? SaleAdviceNo { get; set; }
        public string? SaleAdviceDueDateFrom { get; set; }
        public string? SaleAdviceDueDateTo { get; set; }

        public string? PartyCode { get; set; }
        public string? PartyName { get; set; }
        public string? PartyCity { get; set; }
        public string? StateCode { get; set; }
        public string? PartyState { get; set; }
        public string? PartyGSTIN { get; set; }
        public string? PartyPanNo { get; set; }
        public string? Country { get; set; }

        public string? RTGSDate { get; set; }
        public string? PaymentReceiptNo { get; set; }

        public string? PONo { get; set; }
        public decimal PaymentReceived { get; set; }
        public decimal PartyBalance { get; set; }

        public string? ShipToPartyCode { get; set; }
        public string? ShipToPartyName { get; set; }
        public string? ShipCity { get; set; }

        public string? Season { get; set; }

        public string? TotalTax { get; set; }

        public decimal Penalty { get; set; }
        public decimal Insurance { get; set; }

        public decimal TCSRate { get; set; }
        public decimal TCSAmount { get; set; }

        public string? Freight { get; set; }
        public string? NetValue { get; set; }

        public string? ProductGroup { get; set; }
        public string? ProductGrade { get; set; }
        public string? UOM { get; set; }

        public decimal PacketQuantity { get; set; }

        public string? ProductQuantity { get; set; }
        public string? ProductRate { get; set; }
        public string? ProductAmount { get; set; }

        public string? CGSTRate { get; set; }
        public string? SGSTRate { get; set; }
        public string? IGSTRate { get; set; }

        public decimal CGSTAmount { get; set; }
        public decimal SGSTAmount { get; set; }
        public decimal IGSTAmount { get; set; }

        public decimal ActualRate { get; set; }

        public string? Location { get; set; }
        public string? LoadingSlipNo { get; set; }
        public string? VehicleNo { get; set; }
        public string? GRNo { get; set; }

        public string? TransportMode { get; set; }
        public string? TransporterName { get; set; }

        public string? GrossWeightDate { get; set; }
        public string? TareWeightDate { get; set; }

        public string? GrossWeight { get; set; }
        public string? TareWeight { get; set; }
        public string? NetWeight { get; set; }

        public string? EntryGatePassNo { get; set; }
        public string? EWAYBillNo { get; set; }
        public string? MF4No { get; set; }
    }

    #endregion



    #region SIR Register Report 1

    public class SIRRegisterReportResponse1
    {
        public string? PlantName { get; set; }
        public string? DataPeriod { get; set; }
        public string? InvoiceNo { get; set; }
        public string? ProductCode { get; set; }

        public string? TaxInvoiceNumber { get; set; }
        public string? PRENUM { get; set; }

        public string? InvoiceDate { get; set; }
        public string? InvoiceMonth { get; set; }

        public string? PartyType { get; set; }
        public string? PartyTypeName { get; set; }

        public string? AgentCode { get; set; }
        public string? AgentName { get; set; }

        public string? SaleAdviceNo { get; set; }
        public string? SaleAdviceDueDateFrom { get; set; }
        public string? SaleAdviceDueDateTo { get; set; }

        public string? PartyCode { get; set; }
        public string? PartyName { get; set; }
        public string? PartyCity { get; set; }
        public string? StateCode { get; set; }
        public string? PartyState { get; set; }
        public string? PartyGSTIN { get; set; }
        public string? PartyPanNo { get; set; }
        public string? Country { get; set; }

        public string? RTGSDate { get; set; }
        public string? PaymentReceiptNo { get; set; }

        public string? PONo { get; set; }
        public decimal PaymentReceived { get; set; }
        public decimal PartyBalance { get; set; }

        public string? ShipToPartyCode { get; set; }
        public string? ShipToPartyName { get; set; }
        public string? ShipCity { get; set; }

        public string? Season { get; set; }

        public string? TotalTax { get; set; }

        public decimal Penalty { get; set; }
        public decimal Insurance { get; set; }

        public decimal TCSRate { get; set; }
        public decimal TCSAmount { get; set; }

        public string? Freight { get; set; }
        public string? NetValue { get; set; }

        public string? ProductGroup { get; set; }
        public string? ProductGrade { get; set; }
        public string? UOM { get; set; }

        public decimal PacketQuantity { get; set; }

        public string? ProductQuantity { get; set; }
        public string? ProductRate { get; set; }
        public string? ProductAmount { get; set; }

        public string? CGSTRate { get; set; }
        public string? SGSTRate { get; set; }
        public string? IGSTRate { get; set; }

        public decimal CGSTAmount { get; set; }
        public decimal SGSTAmount { get; set; }
        public decimal IGSTAmount { get; set; }

        public decimal ActualRate { get; set; }

        public string? Location { get; set; }
        public string? LoadingSlipNo { get; set; }
        public string? VehicleNo { get; set; }
        public string? GRNo { get; set; }

        public string? TransportMode { get; set; }
        public string? TransporterName { get; set; }

        public string? GrossWeightDate { get; set; }
        public string? TareWeightDate { get; set; }

        public string? GrossWeight { get; set; }
        public string? TareWeight { get; set; }
        public string? NetWeight { get; set; }

        public string? EntryGatePassNo { get; set; }
        public string? EWAYBillNo { get; set; }
        public string? MF4No { get; set; }
    }

    #endregion



    #region Sugar Sale Account Register
    public class SugarSaleAccountRegisterReportResponse
    {
        public string? Invoice_Number { get; set; }
        public string? Invoice_Date { get; set; }
        public string? PRENUM { get; set; }
        public string? PRENUM_DATE { get; set; }
        public decimal DO_NUMBER { get; set; }

        public string? Party_Code { get; set; }
        public string? Party_Name { get; set; }
        public string? Party_City { get; set; }
        public string? Party_ECC_NO { get; set; }

        public string? Vehicle_Number { get; set; }
        public string? Destination { get; set; }
        public string? Sale_Type { get; set; }
        public decimal Commison { get; set; }

        public string? PR_Number { get; set; }
        public DateTime? PR_DATE { get; set; }

        public decimal DraftAmount { get; set; }
        public decimal CashAmount { get; set; }
        public decimal Invoice_Amount { get; set; }
        public decimal TCS_Value { get; set; }

        public string? Agent_Code { get; set; }
        public string? Agent_Name { get; set; }

        public string? Product_Name { get; set; }
        public string? Product_Grade { get; set; }
        public string? Product_Units { get; set; }
        public decimal Product_Qty { get; set; }
        public string? Product_Rate { get; set; }
    }

    #endregion

    #region Stock Status

    public class StockStatusReportResponse
    {
        public string? PlantName { get; set; }
        public string? Season { get; set; }
        public string? Product_Code { get; set; }
        public string? Product_Name { get; set; }
        public string? Grade_Code { get; set; }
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
   
    #region Sale Advice
    public class SalesAdviceReportResponse
    {
        public string? PlantName { get; set; }

        public string? AgentName { get; set; }

        public string? SA_AGENT { get; set; }

        public string? AgentAdviceNumber { get; set; }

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

        public decimal BalanceQuantityInQTL { get; set; }
    }
    #endregion

    #region PartyLedgerBalance
    public class SalesPartyLedgerBalanceResponse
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
    }
    #endregion


    #region ClosingSugarStock

    public class SalesClosingSugarStockResponse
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

    public class AgentwiseDespatchFreeSaleSugarReportResponse
    {
        public string? AgentName { get; set; }
        public int? AdviceNo { get; set; }
        public DateTime? Date { get; set; }
        public decimal? Qty { get; set; }
        public string? Grade { get; set; }
        public decimal? Rate { get; set; }
        public decimal? TodayLift { get; set; }
        public int? TodateLift { get; set; }
        public decimal? BalanceQty { get; set; }
        public DateTime? Validity { get; set; }
        public decimal? DoRecd { get; set; }
        public decimal? DoReqd { get; set; }
    }
    #endregion


    #region Release Order Sales Summary
    public class ReleaseOrderSalesSummaryReportResponse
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
    public class AgentSaleSummaryReportResponse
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
    public class ProductTypeSaleSummaryReportResponse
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
    public class SaleOrderReport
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
    public class DailyProductionReport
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
