namespace DigisureERP.Domain.Entities;

public class AuditLogDetail
{
    public long    Id         { get; set; }
    public long    AuditLogId { get; set; }
    public string  FieldName  { get; set; } = string.Empty;
    public string? OldValue   { get; set; }
    public string? NewValue   { get; set; }
}
