using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces;

namespace DigisureERP.Application.Services;

public class AuditLogService
{
    private readonly IUnitOfWork _uow;

    public AuditLogService(IUnitOfWork uow) => _uow = uow;

    public async Task<PagedResult<AuditLogDto>> GetPagedAsync(AuditLogQueryDto query)
    {
        var (items, total) = await _uow.AuditLogs.GetPagedAsync(query);

        var dtos = items.Select(a => new AuditLogDto
        {
            Id          = a.Id,
            TableName   = a.TableName,
            RecordId    = a.RecordId,
            Action      = a.Action,
            UserId      = a.UserId,
            UserName    = a.UserName,
            LoggedAt    = a.LoggedAt,
            ChangeCount = a.Details.Count
        }).ToList();

        return new PagedResult<AuditLogDto>
        {
            Items      = dtos,
            TotalCount = total,
            Page       = query.Page,
            PageSize   = query.PageSize
        };
    }

    public async Task<IEnumerable<AuditLogDetailDto>> GetDetailsAsync(long auditLogId)
    {
        var rows = await _uow.AuditLogs.GetDetailsByLogIdAsync(auditLogId);
        return rows.Select(r => new AuditLogDetailDto
        {
            Id         = r.Id,
            AuditLogId = r.AuditLogId,
            FieldName  = r.FieldName,
            OldValue   = r.OldValue,
            NewValue   = r.NewValue
        });
    }

    public Task<IEnumerable<string>> GetTableNamesAsync()
        => _uow.AuditLogs.GetDistinctTableNamesAsync();

    public Task<IEnumerable<string>> GetUserNamesAsync()
        => _uow.AuditLogs.GetDistinctUserNamesAsync();
}
