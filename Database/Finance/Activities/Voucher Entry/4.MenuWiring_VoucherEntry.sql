-- ============================================================================
-- Menu Wiring: Voucher Entry (Cash, Bank, Journal)
-- Run AFTER the Finance Activities parent permission is already in place.
-- Adjust @ParentId if your ACTIVITIES_FINANCE parent permission has a different Id.
-- ============================================================================

DECLARE @ParentId INT;
SELECT @ParentId = Id FROM dbo.Permissions WHERE PermissionCode = N'ACTIVITIES_FINANCE';

-- 1. API-level permission (used by [HasPermission] on the API controller — covers all three voucher types)
IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_FINANCE_VOUCHER_ENTRY')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, Module, OrderIndex)
    VALUES (
        N'MANAGE_FINANCE_VOUCHER_ENTRY',
        N'Finance Voucher Entry (API)',
        @ParentId,
        N'',
        N'bi-receipt',
        N'Finance',
        0
    );
END

-- 2. Cash Voucher Entry
IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_FINANCE_VOUCHER_CASH')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, Module, OrderIndex)
    VALUES (
        N'MANAGE_FINANCE_VOUCHER_CASH',
        N'Cash Voucher Entry',
        @ParentId,
        N'/Finance/Activities/VoucherEntry/Cash',
        N'bi-cash-coin',
        N'Finance',
        10
    );
END

-- 2. Bank Voucher Entry
IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_FINANCE_VOUCHER_BANK')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, Module, OrderIndex)
    VALUES (
        N'MANAGE_FINANCE_VOUCHER_BANK',
        N'Bank Voucher Entry',
        @ParentId,
        N'/Finance/Activities/VoucherEntry/Bank',
        N'bi-bank',
        N'Finance',
        20
    );
END

-- 3. Journal Voucher Entry
IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_FINANCE_VOUCHER_JOURNAL')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, Module, OrderIndex)
    VALUES (
        N'MANAGE_FINANCE_VOUCHER_JOURNAL',
        N'Journal Voucher Entry',
        @ParentId,
        N'/Finance/Activities/VoucherEntry/Journal',
        N'bi-journal-text',
        N'Finance',
        30
    );
END

-- Grant Admin role full access to all three voucher entry permissions
DECLARE @AdminRoleId INT;
SELECT @AdminRoleId = Id FROM dbo.Roles WHERE Name = N'Admin';

INSERT INTO dbo.RolePermissions (RoleId, PermissionId, CanView, CanAdd, CanEdit, CanDelete)
SELECT @AdminRoleId, Id, 1, 1, 1, 1
FROM dbo.Permissions
WHERE PermissionCode IN (
    N'MANAGE_FINANCE_VOUCHER_ENTRY',
    N'MANAGE_FINANCE_VOUCHER_CASH',
    N'MANAGE_FINANCE_VOUCHER_BANK',
    N'MANAGE_FINANCE_VOUCHER_JOURNAL'
)
  AND NOT EXISTS (
    SELECT 1 FROM dbo.RolePermissions RP
    WHERE RP.RoleId = @AdminRoleId AND RP.PermissionId = dbo.Permissions.Id
  );

SELECT 'Done. Cash, Bank, and Journal Voucher Entry added to menu.' AS Result;
