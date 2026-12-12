using DigisureERP.Application.DTOs.Sales.Activities;

namespace DigisureERP.Application.DTOs.Finance.Activities;

//==============================Application@DTOs===============================
//== AUTHOR NAME : Raja
//== CREATE DATE : 28 Sep 2026
//== Finance Voucher Entry DTOs (Cash, Bank, Journal)
//============================================================================

public enum VoucherNature { Cash = 0, Bank = 1, Journal = 2 }

#region VoucherEntrySubmissionDto
public class VoucherEntrySubmissionDto
{
    public VoucherNature Nature { get; set; }
    public int TransactionType { get; set; }
    public string VoucherType { get; set; } = string.Empty;
    public int VoucherNumber { get; set; }
    public DateTime VoucherDate { get; set; } = DateTime.Today;
    public int? DataPeriod { get; set; }
    public string? MasterNarration { get; set; }
    public string? CashBankCode { get; set; }
    public int? BankCode { get; set; }
    public string? ChequeNo { get; set; }
    public DateTime? ChequeDate { get; set; }
    public string? ChequeName { get; set; }
    public string? UserInitials { get; set; }
    // true when an existing voucher is being edited (data period stays the voucher's own)
    public bool IsEdit { get; set; }
    public SalePaymentReceiptCreateDto? SalesReceipt { get; set; }
    public List<VoucherEntryLineItemDto> LineItems { get; set; } = new();
}
#endregion

