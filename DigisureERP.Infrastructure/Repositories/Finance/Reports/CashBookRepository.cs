using System.Data;
using Dapper;
using DigisureERP.Application.DTOs.Finance.Reports;
using DigisureERP.Application.Interfaces.Finance.Reports;
using DigisureERP.Infrastructure.Persistence;

namespace DigisureERP.Infrastructure.Repositories.Finance.Reports;

public class CashBookRepository : ICashBookRepository
{
    private readonly DapperContext _ctx;
    public CashBookRepository(DapperContext ctx) => _ctx = ctx;

    #region GetCashBookAsync
    public async Task<CashBookResultDto> GetCashBookAsync(CashBookRequestDto dto)
    {
        var p = new DynamicParameters();
        p.Add("@CashAccountCode", dto.CashAccountCode);
        p.Add("@FromDate",        dto.FromDate.Date);
        p.Add("@ToDate",          dto.ToDate.Date);
        p.Add("@PostedOnly",      dto.PostedOnly);
        p.Add("@ShowContra",      dto.ShowContra);

        using var multi = await _ctx.Connection.QueryMultipleAsync(
            "[Finance].[CashBook_GetReport]", p,
            commandType: CommandType.StoredProcedure,
            commandTimeout: 120);

        var summary = await multi.ReadFirstOrDefaultAsync<CashBookSummaryDto>();
        var rows    = (await multi.ReadAsync<CashBookRowDto>()).ToList();
        return new CashBookResultDto { Summary = summary, Rows = rows };
    }
    #endregion

    #region GetCashBankBookAsync
    public async Task<CashBankBookResultDto> GetCashBankBookAsync(CashBankBookRequestDto dto)
    {
        var p = new DynamicParameters();
        p.Add("@CashAccountCode", dto.CashAccountCode);
        p.Add("@FromDate",        dto.FromDate.Date);
        p.Add("@ToDate",          dto.ToDate.Date);
        p.Add("@PostedOnly",      dto.PostedOnly);
        p.Add("@ShowContra",      dto.ShowContra);
        p.Add("@BankCode1",       dto.BankCode1);
        p.Add("@BankCode2",       dto.BankCode2);
        p.Add("@BankCode3",       dto.BankCode3);
        p.Add("@AllBanks",        dto.AllBanks);

        using var multi = await _ctx.Connection.QueryMultipleAsync(
            "[Finance].[CashBankBook_GetReport]", p,
            commandType: CommandType.StoredProcedure,
            commandTimeout: 120);

        var summary = await multi.ReadFirstOrDefaultAsync<CashBankBookSummaryDto>();
        var rows    = (await multi.ReadAsync<CashBankBookRowDto>()).ToList();
        return new CashBankBookResultDto { Summary = summary, Rows = rows };
    }
    #endregion
}
