-- ==============================================================================
-- AUTHOR      : Raja
-- CREATE DATE : 29.Oct.2026
-- DESCRIPTION : Add Balance Sheet menu item under Finance → Reports.
--               Safe to re-run: guarded by IF NOT EXISTS.
-- ==============================================================================
USE [DigisureERP_Dev]
GO

DECLARE @ParentId INT;

SELECT @ParentId = Id FROM dbo.Permissions WHERE PermissionCode = 'REPORTS_FINANCE';

IF @ParentId IS NULL
BEGIN
    RAISERROR('REPORTS_FINANCE parent menu not found. Aborting.', 16, 1);
    RETURN;
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = 'MANAGE_FINANCE_BALANCE_SHEET')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, Module, OrderIndex)
    VALUES ('MANAGE_FINANCE_BALANCE_SHEET', 'Balance Sheet', @ParentId,
            '/Finance/Reports/BalanceSheet/Index', 'bi-graph-up', 'Finance', 80);
    PRINT 'Inserted MANAGE_FINANCE_BALANCE_SHEET';
END
ELSE PRINT 'MANAGE_FINANCE_BALANCE_SHEET already exists - skipped';

INSERT INTO dbo.RolePermissions (RoleId, PermissionId, CanView, CanAdd, CanEdit, CanDelete)
SELECT DISTINCT RP.RoleId, P.Id, 1, 0, 0, 0
FROM dbo.RolePermissions RP
JOIN dbo.Permissions P ON P.PermissionCode = 'MANAGE_FINANCE_BALANCE_SHEET'
WHERE RP.PermissionId = @ParentId
  AND NOT EXISTS (
        SELECT 1 FROM dbo.RolePermissions RX
        WHERE RX.RoleId = RP.RoleId AND RX.PermissionId = P.Id
  );
PRINT CONCAT(@@ROWCOUNT, ' role grant(s) added');
GO
