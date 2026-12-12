using Dapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces;
using DigisureERP.Domain.Entities;
using DigisureERP.Infrastructure.Persistence;

namespace DigisureERP.Infrastructure.Repositories;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly DapperContext _ctx;

    public AuditLogRepository(DapperContext ctx) => _ctx = ctx;

    public async Task<(IEnumerable<AuditLog> Items, int Total)> GetPagedAsync(AuditLogQueryDto q)
    {
        var conditions = new List<string>();
        if (q.TableNames?.Count > 0) conditions.Add("al.TableName IN @TableNames");
        if (q.Actions?.Count    > 0) conditions.Add("al.Action    IN @Actions");
        if (q.UserNames?.Count  > 0) conditions.Add("al.UserName  IN @UserNames");
        if (q.FromDate.HasValue)     conditions.Add("al.LoggedAt  >= @FromDate");
        if (q.ToDate.HasValue)       conditions.Add("al.LoggedAt  <  @ToDate");

        var where  = conditions.Count > 0 ? "WHERE " + string.Join(" AND ", conditions) : string.Empty;
        var offset = (q.Page - 1) * q.PageSize;

        var dp = new DynamicParameters();
        if (q.TableNames?.Count > 0) dp.Add("TableNames", q.TableNames);
        if (q.Actions?.Count    > 0) dp.Add("Actions",    q.Actions);
        if (q.UserNames?.Count  > 0) dp.Add("UserNames",  q.UserNames);
        if (q.FromDate.HasValue)     dp.Add("FromDate",   q.FromDate.Value);
        if (q.ToDate.HasValue)       dp.Add("ToDate",     q.ToDate.Value.Date.AddDays(1));

        var countSql = $"SELECT COUNT(*) FROM dbo.AuditLog al {where}";

        var dataSql = $@"
            SELECT al.Id, al.TableName, al.RecordId, al.Action, al.UserId, al.UserName, al.LoggedAt,
                   ald.Id, ald.AuditLogId, ald.FieldName, ald.OldValue, ald.NewValue
            FROM dbo.AuditLog al
            LEFT JOIN dbo.AuditLogDetail ald ON ald.AuditLogId = al.Id
            WHERE al.Id IN (
                SELECT al2.Id FROM dbo.AuditLog al2 {where}
                ORDER BY al2.LoggedAt DESC
                OFFSET {offset} ROWS FETCH NEXT {q.PageSize} ROWS ONLY
            )
            ORDER BY al.LoggedAt DESC, ald.Id";

        var total = await _ctx.Connection.ExecuteScalarAsync<int>(countSql, dp, _ctx.Transaction);

        var logDict = new Dictionary<long, AuditLog>();
        await _ctx.Connection.QueryAsync<AuditLog, AuditLogDetail, AuditLog>(
            dataSql,
            (log, detail) =>
            {
                if (!logDict.TryGetValue(log.Id, out var existing))
                {
                    existing        = log;
                    logDict[log.Id] = existing;
                }
                if (detail != null)
                    existing.Details.Add(detail);
                return existing;
            },
            dp,
            splitOn: "Id",
            transaction: _ctx.Transaction);

        return (logDict.Values, total);
    }

    public async Task<IEnumerable<AuditLogDetail>> GetDetailsByLogIdAsync(long auditLogId) =>
        await _ctx.Connection.QueryAsync<AuditLogDetail>(
            "SELECT * FROM dbo.AuditLogDetail WHERE AuditLogId = @AuditLogId ORDER BY Id",
            new { AuditLogId = auditLogId }, _ctx.Transaction);

    public async Task<IEnumerable<string>> GetDistinctTableNamesAsync() =>
        await _ctx.Connection.QueryAsync<string>(
            "SELECT DISTINCT TableName FROM dbo.AuditLog ORDER BY TableName",
            transaction: _ctx.Transaction);

    public async Task<IEnumerable<string>> GetDistinctUserNamesAsync() =>
        await _ctx.Connection.QueryAsync<string>(
            "SELECT DISTINCT UserName FROM dbo.AuditLog WHERE UserName IS NOT NULL ORDER BY UserName",
            transaction: _ctx.Transaction);
}