#region VoucherEntryLineItemDto
public class VoucherEntryLineItemDto
{
    public int SerialNo { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public string? AccountName { get; set; }
    public string? DebitCredit { get; set; }
    public decimal Amount { get; set; }
    public string? Narration1 { get; set; }
    public string? Narration2 { get; set; }
    public string? Narration3 { get; set; }
    public string? CostCentreDetail { get; set; }
    public short? CostCentreCode { get; set; }
    public string? ChequeNo { get; set; }
    public DateTime? ChequeDate { get; set; }
    public string? ChequeName { get; set; }
    public int? ReceiptNo { get; set; }
    public DateTime? ReceiptDate { get; set; }
    public string? BillNo { get; set; }
    public DateTime? BillDate { get; set; }
    public DateTime? DueDate { get; set; }
    public string? PONo { get; set; }
    public DateTime? PODate { get; set; }
    public int? RefNo { get; set; }
    public DateTime? RefDate { get; set; }
    public decimal? Quantity { get; set; }
    public byte? Tag { get; set; }
    public bool IsCounterpart { get; set; }
    // Bill voucher reference — set when tagging this payment line to a prior bill
    public string? BillVchType { get; set; }
    public int? BillVchNumber { get; set; }
    public short? BillVchSrNo { get; set; }
    public short? BillVchDataPeriod { get; set; }
}
#endregion

#region Validation DTOs
public class VoucherEntryValidationResultDto
{
    public bool IsValid { get; set; }
    public List<VoucherEntryValidationErrorDto> Errors { get; set; } = new();
    public List<VoucherEntryValidationWarningDto> Warnings { get; set; } = new();
}

public class VoucherEntryValidationErrorDto
{
    public string Field { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? ErrorCode { get; set; }
}

public class VoucherEntryValidationWarningDto
{
    public string Field { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
#endregion

#region Save Result
public class VoucherEntrySaveResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? VoucherType { get; set; }
    public int VoucherNumber { get; set; }
    public List<VoucherEntryValidationErrorDto> Errors { get; set; } = new();
}
#endregion

#region Lookup DTOs
public class VoucherEntryTypeLookupDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Nature { get; set; }
    public int LastNumber { get; set; }
    public bool MonthlyNumber { get; set; }
    public bool DateWiseNumber { get; set; }
}

public class VoucherEntryTransactionTypeLookupDto
{
    public int Code { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? VoucherType { get; set; }
    public bool IsReceipt { get; set; }
}

public class VoucherEntryBankAccountLookupDto
{
    public int BankCode { get; set; }
    public string BankName { get; set; } = string.Empty;
    public string AccountCode { get; set; } = string.Empty;
    public string? AccountNumber { get; set; }
    public bool IsCCAccount { get; set; }
    public decimal? CCLimit { get; set; }
    public decimal CurrentBalance { get; set; }
}

public class VoucherEntryCashAccountLookupDto
{
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public decimal CurrentBalance { get; set; }
}

public class VoucherEntryAccountLookupDto
{
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string? Ledger { get; set; }
    public bool IsControlAccount { get; set; }
    public bool RequiresCostCentre { get; set; }
}

public class VoucherEntryCostCentreLookupDto
{
    public string MainHeadCode { get; set; } = string.Empty;
    public string MainHeadName { get; set; } = string.Empty;
    public string DetailHeadCode { get; set; } = string.Empty;
    public string DetailHeadName { get; set; } = string.Empty;
    public short CostCentreCode { get; set; }
    public string CostCentreName { get; set; } = string.Empty;
}

public class VoucherEntryControlSettingsDto
{
    public short DataPeriod { get; set; }
    public decimal MaxCashPayment { get; set; } = 2_000_000;
    public bool DoNotAllowNegativeCashBalance { get; set; } = true;
    public bool RestrictCashBankInJV { get; set; }
    public int LastReceiptNo { get; set; }
    public string CashAccountCode { get; set; } = "ZA016";
    public string? RoundingOffAccountCode { get; set; }
}

public class VoucherEntryNextNumberDto
{
    public int NextNumber { get; set; }
    public string VoucherType { get; set; } = string.Empty;
}

public class VoucherEntryBalanceDto
{
    public string AccountCode { get; set; } = string.Empty;
    public decimal Balance { get; set; }
}
#endregion

#region Outstanding Bill DTO
public class VoucherEntryOutstandingBillDto
{
    public string VoucherType { get; set; } = string.Empty;
    public int VoucherNumber { get; set; }
    public int SerialNo { get; set; }
    public short DataPeriod { get; set; }
    public decimal BillAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal BalanceAmount { get; set; }
    public string? BillNo { get; set; }
    public DateTime? BillDate { get; set; }
    public DateTime? VoucherDate { get; set; }
}
#endregion

#region TDS Info DTO
public class VoucherEntryPartyTdsInfoDto
{
    public string TdsAcCode { get; set; } = string.Empty;
    public decimal TdsRate { get; set; }
    public string? PanNumber { get; set; }
    public string? PartyName { get; set; }
    public string? PartyType { get; set; }
}
#endregion

#region Display DTO (for view/edit)
public class VoucherEntryDisplayDto
{
    public string VoucherType { get; set; } = string.Empty;
    public int VoucherNumber { get; set; }
    // Data period of the voucher (read-only on edit)
    public short DataPeriod { get; set; }
    public string? DataPeriodName { get; set; }
    public DateTime VoucherDate { get; set; }
    public int TransactionType { get; set; }
    public string? TransactionTypeName { get; set; }
    public string? MasterNarration { get; set; }
    // Cash/Bank account code (from the auto-inserted counterpart line, SerialNo = 0)
    public string? CashBankCode { get; set; }
    // Cheque details (Bank vouchers — from counterpart line)
    public string? ChequeNo { get; set; }
    public DateTime? ChequeDate { get; set; }
    public string? ChequeName { get; set; }
    public SalePaymentReceiptDto? SalesReceipt { get; set; }
    public List<VoucherEntryLineDisplayDto> LineItems { get; set; } = new();
}

public class VoucherEntryLineDisplayDto
{
    public int SerialNo { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public string? AccountName { get; set; }
    public bool DbCrBit { get; set; }
    // "D" or "C" — computed from DbCrBit so JS can read debitCredit directly
    public string DebitCredit => DbCrBit ? "C" : "D";
    public decimal Amount { get; set; }
    public string? Narration1 { get; set; }
    public string? Narration2 { get; set; }
    public string? Narration3 { get; set; }
    public string? BillNo { get; set; }
    public DateTime? BillDate { get; set; }
    public DateTime? DueDate { get; set; }
    public string? PoNo { get; set; }
    public DateTime? PoDate { get; set; }
    public short? CostCentreCode { get; set; }
    public string? CostCentreName { get; set; }
    public string? CostCentreDetail { get; set; }
    public bool RequiresCostCentre { get; set; }
    // carried through so an edit does not lose them
    public int? ReceiptNo { get; set; }
    public DateTime? ReceiptDate { get; set; }
    public int? RefNo { get; set; }
    public DateTime? RefDate { get; set; }
    public decimal? Quantity { get; set; }
    public byte? Tag { get; set; }
    public string? BillVchType { get; set; }
    public int? BillVchNumber { get; set; }
    public short? BillVchSrNo { get; set; }
    public short? BillVchDataPeriod { get; set; }
}
#endregion
