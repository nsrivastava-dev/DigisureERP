using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;

namespace DigisureERP.Application.Interfaces;

public interface IAuditLogRepository
{
    Task<(IEnumerable<AuditLog> Items, int Total)> GetPagedAsync(AuditLogQueryDto query);
    Task<IEnumerable<AuditLogDetail>> GetDetailsByLogIdAsync(long auditLogId);
    Task<IEnumerable<string>> GetDistinctTableNamesAsync();
    Task<IEnumerable<string>> GetDistinctUserNamesAsync();
}
