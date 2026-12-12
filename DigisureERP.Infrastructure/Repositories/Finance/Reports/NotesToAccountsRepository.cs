using System.Data;
using Dapper;
using DigisureERP.Application.DTOs.Finance.Reports;
using DigisureERP.Application.Interfaces.Finance.Reports;
using DigisureERP.Infrastructure.Persistence;

namespace DigisureERP.Infrastructure.Repositories.Finance.Reports;

public class NotesToAccountsRepository(DapperContext ctx) : INotesToAccountsRepository
{
    public async Task<NotesToAccountsResultDto> GetReportAsync(
        DateTime asOnDate, DateTime? fromDate, DateTime? toDate,
        DateTime? prevAsOnDate, DateTime? prevFromDate, DateTime? prevToDate)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@AsOnDate",     asOnDate.Date,         DbType.Date);
        parameters.Add("@FromDate",     fromDate?.Date,        DbType.Date);
        parameters.Add("@ToDate",       toDate?.Date,          DbType.Date);
        parameters.Add("@PrevAsOnDate", prevAsOnDate?.Date,    DbType.Date);
        parameters.Add("@PrevFromDate", prevFromDate?.Date,    DbType.Date);
        parameters.Add("@PrevToDate",   prevToDate?.Date,      DbType.Date);

        using var multi = await ctx.Connection.QueryMultipleAsync(
            "Finance.NotesToAccounts_GetReport",
            parameters,
            transaction:    ctx.Transaction,
            commandType:    CommandType.StoredProcedure,
            commandTimeout: 120);

        var meta  = await multi.ReadFirstOrDefaultAsync<NotesToAccountsMetaDto>();
        var notes = (await multi.ReadAsync<NotesToAccountsHeaderDto>()).ToList();
        var lines = (await multi.ReadAsync<NotesToAccountsLineDto>()).ToList();

        return new NotesToAccountsResultDto
        {
            Success = true,
            Message = $"Notes to Accounts as at {asOnDate:dd MMM yyyy}",
            Meta    = meta,
            Notes   = notes,
            Lines   = lines
        };
    }
}
