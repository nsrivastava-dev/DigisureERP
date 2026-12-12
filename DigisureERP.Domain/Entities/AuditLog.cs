namespace DigisureERP.Domain.Entities;

public class AuditLog
{
    public long     Id        { get; set; }
    public string   TableName { get; set; } = string.Empty;
    public int      RecordId  { get; set; }
    /// <summary>INSERT | UPDATE | DELETE</summary>
    public string   Action    { get; set; } = string.Empty;
    public int?     UserId    { get; set; }
    public string?  UserName  { get; set; }
    public DateTime LoggedAt  { get; set; }

    public ICollection<AuditLogDetail> Details { get; set; } = new List<AuditLogDetail>();
}
