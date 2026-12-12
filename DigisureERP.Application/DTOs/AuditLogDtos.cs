namespace DigisureERP.Application.DTOs;

public class AuditLogDto
{
    public long     Id          { get; set; }
    public string   TableName   { get; set; } = string.Empty;
    public int      RecordId    { get; set; }
    public string   Action      { get; set; } = string.Empty;
    public int?     UserId      { get; set; }
    public string?  UserName    { get; set; }
    public DateTime LoggedAt    { get; set; }
    public int      ChangeCount { get; set; }
}

public class AuditLogDetailDto
{
    public long    Id         { get; set; }
    public long    AuditLogId { get; set; }
    public string  FieldName  { get; set; } = string.Empty;
    public string? OldValue   { get; set; }
    public string? NewValue   { get; set; }
}

public class AuditLogQueryDto
{
    public List<string>? TableNames { get; set; }
    public List<string>? Actions    { get; set; }
    public List<string>? UserNames  { get; set; }
    public DateTime?     FromDate   { get; set; }
    public DateTime?     ToDate     { get; set; }
    public int           Page       { get; set; } = 1;
    public int           PageSize   { get; set; } = 50;
}

public class PagedResult<T>
{
    public List<T> Items      { get; set; } = new();
    public int     TotalCount { get; set; }
    public int     Page       { get; set; }
    public int     PageSize   { get; set; }
    public int     TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;
}
