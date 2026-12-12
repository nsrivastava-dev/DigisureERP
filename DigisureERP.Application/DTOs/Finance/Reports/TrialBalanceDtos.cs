//==============================Application@DTOs==============================
//== AUTHOR NAME : Raja
//== CREATE DATE : 24 Sep 2026
//============================================================================
namespace DigisureERP.Application.DTOs.Finance.Reports;

#region Finance_TrialBalanceItemDto
public class Finance_TrialBalanceItemDto
{
    public string Id { get; set; } = string.Empty;
    public string? ParentId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Level { get; set; }
    public bool IsGroup { get; set; }
    public string StatementType { get; set; } = "NA";
    public int DisplayOrder { get; set; }
    public decimal OpeningDr { get; set; }
    public decimal OpeningCr { get; set; }
    public decimal TxDr { get; set; }
    public decimal TxCr { get; set; }
    public decimal ClosingDr { get; set; }
    public decimal ClosingCr { get; set; }
    public int AccountCount { get; set; }
    public bool IsControlAccount { get; set; }
    public string? LedgerCode { get; set; }
    public string? LedgerName { get; set; }
}
#endregion

#region Finance_TrialBalanceSummaryDto
public class Finance_TrialBalanceSummaryDto
{
    public decimal TotalOpeningDr { get; set; }
    public decimal TotalOpeningCr { get; set; }
    public decimal TotalTxDr { get; set; }
    public decimal TotalTxCr { get; set; }
    public decimal TotalClosingDr { get; set; }
    public decimal TotalClosingCr { get; set; }
    public decimal TxDifference => TotalTxDr - TotalTxCr;
    public bool IsBalanced => Math.Abs(TxDifference) < 0.01m;
    public int TotalGLAccounts { get; set; }
    public int TotalGroups { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string FinancialYear { get; set; } = string.Empty;
}
#endregion

#region Finance_TrialBalanceApiResponse
public class Finance_TrialBalanceApiResponse
{
    public bool Success { get; set; } = true;
    public string Message { get; set; } = string.Empty;
    public List<Finance_TrialBalanceItemDto> Data { get; set; } = new();
    public Finance_TrialBalanceSummaryDto Summary { get; set; } = new();
}
#endregion

#region Finance_TrialGroupLeafDto
public class Finance_TrialGroupLeafDto
{
    public string GroupCode { get; set; } = string.Empty;
    public string GroupName { get; set; } = string.Empty;
    public string StatementType { get; set; } = "BS";
    public int DisplayOrder { get; set; }
}
#endregion

#region Finance_AccountMappingItemDto
public class Finance_AccountMappingItemDto
{
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string? GroupCode { get; set; }
    public string? GroupName { get; set; }
    public string? StatementType { get; set; }
    public decimal OpeningDr { get; set; }
    public decimal OpeningCr { get; set; }
    public decimal TxDr { get; set; }
    public decimal TxCr { get; set; }
    public decimal ClosingDr { get; set; }
    public decimal ClosingCr { get; set; }
    public bool IsAssigned => !string.IsNullOrEmpty(GroupCode) && GroupCode != "UNASSIGNED";
}
#endregion

#region Finance_AssignGroupRequest
public class Finance_AssignGroupRequest
{
    public List<string> AccountCodes { get; set; } = new();
    public string? GroupCode { get; set; }
}
#endregion

#region Finance_AssignGroupResponse
public class Finance_AssignGroupResponse
{
    public bool Success { get; set; } = true;
    public string Message { get; set; } = string.Empty;
    public int UpdatedCount { get; set; }
}
#endregion
