-- ============================================================================
-- Menu Wiring: Bank Reconciliation + Bank Reconciliation Statement
-- Run ONCE on DigisureERP database after BankReconciliation_Scripts.sql.
-- ============================================================================

DECLARE @ParentId INT;
SELECT @ParentId = Id FROM dbo.Permissions WHERE PermissionCode = N'ACTIVITIES_FINANCE';

IF @ParentId IS NULL
BEGIN
    RAISERROR('ACTIVITIES_FINANCE node not found. Run seed data first.', 16, 1);
    RETURN;
END

DECLARE @AdminRoleId INT;
SELECT @AdminRoleId = Id FROM dbo.Roles WHERE [Name] = N'Admin';

IF @AdminRoleId IS NULL
BEGIN
    RAISERROR('Admin role not found in dbo.Roles.', 16, 1);
    RETURN;
END

-- ── 1. Bank Statement (import screen) — wire if missing ─────────────────────
IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_FINANCE_BANK_STATEMENT')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, Module, OrderIndex)
    VALUES (
        N'MANAGE_FINANCE_BANK_STATEMENT',
        N'Bank Statement Import',
        @ParentId,
        N'/Finance/Activities/BankStatement/Index',
        N'bi-bank',
        N'Finance',
        55
    );
END

DECLARE @BsPermId INT;
SELECT @BsPermId = Id FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_FINANCE_BANK_STATEMENT';

IF @BsPermId IS NOT NULL AND NOT EXISTS (
    SELECT 1 FROM dbo.RolePermissions WHERE RoleId = @AdminRoleId AND PermissionId = @BsPermId)
BEGIN
    INSERT INTO dbo.RolePermissions (RoleId, PermissionId, CanView, CanAdd, CanEdit, CanDelete)
    VALUES (@AdminRoleId, @BsPermId, 1, 1, 1, 1);
END

-- ── 3. Bank Reconciliation (process screen) ──────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_FINANCE_BANK_RECONCILIATION')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, Module, OrderIndex)
    VALUES (
        N'MANAGE_FINANCE_BANK_RECONCILIATION',
        N'Bank Reconciliation',
        @ParentId,
        N'/Finance/Activities/BankReconciliation/Index',
        N'bi-bank2',
        N'Finance',
        60
    );
END

-- ── 4. Bank Reconciliation Statement (report) ────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_FINANCE_BANK_RECO_STATEMENT')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, Module, OrderIndex)
    VALUES (
        N'MANAGE_FINANCE_BANK_RECO_STATEMENT',
        N'Bank Reconciliation Statement',
        @ParentId,
        N'/Finance/Activities/BankReconciliation/Statement',
        N'bi-file-earmark-bar-graph',
        N'Finance',
        61
    );
END

-- ── 5. Grant Admin role full access to new reco pages ───────────────────────
DECLARE @BrPermId INT;
SELECT @BrPermId = Id FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_FINANCE_BANK_RECONCILIATION';

IF @BrPermId IS NOT NULL AND NOT EXISTS (
    SELECT 1 FROM dbo.RolePermissions WHERE RoleId = @AdminRoleId AND PermissionId = @BrPermId)
BEGIN
    INSERT INTO dbo.RolePermissions (RoleId, PermissionId, CanView, CanAdd, CanEdit, CanDelete)
    VALUES (@AdminRoleId, @BrPermId, 1, 1, 1, 1);
END

DECLARE @BrsPermId INT;
SELECT @BrsPermId = Id FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_FINANCE_BANK_RECO_STATEMENT';

IF @BrsPermId IS NOT NULL AND NOT EXISTS (
    SELECT 1 FROM dbo.RolePermissions WHERE RoleId = @AdminRoleId AND PermissionId = @BrsPermId)
BEGIN
    INSERT INTO dbo.RolePermissions (RoleId, PermissionId, CanView, CanAdd, CanEdit, CanDelete)
    VALUES (@AdminRoleId, @BrsPermId, 1, 1, 1, 1);
END

PRINT 'Bank Reconciliation menu wiring complete.';
