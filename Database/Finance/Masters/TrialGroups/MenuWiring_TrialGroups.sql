-- ============================================================================
-- Menu Wiring: Trial Groups Master
-- Run AFTER the Finance Masters parent permission is already in place.
-- ============================================================================

DECLARE @ParentId INT;
SELECT @ParentId = Id FROM dbo.Permissions WHERE PermissionCode = N'MASTERS_FINANCE';

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_FINANCE_TRIAL_GROUPS')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, Module, OrderIndex)
    VALUES (
        N'MANAGE_FINANCE_TRIAL_GROUPS',
        N'Trial Groups',
        @ParentId,
        N'/Finance/Master/TrialGroups/Index',
        N'bi-diagram-3',
        N'Finance',
        55
    );
END

DECLARE @PermId INT, @RoleId INT;
SELECT @PermId = Id FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_FINANCE_TRIAL_GROUPS';
SELECT @RoleId = Id FROM dbo.Roles WHERE Name = N'Admin';

IF @PermId IS NOT NULL AND @RoleId IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT 1 FROM dbo.RolePermissions WHERE RoleId = @RoleId AND PermissionId = @PermId)
    BEGIN
        INSERT INTO dbo.RolePermissions (RoleId, PermissionId, CanView, CanAdd, CanEdit, CanDelete)
        VALUES (@RoleId, @PermId, 1, 1, 1, 1);
    END
END

SELECT 'Done. Trial Groups menu item added.' AS Result;
