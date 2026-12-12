using System.Data;
using Dapper;
using DigisureERP.Application.DTOs.Finance.Reports;
using DigisureERP.Application.Interfaces.Finance.Reports;
using DigisureERP.Infrastructure.Persistence;

//==============================Infrastructure@Repositories===================
//== AUTHOR NAME : Raja
//== CREATE DATE : 29 Oct 2026
//============================================================================
namespace DigisureERP.Infrastructure.Repositories.Finance.Reports;

public class BalanceSheetRepository(DapperContext ctx) : IBalanceSheetRepository
{
    public async Task<BalanceSheetResultDto> GetFaceAsync(DateTime asOnDate, DateTime? prevAsOnDate)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@AsOnDate",     asOnDate.Date,      DbType.Date);
        parameters.Add("@PrevAsOnDate", prevAsOnDate?.Date, DbType.Date);

        using var multi = await ctx.Connection.QueryMultipleAsync(
            "Finance.BalanceSheet_GetFace",
            parameters,
            transaction:    ctx.Transaction,
            commandType:    CommandType.StoredProcedure,
            commandTimeout: 120);

        var meta = await multi.ReadFirstOrDefaultAsync<BalanceSheetMetaDto>();
        var rows = (await multi.ReadAsync<BalanceSheetRowDto>()).ToList();

        return new BalanceSheetResultDto
        {
            Success = true,
            Message = $"Balance Sheet as at {asOnDate:dd MMM yyyy}",
            Meta    = meta,
            Rows    = rows
        };
    }
}
