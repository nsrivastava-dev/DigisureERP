using System;

//==============================Domain@Entities===============================
//== AUTHOR NAME : Gaurav Shukla
//== CREATE DATE : 13 Oct 2026
//============================================================================
namespace DigisureERP.Domain.Entities.Sales.Activities;

public class SalePaymentReceipt
{
    public short DataPeriod { get; set; }                 // PR_DATAPERIOD
    public int PaymentReceiptNumber { get; set; }         // PR_NUMBER
    public DateTime PaymentReceiptDate { get; set; }      // PR_DATE

    public int PartyCode { get; set; }                    // PR_PARTY
    public byte ProductCode { get; set; }                 // PR_PRODUCT

    // Sale Advice / Deal-SO
    public int? SaleAdviceNumber { get; set; }            // PR_DO_ADVNO
    public short? SaleAdviceDataPeriod { get; set; }      // PR_DO_ADV_DATAPERIOD

    // PO No / Date
    public string? PoNumber { get; set; }                 // PR_DO_NUMBER
    public DateTime? PoDate { get; set; }                 // PR_DO_DATE

    // Amounts
    public decimal TotalAmount { get; set; }              // PR_AMOUNT
    public decimal? CashAmount { get; set; }              // PR_CASH_AMOUNT
    public decimal? ExtraAmount { get; set; }             // PR_EXTRA_AMOUNT
    public decimal? AgentAmount { get; set; }             // pr_agent_amt
    public decimal? TdsAmount { get; set; }               // PR_TDS_Amount
    public decimal? CloserAmount { get; set; }            // PR_CLOSER_Amount (Credit Amt mapping confirm karo)
    public decimal? LoanAmount { get; set; }              // PR_Loan_Amount
    public DateTime? LoanDate { get; set; }               // PR_Loan_Date

    // Banks
    public int? BankCode { get; set; }                    // PR_BANK
    public int? DepositBankCode { get; set; }             // pr_depositbank
    public DateTime? DepositDate { get; set; }            // pr_depositdate

    // Voucher posting
    public short? VoucherDataPeriod { get; set; }         // PR_VCH_DATAPERIOD
    public string? VoucherType { get; set; }              // PR_VCH_TYPE
    public int? VoucherNumber { get; set; }               // PR_VCH_NUMBER
    public int? VoucherSerialNumber { get; set; }         // PR_VCH_SRNO

    public short? CVoucherDataPeriod { get; set; }        // PR_C_VCH_Dataperiod
    public string? CVoucherType { get; set; }             // PR_C_VCH_TYPE
    public int? CVoucherNumber { get; set; }              // PR_C_VCH_NUMBER
    public int? CVoucherSerialNumber { get; set; }        // PR_C_VCH_SRNO

    public List<SalePaymentReceiptDetail> Details { get; set; } = new();
}

#region CheckVoucherDetailForPaymentReceipt
public class CheckVoucherDetailForPaymentReceipt
{
    public decimal? VoucherDetailAmount { get; set; }
    public bool? DebitOrCredit { get; set; }
}
#endregion
