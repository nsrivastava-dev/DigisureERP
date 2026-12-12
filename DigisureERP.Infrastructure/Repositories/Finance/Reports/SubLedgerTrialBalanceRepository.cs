using System.Data;
using Dapper;
using DigisureERP.Application.DTOs.Finance.Reports;
using DigisureERP.Application.Interfaces.Finance.Reports;
using DigisureERP.Infrastructure.Persistence;
using Microsoft.Extensions.Logging;

//==============================Infrastructure@Repositories===================
//== AUTHOR NAME : Raja
//== CREATE DATE : 24 Sep 2026
//============================================================================
namespace DigisureERP.Infrastructure.Repositories.Finance.Reports;

public class SubLedgerTrialBalanceRepository : ISubLedgerTrialBalanceRepository
{
    private readonly DapperContext _ctx;
    private readonly ILogger<SubLedgerTrialBalanceRepository> _logger;
    public SubLedgerTrialBalanceRepository(DapperContext ctx, ILogger<SubLedgerTrialBalanceRepository> logger)
    {
        _ctx    = ctx;
        _logger = logger;
    }

    #region GetSubLedgerTrialBalanceAsync
    public async Task<Finance_SubLedgerTrialBalanceApiResponse> GetSubLedgerTrialBalanceAsync(
        string ledgerCode,
        DateTime fromDate,
        DateTime toDate,
        bool showZeroBalances)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@LedgerCode",       ledgerCode.Trim(), DbType.String);
        parameters.Add("@FromDate",         fromDate.Date,     DbType.Date);
        parameters.Add("@ToDate",           toDate.Date,       DbType.Date);
        parameters.Add("@ShowZeroBalances", showZeroBalances,  DbType.Boolean);

        using var multi = await _ctx.Connection.QueryMultipleAsync(
            "Finance.usp_GetSubLedgerTrialBalance",
            parameters,
            transaction: _ctx.Transaction,
            commandType: CommandType.StoredProcedure,
            commandTimeout: 300
        );

        var summary = await multi.ReadFirstOrDefaultAsync<Finance_SubLedgerTrialBalanceSummaryDto>()
                      ?? new Finance_SubLedgerTrialBalanceSummaryDto { LedgerCode = ledgerCode };

        var items = (await multi.ReadAsync<Finance_SubLedgerTrialBalanceItemDto>()).ToList();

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
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load company metadata from Finance.CONTROL");
        }

        return new Finance_SubLedgerTrialBalanceApiResponse
        {
            Success = true,
            Message = $"Loaded {items.Count} sub-accounts for Ledger [{summary.LedgerCode}] {summary.LedgerName}.",
            Summary = summary,
            Data    = items
        };
    }
    #endregion

    #region GetAvailableLedgersAsync
    public async Task<List<Finance_LedgerLookupDto>> GetAvailableLedgersAsync()
    {
        const string sql = @"
            SELECT
                L.L_CODE  AS LedgerCode,
                L.L_NAME  AS LedgerName,
                L.L_AC_CODE AS ControlAccountCode,
                A.A_NAME  AS ControlAccountName,
                COUNT(SubA.A_CODE) AS AccountCount
            FROM Finance.LEDGER L
            LEFT JOIN Finance.ACCOUNTS A    ON A.A_CODE   = L.L_AC_CODE
            LEFT JOIN Finance.ACCOUNTS SubA ON SubA.A_LEDGER = L.L_CODE
            WHERE L.L_CODE IS NOT NULL AND L.L_CODE <> 'Z'
            GROUP BY L.L_CODE, L.L_NAME, L.L_AC_CODE, A.A_NAME
            HAVING COUNT(SubA.A_CODE) > 0
            ORDER BY COUNT(SubA.A_CODE) DESC, L.L_NAME;";

        var list = (await _ctx.Connection.QueryAsync<Finance_LedgerLookupDto>(
            sql, transaction: _ctx.Transaction
        )).ToList();
        return list;
    }
    #endregion
}
