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

public class ProfitLossRepository(DapperContext ctx) : IProfitLossRepository
{
    public async Task<ProfitLossResultDto> GetFaceAsync(DateTime fromDate, DateTime toDate, DateTime? prevFromDate, DateTime? prevToDate)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@FromDate",     fromDate.Date,     DbType.Date);
        parameters.Add("@ToDate",       toDate.Date,       DbType.Date);
        parameters.Add("@PrevFromDate", prevFromDate?.Date, DbType.Date);
        parameters.Add("@PrevToDate",   prevToDate?.Date,   DbType.Date);

        using var multi = await ctx.Connection.QueryMultipleAsync(
            "Finance.ProfitLoss_GetFace",
            parameters,
            transaction:    ctx.Transaction,
            commandType:    CommandType.StoredProcedure,
            commandTimeout: 120);

        var meta = await multi.ReadFirstOrDefaultAsync<ProfitLossMetaDto>();
        var rows = (await multi.ReadAsync<ProfitLossRowDto>()).ToList();

        return new ProfitLossResultDto
        {
            Success = true,
            Message = $"Profit & Loss for {fromDate:dd MMM yyyy} to {toDate:dd MMM yyyy}",
            Meta    = meta,
            Rows    = rows
        };
    }
}
