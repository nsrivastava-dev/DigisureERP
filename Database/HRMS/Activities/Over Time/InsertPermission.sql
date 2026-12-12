DECLARE @ParentId INT = 25;
DECLARE @OrderIndex INT;

SELECT @OrderIndex = ISNULL(MAX(OrderIndex), 0) + 1
FROM dbo.Permissions
WHERE MenuParentId = @ParentId AND OrderIndex < 100;

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_HRMS_OVER_TIME')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, Module, OrderIndex, IsAssignable)
    VALUES (N'MANAGE_HRMS_OVER_TIME', N'Over Time Entry', @ParentId,
            N'/hrms/activities/overtime/Index', N'bi-table', N'HRMS', @OrderIndex, 1);
END

DECLARE @AdminRoleId INT;
SELECT @AdminRoleId = Id FROM dbo.Roles WHERE [Name] = N'Admin';

IF @AdminRoleId IS NULL
BEGIN
    RAISERROR('Admin role not found in dbo.Roles.', 16, 1);
    RETURN;
END

DECLARE @OtPermId INT;
SELECT @OtPermId = Id FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_HRMS_OVER_TIME';

IF NOT EXISTS (SELECT 1 FROM dbo.RolePermissions WHERE RoleId = @AdminRoleId AND PermissionId = @OtPermId)
BEGIN
    INSERT INTO dbo.RolePermissions (RoleId, PermissionId, CanView, CanAdd, CanEdit, CanDelete)
    VALUES (@AdminRoleId, @OtPermId, 1, 1, 1, 1);
END

SELECT p.Id, p.PermissionCode, p.PermissionName, p.MenuParentId, p.Url, p.Module, p.OrderIndex, p.IsAssignable,
       rp.CanView, rp.CanAdd, rp.CanEdit, rp.CanDelete
FROM dbo.Permissions p
LEFT JOIN dbo.RolePermissions rp ON rp.PermissionId = p.Id AND rp.RoleId = @AdminRoleId
WHERE p.PermissionCode = N'MANAGE_HRMS_OVER_TIME';