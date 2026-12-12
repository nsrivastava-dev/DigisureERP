// Sugar Loading Slip Entry DTOs
// Source: legacy VB6 form (cmdSave_Click, ReadData, ReturnPaymentReceiptDetail, LoadDuties, ShowDuties)
// NOTE: column types are assumed from the VB6 code -- verify against the CREATE TABLE script.

using System;
using System.Collections.Generic;

namespace DigisureERP.Application.DTOs.Sales.Activities
{
    // ---------------------------------------------------------------
    // Header (Sales.Invoice) + children
    // ---------------------------------------------------------------
    public class SugarLoadingSlipDto
    {
        // Key: I_PRODUCT + I_NUMBER + I_DATAPERIOD
        public int ProductCode { get; set; }                 // I_PRODUCT
        public long InvoiceNumber { get; set; }              // I_NUMBER (loading slip no)
        public int DataPeriod { get; set; }                  // I_DATAPERIOD
        public DateTime InvoiceDate { get; set; }            // I_DATE

        // Payment receipt link
        public long? PaymentReceiptNo { get; set; }          // I_PR_NUMBER
        public int? PaymentReceiptDataPeriod { get; set; }   // I_PR_DATAPERIOD

        // Order / DO
        public string? DoNumber { get; set; }                // I_DO_NUMBER
        public DateTime? DoDate { get; set; }                // I_DO_Date
        public string? SaleOrderNo { get; set; }             // I_Sale_Order_No (Deal No)
        public string? RoNumber { get; set; }                // I_RO_NUMBER

        // Parties
        public long PartyCode { get; set; }                  // I_PARTY_CODE
        public string? PartyName { get; set; }
        public long? AgentCode { get; set; }                 // I_AGENT_CODE
        public string? AgentName { get; set; }
        public long? ConsigneePartyCode { get; set; }        // I_Consignee_Party (Ship To)
        public string? ConsigneePartyName { get; set; }
        public long? OrganisationPartyCode { get; set; }     // I_Organisation_Party
        public string? OrganisationPartyName { get; set; }
        public long? TransporterCode { get; set; }           // i_transporter
        public string? TransporterName { get; set; }

        // Types / flags
        public int SaleType { get; set; }                    // I_SALE_TYPE  (0 In State, 1 Central, 2 Export)
        public int TaxType { get; set; }                     // I_TAX_TYPE   (0 Full, 1 Concessional, 2 Exempted)
        public bool IsDutyFree { get; set; }                 // I_FREE
        public bool IsRoad { get; set; }                     // I_ROAD_RAIL
        public bool IsDelivered { get; set; }                // i_delivered

        // Vehicle / weighment
        public string? VehicleNo { get; set; }               // I_VEHICLE
        public decimal? Gross { get; set; }                  // I_GROSS
        public decimal? Tare { get; set; }                   // I_TARE
        public long? CounterFrom { get; set; }               // I_COUNTER_FROM
        public long? CounterTo { get; set; }                 // I_COUNTER_TO
        public decimal? PerTankWeight { get; set; }          // I_PER_TANK_WT
        public DateTime? NikashiTime { get; set; }           // i_nikashi_time
        public DateTime? PariwahanTime { get; set; }         // i_pariwahan_time
        public string? PariwahanMarg { get; set; }           // i_pariwahan_marg

        // Transport
        public string? Destination { get; set; }             // I_DESTINATION
        public decimal? Distance { get; set; }               // i_distance
        public decimal? TransporterAmount { get; set; }      // i_transporter_amount

        // Amounts
        public decimal Amount { get; set; }                  // I_AMOUNT (product amount)
        public decimal TotalAmount { get; set; }             // I_TOT_AMOUNT
        public decimal? TcsApplicableValue { get; set; }     // I_TCSAplicable_Value
        public decimal? TcsValue { get; set; }               // I_TCS_Value
        public string? PenaltyChangeReason { get; set; }     // I_Penalty_Change_reason

        public List<SugarLoadingSlipGradeDto> Grades { get; set; } = new();
        public List<SugarLoadingSlipDutyDto> Duties { get; set; } = new();
    }

    // Sales.Invoice_Grade
    public class SugarLoadingSlipGradeDto
    {
        public int SrNo { get; set; }                        // IG_SR_NO
        public int GradeCode { get; set; }                   // IG_GRADE
        public string? GradeName { get; set; }
        public int StockCode { get; set; }                   // IG_STOCK
        public string? StockName { get; set; }
        public decimal Units { get; set; }                   // IG_UNITS
        public decimal Quantity { get; set; }                // IG_QTY
        public decimal Rate { get; set; }                    // IG_RATE
        public string? Season { get; set; }                  // IG_SEASON
        public decimal? Brix { get; set; }                   // IG_BRIX
        public decimal? Pol { get; set; }                    // IG_POL
    }

    // Sales.Inv_Duties
    public class SugarLoadingSlipDutyDto
    {
        public string DutyCode { get; set; } = "";           // ID_DUTY
        public string? DutyName { get; set; }                // Duties.DT_NAME
        public decimal Amount { get; set; }                  // ID_AMOUNT
        public bool IsEditable { get; set; }                 // Product_Codes.PC_TYPE
    }

