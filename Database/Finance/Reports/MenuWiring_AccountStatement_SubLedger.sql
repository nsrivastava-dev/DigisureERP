-- ============================================================================
-- Menu Wiring: Account Statement & Sub-Ledger Trial Balance
-- Run AFTER the Trial Balance menu wiring is already in place.
-- Adjust @ParentId if your REPORTS_FINANCE parent permission has a different Id.
-- ============================================================================

DECLARE @ParentId INT;
SELECT @ParentId = Id FROM dbo.Permissions WHERE PermissionCode = N'REPORTS_FINANCE';

-- 1. Account Statement (Ledger)
IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_FINANCE_ACCOUNT_STATEMENT')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, Module, OrderIndex)
    VALUES (
        N'MANAGE_FINANCE_ACCOUNT_STATEMENT',
        N'Account Statement',
        @ParentId,
        N'/finance/reports/accountstatement/index',
        N'bi-file-earmark-text-fill',
        N'Finance',
        12
    );
END

-- 2. Sub-Ledger Trial Balance
IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_FINANCE_SUBLEDGER_TRIAL')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, Module, OrderIndex)
    VALUES (
        N'MANAGE_FINANCE_SUBLEDGER_TRIAL',
        N'Sub-Ledger Trial Balance',
        @ParentId,
        N'/finance/reports/subledger/index',
        N'bi-diagram-3-fill',
        N'Finance',
        13
    );
END

-- Grant Admin role full access to both new permissions
DECLARE @AdminRoleId INT;
SELECT @AdminRoleId = Id FROM dbo.Roles WHERE Name = N'Admin';

INSERT INTO dbo.RolePermissions (RoleId, PermissionId, CanView, CanAdd, CanEdit, CanDelete)
SELECT @AdminRoleId, Id, 1, 1, 1, 1
FROM dbo.Permissions
WHERE PermissionCode IN (N'MANAGE_FINANCE_ACCOUNT_STATEMENT', N'MANAGE_FINANCE_SUBLEDGER_TRIAL')
  AND NOT EXISTS (
    SELECT 1 FROM dbo.RolePermissions RP
    WHERE RP.RoleId = @AdminRoleId AND RP.PermissionId = dbo.Permissions.Id
  );

SELECT 'Done. Account Statement and Sub-Ledger Trial Balance added to menu.' AS Result;
