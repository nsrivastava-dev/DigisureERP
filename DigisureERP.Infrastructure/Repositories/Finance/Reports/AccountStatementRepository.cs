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

public class AccountStatementRepository : IAccountStatementRepository
{
    private readonly DapperContext _ctx;
    public AccountStatementRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAccountsListAsync
    public async Task<List<Finance_AccountLookupDto>> GetAccountsListAsync(string? searchTerm = null)
    {
        const string sql = @"
            SELECT A_CODE AS AccountCode, A_NAME AS AccountName
            FROM Finance.Accounts
            WHERE (@Term IS NULL OR @Term = '' OR A_CODE LIKE '%' + @Term + '%' OR A_NAME LIKE '%' + @Term + '%')
            ORDER BY A_NAME";

        var accounts = (await _ctx.Connection.QueryAsync<Finance_AccountLookupDto>(
            sql,
            new { Term = searchTerm?.Trim() },
            transaction: _ctx.Transaction
        )).ToList();

        return accounts;
    }
    #endregion

    #region GetAccountStatementAsync
    public async Task<Finance_AccountStatementApiResponse> GetAccountStatementAsync(
        string accountCode,
        DateTime fromDate,
        DateTime toDate,
        bool onlyPosted = false,
        bool showContra = true)
    {
        if (string.IsNullOrWhiteSpace(accountCode))
            return new Finance_AccountStatementApiResponse { Success = false, Message = "Account Code is required." };

        var parameters = new DynamicParameters();
        parameters.Add("@AccountCode", accountCode.Trim(), DbType.String);
        parameters.Add("@FromDate", fromDate.Date, DbType.Date);
        parameters.Add("@ToDate", toDate.Date, DbType.Date);
        parameters.Add("@OnlyPosted", onlyPosted, DbType.Boolean);
        parameters.Add("@ShowContra", showContra, DbType.Boolean);

        using var multi = await _ctx.Connection.QueryMultipleAsync(
            "Finance.usp_GetAccountStatement",
            parameters,
            transaction: _ctx.Transaction,
            commandType: CommandType.StoredProcedure,
            commandTimeout: 120
        );

        var summary = await multi.ReadFirstOrDefaultAsync<Finance_AccountStatementSummaryDto>();
        var items   = (await multi.ReadAsync<Finance_AccountStatementItemDto>()).ToList();

        if (summary == null || summary.AccountName == "Account Not Found")
            return new Finance_AccountStatementApiResponse
            {
                Success = false,
                Message = $"Account code '{accountCode}' was not found in the system."
            };

        return new Finance_AccountStatementApiResponse
        {
            Success = true,
            Message = $"Loaded {items.Count} transactions successfully.",
            Summary = summary,
            Data    = items
        };
    }
    #endregion
}