    // ---------------------------------------------------------------
    // List / filter
    // ---------------------------------------------------------------
    public class SugarLoadingSlipListFilterDto
    {
        public int ProductCode { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public long? InvoiceNumber { get; set; }
        public long? PartyCode { get; set; }
        public string? VehicleNo { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 50;
    }

    public class SugarLoadingSlipListItemDto
    {
        public int ProductCode { get; set; }
        public long InvoiceNumber { get; set; }
        public int DataPeriod { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string? PartyName { get; set; }
        public string? AgentName { get; set; }
        public string? VehicleNo { get; set; }
        public string? DoNumber { get; set; }
        public decimal TotalQuantity { get; set; }
        public decimal TotalAmount { get; set; }
    }

    // ---------------------------------------------------------------
    // Auto-fill lookups
    // ---------------------------------------------------------------

    // Pay RECD No + Dataperiod -> Payment_Receipt + Party + Sale_Advice (ReturnPaymentReceiptDetail)
    public class SugarLoadingSlipPaymentReceiptLookupDto
    {
        public int PaymentReceiptDataPeriod { get; set; }    // PR_DATAPERIOD
        public long PaymentReceiptNo { get; set; }           // PR_NUMBER
        public DateTime? PaymentReceiptDate { get; set; }    // PR_DATE (penalty calc)
        public int ProductCode { get; set; }                 // PR_PRODUCT (must match form product)

        public long PartyCode { get; set; }                  // PR_PARTY
        public string? PartyName { get; set; }               // Party.P_NAME
        public string? PartyCity { get; set; }               // used for Destination default

        public string? DoNumber { get; set; }                // PR_DO_NUMBER
        public DateTime? DoDate { get; set; }                // PR_DO_DATE
        public string? SaleOrderNo { get; set; }             // PR_Sale_Order_No

        public long? AdviceNo { get; set; }                  // PR_DO_ADVNO
        public int? AdviceDataPeriod { get; set; }           // PR_DO_ADV_DATAPERIOD
        public long? AgentCode { get; set; }                 // SA_AGENT
        public string? AgentName { get; set; }
        public decimal? AdviceTotalQty { get; set; }         // SA_TOTAL_QTY
        public bool IsAdviceDelivered { get; set; }          // SA_DELIVERED

        public List<SugarLoadingSlipAdviceGradeDto> Grades { get; set; } = new();
    }

    // SA_QUOTA rows for the advice
    public class SugarLoadingSlipAdviceGradeDto
    {
        public int GradeCode { get; set; }                   // SQ_GRADE
        public string? GradeName { get; set; }               // PRODUCT_GRADE.PG_NAME
        public string? Season { get; set; }                  // SQ_SEASON
        public decimal BalanceQty { get; set; }              // SQ_QTY - SQ_LIFT_QTY  (shown as Unit)
        public decimal Rate { get; set; }                    // SQ_RATE
    }

    // Deal No (Sale Order No) when no Pay RECD No -> Sale_Advice (VB6 txtFields(43) validate)
    public class SugarLoadingSlipDealLookupDto
    {
        public long AdviceNo { get; set; }                   // SA_NO
        public int DataPeriod { get; set; }                  // SA_Dataperiod
        public long PartyCode { get; set; }                  // SA_PARTY
        public string? PartyName { get; set; }
        public long? AgentCode { get; set; }                 // SA_AGENT
        public string? AgentName { get; set; }
        public string? DoNumber { get; set; }                // SA_PARTY_ORDER_NO
        public DateTime? DoDate { get; set; }                // SA_ORDER_DATE
    }

    // Product_Codes + Duties -> duty rows to show/calculate (LoadDuties)
    public class SugarLoadingSlipDutyMasterDto
    {
        public string DutyCode { get; set; } = "";           // PC_DUTY
        public decimal? RateOrAmount { get; set; }           // PC_RATE_AMT
        public bool IsEditable { get; set; }                 // PC_TYPE
        public string? DutyName { get; set; }                // DT_NAME
        public string? DependsOn { get; set; }               // DT_DEPENDS (comma separated duty codes)
        public bool OnAmount { get; set; }                   // DT_AMOUNT (true = % of Product Amount + dependent duties)
        public int Precision { get; set; }                   // DT_PRECISION
        public bool IncludeFreight { get; set; }             // DT_Include_Freight
    }

    // Result of save / next number
    public class SugarLoadingSlipSaveResultDto
    {
        public int ProductCode { get; set; }
        public long InvoiceNumber { get; set; }
        public int DataPeriod { get; set; }
    }

    // Dropdown lookups (party / stock) -> code + name
    public class SugarLoadingSlipLookupDto
    {
        public long Code { get; set; }
        public string? Name { get; set; }
    }

    // Create / Update wrappers (same shape as the SaleAdvice Create/Update DTO split)
    public class SugarLoadingSlipCreateDto : SugarLoadingSlipDto { }
    public class SugarLoadingSlipUpdateDto : SugarLoadingSlipDto { }
}
