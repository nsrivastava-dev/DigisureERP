-- ============================================================================
-- Menu Wiring: Bill Reconciliation (Tag Debtors / Creditors)
-- Run AFTER the Finance Activities parent permission is already in place.
-- ============================================================================

DECLARE @ParentId INT;
SELECT @ParentId = Id FROM dbo.Permissions WHERE PermissionCode = N'ACTIVITIES_FINANCE';

-- 1. API-level permission (used by [HasPermission] on the API controller)
IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_FINANCE_BILL_RECO')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, Module, OrderIndex)
    VALUES (
        N'MANAGE_FINANCE_BILL_RECO',
        N'Bill Reconciliation (Tag Debtors/Creditors)',
        @ParentId,
        N'/Finance/Activities/BillReco/Index',
        N'bi-link-45deg',
        N'Finance',
        50
    );
END

-- 2. Grant to Admin role
DECLARE @PermId INT, @RoleId INT;
SELECT @PermId = Id FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_FINANCE_BILL_RECO';
SELECT @RoleId = Id FROM dbo.Roles WHERE Name = N'Admin';

IF @PermId IS NOT NULL AND @RoleId IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT 1 FROM dbo.RolePermissions WHERE RoleId = @RoleId AND PermissionId = @PermId)
    BEGIN
        INSERT INTO dbo.RolePermissions (RoleId, PermissionId, CanView, CanAdd, CanEdit, CanDelete)
        VALUES (@RoleId, @PermId, 1, 1, 1, 1);
    END
END
