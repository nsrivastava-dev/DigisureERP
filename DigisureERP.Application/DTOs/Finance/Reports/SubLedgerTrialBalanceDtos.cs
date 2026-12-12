//==============================Application@DTOs==============================
//== AUTHOR NAME : Raja
//== CREATE DATE : 24 Sep 2026
//============================================================================
namespace DigisureERP.Application.DTOs.Finance.Reports;

#region Finance_SubLedgerTrialBalanceSummaryDto
public class Finance_SubLedgerTrialBalanceSummaryDto
{
    public string LedgerCode { get; set; } = string.Empty;
    public string LedgerName { get; set; } = string.Empty;
    public string? ControlAccountCode { get; set; }
    public string? ControlAccountName { get; set; }
    public decimal TotalOpeningDr { get; set; }
    public decimal TotalOpeningCr { get; set; }
    public decimal TotalTxDr { get; set; }
    public decimal TotalTxCr { get; set; }
    public decimal TotalClosingDr { get; set; }
    public decimal TotalClosingCr { get; set; }
    public decimal TxDifference => TotalTxDr - TotalTxCr;
    public int TotalSubAccounts { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string FinancialYear { get; set; } = string.Empty;
}
#endregion

#region Finance_SubLedgerTrialBalanceItemDto
public class Finance_SubLedgerTrialBalanceItemDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal OpeningDr { get; set; }
    public decimal OpeningCr { get; set; }
    public decimal TxDr { get; set; }
    public decimal TxCr { get; set; }
    public decimal ClosingDr { get; set; }
    public decimal ClosingCr { get; set; }
}
#endregion

#region Finance_SubLedgerTrialBalanceApiResponse
public class Finance_SubLedgerTrialBalanceApiResponse
{
    public bool Success { get; set; } = true;
    public string Message { get; set; } = string.Empty;
    public Finance_SubLedgerTrialBalanceSummaryDto Summary { get; set; } = new();
    public List<Finance_SubLedgerTrialBalanceItemDto> Data { get; set; } = new();
}
#endregion

#region Finance_LedgerLookupDto
public class Finance_LedgerLookupDto
{
    public string LedgerCode { get; set; } = string.Empty;
    public string LedgerName { get; set; } = string.Empty;
    public string? ControlAccountCode { get; set; }
    public string? ControlAccountName { get; set; }
    public int AccountCount { get; set; }
    public string DisplayText => $"[{LedgerCode}] {LedgerName} ({AccountCount} accounts)";
}
#endregion
