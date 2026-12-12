namespace DigisureERP.Domain.Entities;

public class Permission
{
    public int Id { get; set; }
    public string PermissionCode { get; set; } = string.Empty;
    public string PermissionName { get; set; } = string.Empty;
    public int? MenuParentId { get; set; }
    public string? Url { get; set; }
    public string? Icon { get; set; }
    public string? Module { get; set; }
    public int OrderIndex { get; set; }
    public bool IsAssignable { get; set; }
}
