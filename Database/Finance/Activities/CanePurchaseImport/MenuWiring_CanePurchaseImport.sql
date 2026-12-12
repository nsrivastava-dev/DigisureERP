USE [DigisureERP]
GO
-- ==============================================================================
-- AUTHOR      : Raja
-- CREATE DATE : 31.Oct.2026
-- DESCRIPTION : Menu wiring – Cane Purchase Import under Finance Activities
-- ==============================================================================
DECLARE @ParentId INT;
SELECT @ParentId = Id FROM dbo.Permissions WHERE PermissionCode = 'ACTIVITIES_FINANCE';

IF @ParentId IS NULL
BEGIN
    PRINT 'ERROR: Finance Activities parent permission not found.';
    RETURN;
END

-- Insert permission (idempotent)
IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = 'MANAGE_FINANCE_CANE_PURCHASE_IMPORT')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, Module, OrderIndex)
    VALUES ('MANAGE_FINANCE_CANE_PURCHASE_IMPORT', 'Cane Purchase Import',
            @ParentId, '/Finance/Activities/CanePurchaseImport/Index',
            'bi-cloud-download', 'Finance', 95);
    PRINT 'Cane Purchase Import permission inserted.';
END
ELSE
    PRINT 'Cane Purchase Import permission already exists.';

-- Grant to all roles that have access to the Finance Activities parent
INSERT INTO dbo.RolePermissions (RoleId, PermissionId, CanView, CanAdd, CanEdit, CanDelete)
SELECT DISTINCT
      RP.RoleId
    , P.Id
    , 1, 1, 0, 0
FROM dbo.RolePermissions RP
JOIN dbo.Permissions P ON P.PermissionCode = 'MANAGE_FINANCE_CANE_PURCHASE_IMPORT'
WHERE RP.PermissionId = @ParentId
  AND NOT EXISTS (
        SELECT 1 FROM dbo.RolePermissions
        WHERE RoleId = RP.RoleId AND PermissionId = P.Id
      );

PRINT 'Role permissions granted.';
GO
