using System.Data;
using Dapper;
using DigisureERP.Application.DTOs.Finance.Reports;
using DigisureERP.Application.Interfaces.Finance.Reports;
using DigisureERP.Infrastructure.Persistence;

//==============================Infrastructure@Repositories===================
//== AUTHOR NAME : Raja
//== CREATE DATE : 24 Sep 2026
//============================================================================
namespace DigisureERP.Infrastructure.Repositories.Finance.Reports;
public class TrialBalanceRepository : ITrialBalanceRepository
{
    private readonly DapperContext _ctx;
    public TrialBalanceRepository(DapperContext ctx) => _ctx = ctx;

    #region GetTrialBalanceAsync
    public async Task<Finance_TrialBalanceApiResponse> GetTrialBalanceAsync(DateTime fromDate, DateTime toDate, bool showZeroBalances)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@FromDate", fromDate.Date, DbType.Date);
        parameters.Add("@ToDate", toDate.Date, DbType.Date);
        parameters.Add("@ShowZeroBalances", showZeroBalances, DbType.Boolean);

        var items = (await _ctx.Connection.QueryAsync<Finance_TrialBalanceItemDto>(
            "[Finance].[usp_GetGLTrialBalance]",
            parameters,
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction,
            commandTimeout: 300
        )).ToList();

        var accountNodes = items.Where(x => !x.IsGroup).ToList();
        var groupNodes   = items.Where(x => x.IsGroup).ToList();

        var summary = new Finance_TrialBalanceSummaryDto
        {
            TotalOpeningDr  = accountNodes.Sum(x => x.OpeningDr),
            TotalOpeningCr  = accountNodes.Sum(x => x.OpeningCr),
            TotalTxDr       = accountNodes.Sum(x => x.TxDr),
            TotalTxCr       = accountNodes.Sum(x => x.TxCr),
            TotalClosingDr  = accountNodes.Sum(x => x.ClosingDr),
            TotalClosingCr  = accountNodes.Sum(x => x.ClosingCr),
            TotalGLAccounts = accountNodes.Count,
            TotalGroups     = groupNodes.Count,
            CompanyName     = string.Empty,
            FinancialYear   = $"FY {fromDate:yyyy}-{toDate:yyyy}"
        };

        try
        {
            var ctrl = await _ctx.Connection.QueryFirstOrDefaultAsync<dynamic>(
                "SELECT TOP 1 CN_NAME, CN_YEAR FROM Finance.CONTROL",
                transaction: _ctx.Transaction
            );
            if (ctrl != null)
            {
                if (!string.IsNullOrWhiteSpace((string?)ctrl.CN_NAME))
                    summary.CompanyName = ((string)ctrl.CN_NAME).Trim();
                if (ctrl.CN_YEAR != null)
                    summary.FinancialYear = $"FY {ctrl.CN_YEAR}";
            }
        }
        catch { /* fallback — CONTROL table may not exist in all environments */ }

        return new Finance_TrialBalanceApiResponse
        {
            Success = true,
            Message = $"Loaded {items.Count} items ({accountNodes.Count} accounts across {groupNodes.Count} groups).",
            Data    = items,
            Summary = summary
        };
    }
    #endregion

    #region GetLeafGroupsAsync
    public async Task<List<Finance_TrialGroupLeafDto>> GetLeafGroupsAsync()
    {
        const string sql = @"
            SELECT GroupCode, GroupName, StatementType, DisplayOrder
            FROM Finance.TrialGroups
            WHERE IsLastLevel = 1
            ORDER BY CASE WHEN StatementType = 'BS' THEN 1 ELSE 2 END, DisplayOrder;";

        var result = await _ctx.Connection.QueryAsync<Finance_TrialGroupLeafDto>(
            sql,
            transaction: _ctx.Transaction
        );
        return result.ToList();
    }
    #endregion

    #region GetAccountMappingListAsync
    public async Task<List<Finance_AccountMappingItemDto>> GetAccountMappingListAsync(DateTime fromDate, DateTime toDate, bool unassignedOnly)
    {
        var leafGroups = (await GetLeafGroupsAsync()).ToDictionary(g => g.GroupCode, g => g);

        var parameters = new DynamicParameters();
        parameters.Add("@FromDate", fromDate.Date, DbType.Date);
        parameters.Add("@ToDate", toDate.Date, DbType.Date);
        parameters.Add("@ShowZeroBalances", true, DbType.Boolean);

        var items = (await _ctx.Connection.QueryAsync<Finance_TrialBalanceItemDto>(
            "[Finance].[usp_GetGLTrialBalance]",
            parameters,
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction,
            commandTimeout: 300
        )).Where(x => !x.IsGroup).ToList();

        var result = new List<Finance_AccountMappingItemDto>();
        foreach (var item in items)
        {
            string? grpCode = (string.IsNullOrEmpty(item.ParentId) || item.ParentId == "UNASSIGNED") ? null : item.ParentId;
            string? grpName = null;
            string? stmtType = null;

            if (grpCode != null && leafGroups.TryGetValue(grpCode, out var grp))
            {
                grpName  = grp.GroupName;
                stmtType = grp.StatementType;
            }

            if (unassignedOnly && !string.IsNullOrEmpty(grpCode))
                continue;

            result.Add(new Finance_AccountMappingItemDto
            {
                AccountCode  = item.Code,
                AccountName  = item.Name,
                GroupCode    = grpCode,
                GroupName    = grpName,
                StatementType = stmtType,
                OpeningDr    = item.OpeningDr,
                OpeningCr    = item.OpeningCr,
                TxDr         = item.TxDr,
                TxCr         = item.TxCr,
                ClosingDr    = item.ClosingDr,
                ClosingCr    = item.ClosingCr
            });
        }
        return result;
    }
    #endregion

    #region AssignGroupAsync
    public async Task<Finance_AssignGroupResponse> AssignGroupAsync(List<string> accountCodes, string? groupCode)
    {
        if (accountCodes == null || accountCodes.Count == 0)
            return new Finance_AssignGroupResponse { Success = false, Message = "No accounts were selected for assignment.", UpdatedCount = 0 };

        string? targetGroup = string.IsNullOrWhiteSpace(groupCode) || groupCode.Equals("UNASSIGNED", StringComparison.OrdinalIgnoreCase)
            ? null
            : groupCode.Trim();

        if (targetGroup != null)
        {
            var isValid = await _ctx.Connection.ExecuteScalarAsync<bool>(
                "SELECT CASE WHEN COUNT(*) > 0 THEN 1 ELSE 0 END FROM Finance.TrialGroups WHERE GroupCode = @GroupCode AND IsLastLevel = 1",
                new { GroupCode = targetGroup },
                transaction: _ctx.Transaction
            );

            if (!isValid)
                return new Finance_AssignGroupResponse
                {
                    Success = false,
                    Message = $"Group '{targetGroup}' is either invalid or not a leaf node (IsLastLevel = 1).",
                    UpdatedCount = 0
                };
        }

        const string sql = "UPDATE Finance.Accounts SET A_GroupCode = @GroupCode WHERE A_CODE IN @AccountCodes;";
        var updated = await _ctx.Connection.ExecuteAsync(sql, new { GroupCode = targetGroup, AccountCodes = accountCodes }, transaction: _ctx.Transaction);

        return new Finance_AssignGroupResponse
        {
            Success = true,
            Message = targetGroup != null
                ? $"Successfully assigned {updated} account(s) to group [{targetGroup}]."
                : $"Successfully cleared trial group assignment for {updated} account(s).",
            UpdatedCount = updated
        };
    }
    #endregion
}
