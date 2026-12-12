
namespace DigisureERP.Domain.Entities.Sales.Activities;


public class SugarLoadingSlipEntry
{
    
    public int ProductCode { get; set; }                  // I_PRODUCT
    public long InvoiceNumber { get; set; }               // I_NUMBER
    public short DataPeriod { get; set; }                 // I_DATAPERIOD
    public DateTime InvoiceDate { get; set; }             // I_DATE

    public long? PaymentReceiptNo { get; set; }           // I_PR_NUMBER
    public int? PaymentReceiptDataPeriod { get; set; }    // I_PR_DATAPERIOD

    public string? DoNumber { get; set; }                 // I_DO_NUMBER
    public DateTime? DoDate { get; set; }                 // I_DO_Date
    public string? SaleOrderNo { get; set; }              // I_Sale_Order_No
    public string? RoNumber { get; set; }                 // I_RO_NUMBER

    public long PartyCode { get; set; }                   // I_PARTY_CODE
    public long? AgentCode { get; set; }                  // I_AGENT_CODE
    public long? ConsigneePartyCode { get; set; }         // I_Consignee_Party
    public long? OrganisationPartyCode { get; set; }      // I_Organisation_Party
    public long? TransporterCode { get; set; }            // i_transporter

    public int SaleType { get; set; }                     // I_SALE_TYPE
    public int TaxType { get; set; }                      // I_TAX_TYPE
    public bool IsDutyFree { get; set; }                  // I_FREE
    public bool IsRoad { get; set; }                      // I_ROAD_RAIL
    public bool IsDelivered { get; set; }                 // i_delivered

    public string? VehicleNo { get; set; }                // I_VEHICLE
    public decimal? Gross { get; set; }                   // I_GROSS
    public decimal? Tare { get; set; }                    // I_TARE
    public long? CounterFrom { get; set; }                // I_COUNTER_FROM
    public long? CounterTo { get; set; }                  // I_COUNTER_TO
    public decimal? PerTankWeight { get; set; }           // I_PER_TANK_WT
    public DateTime? NikashiTime { get; set; }            // i_nikashi_time
    public DateTime? PariwahanTime { get; set; }          // i_pariwahan_time
    public string? PariwahanMarg { get; set; }            // i_pariwahan_marg

    public string? Destination { get; set; }              // I_DESTINATION
    public decimal? Distance { get; set; }                // i_distance
    public decimal? TransporterAmount { get; set; }       // i_transporter_amount

    public decimal Amount { get; set; }                   // I_AMOUNT
    public decimal TotalAmount { get; set; }              // I_TOT_AMOUNT
    public decimal? TcsApplicableValue { get; set; }      // I_TCSAplicable_Value
    public decimal? TcsValue { get; set; }                // I_TCS_Value
    public string? PenaltyChangeReason { get; set; }      // I_Penalty_Change_reason

    public string? PartyName { get; set; }
    public string? AgentName { get; set; }
    public string? ConsigneePartyName { get; set; }
    public string? OrganisationPartyName { get; set; }
    public string? TransporterName { get; set; }

    public List<SugarLoadingSlipGrade> Grades { get; set; } = new();
    public List<SugarLoadingSlipDuty> Duties { get; set; } = new();
}

public class SugarLoadingSlipGrade
{
    public int SrNo { get; set; }                         // IG_SR_NO
    public int GradeCode { get; set; }                    // IG_GRADE
    public int StockCode { get; set; }                    // IG_STOCK
    public decimal Units { get; set; }                    // IG_UNITS
    public decimal Quantity { get; set; }                 // IG_QTY
    public decimal Rate { get; set; }                     // IG_RATE
    public string? Season { get; set; }                   // IG_SEASON
    public decimal? Brix { get; set; }                    // IG_BRIX
    public decimal? Pol { get; set; }                     // IG_POL

    // Read-only display names
    public string? GradeName { get; set; }
    public string? StockName { get; set; }
}


public class SugarLoadingSlipDuty
{
    public string DutyCode { get; set; } = "";            // ID_DUTY
    public decimal Amount { get; set; }                   // ID_AMOUNT

    
    public string? DutyName { get; set; }                 // DT_NAME
    public bool IsEditable { get; set; }                  // PC_TYPE
}
