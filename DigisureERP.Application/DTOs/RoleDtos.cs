namespace DigisureERP.Application.DTOs;

public class RoleDto
{
    public int    Id          { get; set; }
    public string Name        { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool   IsActive    { get; set; }
}

public class CreateRoleDto
{
    public string  Name        { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class UpdateRoleDto
{
    public string  Name        { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool    IsActive    { get; set; } = true;
}

public class PermissionDto
{
    public int Id { get; set; }
    public string PermissionCode { get; set; } = string.Empty;
    public string PermissionName { get; set; } = string.Empty;
    public int? MenuParentId { get; set; }
    public string? Url { get; set; }
    public string? Icon { get; set; }
    public string? Module { get; set; }
    public int OrderIndex { get; set; }
}

public class MenuItemDto
{
    public int Id { get; set; }
    public string PermissionCode { get; set; } = string.Empty;
    public string PermissionName { get; set; } = string.Empty;
    public int? MenuParentId { get; set; }
    public string? Url { get; set; }
    public string? Icon { get; set; }
    public string? Module { get; set; }
    public int OrderIndex { get; set; }
    public List<MenuItemDto> Children { get; set; } = [];
}

/// <summary>The four access flags for a single permission.</summary>
public class PermissionActionsDto
{
    public bool CanView   { get; set; }
    public bool CanAdd    { get; set; }
    public bool CanEdit   { get; set; }
    public bool CanDelete { get; set; }
}

/// <summary>Action verbs for service-level permission checks (Application-layer mirror of the API's PermissionOp).</summary>
public enum PermissionAction { View, Add, Edit, Delete }

public class UserPermissionsDto
{
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public IReadOnlyList<string> PermissionCodes { get; set; } = [];
    public IReadOnlyList<MenuItemDto> MenuItems { get; set; } = [];

    /// <summary>Effective permission map (code → V/A/E/D) after role-union + user overrides.</summary>
    public IReadOnlyDictionary<string, PermissionActionsDto> Permissions { get; set; }
        = new Dictionary<string, PermissionActionsDto>();
}

public class RolePermissionGrantDto
{
    public int PermissionId { get; set; }
    public string PermissionCode { get; set; } = string.Empty;
    public string PermissionName { get; set; } = string.Empty;
    public int? MenuParentId { get; set; }
    public string? Module { get; set; }
    public int OrderIndex { get; set; }
    public bool CanView { get; set; }
    public bool CanAdd { get; set; }
    public bool CanEdit { get; set; }
    public bool CanDelete { get; set; }
}

public class RolePermissionDto
{
    public int                                 RoleId      { get; set; }
    public string                              RoleName    { get; set; } = string.Empty;
    public IEnumerable<RolePermissionGrantDto> Permissions { get; set; } = [];
}

/// <summary>A user's effective permission grid for the Admin matrix (User target).</summary>
public class UserPermissionDto
{
    public int                                 UserId      { get; set; }
    public string                              UserName    { get; set; } = string.Empty;
    public IEnumerable<RolePermissionGrantDto> Permissions { get; set; } = [];
}

public class AssignPermissionDto
{
    public int RoleId       { get; set; }
    public int PermissionId { get; set; }
}

public class RolePermissionGrantInputDto
{
    public int  PermissionId { get; set; }
    public bool CanView      { get; set; }
    public bool CanAdd       { get; set; }
    public bool CanEdit      { get; set; }
    public bool CanDelete    { get; set; }
}

public class SetRolePermissionsDto
{
    public List<RolePermissionGrantInputDto> Permissions { get; set; } = [];
}
