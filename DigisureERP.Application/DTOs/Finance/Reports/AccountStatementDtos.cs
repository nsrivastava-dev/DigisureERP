//==============================Application@DTOs==============================
//== AUTHOR NAME : Raja
//== CREATE DATE : 24 Sep 2026
//============================================================================
namespace DigisureERP.Application.DTOs.Finance.Reports;

#region Finance_AccountStatementSummaryDto
public class Finance_AccountStatementSummaryDto
{
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public decimal OpeningBalance { get; set; }
    public string OpeningDrCr { get; set; } = "Dr";
    public decimal OpeningDebit { get; set; }
    public decimal OpeningCredit { get; set; }
    public decimal PeriodDebit { get; set; }
    public decimal PeriodCredit { get; set; }
    public decimal ClosingBalance { get; set; }
    public string ClosingDrCr { get; set; } = "Dr";
    public decimal ClosingDebit { get; set; }
    public decimal ClosingCredit { get; set; }
    public int TransactionCount { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string FinancialYear { get; set; } = string.Empty;
}
#endregion

#region Finance_AccountStatementItemDto
public class Finance_AccountStatementItemDto
{
    public long RowNum { get; set; }
    public string Book { get; set; } = string.Empty;
    public DateTime VoucherDate { get; set; }
    public string VoucherType { get; set; } = string.Empty;
    public int VoucherNumber { get; set; }
    public int SrNo { get; set; }
    public string ChequeNo { get; set; } = string.Empty;
    public DateTime? ChequeDate { get; set; }
    public string RefNo { get; set; } = string.Empty;
    public DateTime? RefDate { get; set; }
    public decimal DebitAmount { get; set; }
    public decimal CreditAmount { get; set; }
    public decimal RunningBalance { get; set; }
    public string RunningDrCr { get; set; } = "Dr";
    public string Narration { get; set; } = string.Empty;
}
#endregion

#region Finance_AccountLookupDto
public class Finance_AccountLookupDto
{
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string DisplayText => $"[{AccountCode}] {AccountName}";
}
#endregion

#region Finance_AccountStatementApiResponse
public class Finance_AccountStatementApiResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public Finance_AccountStatementSummaryDto? Summary { get; set; }
    public List<Finance_AccountStatementItemDto> Data { get; set; } = new();
}
#endregion
