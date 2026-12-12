DECLARE @ParentId INT;

SELECT @ParentId = Id FROM dbo.Permissions WHERE PermissionCode = 'REPORTS_FINANCE';

IF @ParentId IS NULL
BEGIN
    RAISERROR('REPORTS_FINANCE parent menu not found. Aborting.', 16, 1);
    RETURN;
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = 'MANAGE_FINANCE_CASH_BOOK')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, Module, OrderIndex)
    VALUES ('MANAGE_FINANCE_CASH_BOOK', 'Cash Book', @ParentId,
            '/Finance/Reports/CashBook/Index', 'bi-journal-text', 'Finance', 70);
    PRINT 'Inserted MANAGE_FINANCE_CASH_BOOK';
END
ELSE PRINT 'MANAGE_FINANCE_CASH_BOOK already exists - skipped';

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = 'MANAGE_FINANCE_CASH_BANK_BOOK')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, Module, OrderIndex)
    VALUES ('MANAGE_FINANCE_CASH_BANK_BOOK', 'Cash / Bank Book', @ParentId,
            '/Finance/Reports/CashBankBook/Index', 'bi-journal-richtext', 'Finance', 71);
    PRINT 'Inserted MANAGE_FINANCE_CASH_BANK_BOOK';
END
ELSE PRINT 'MANAGE_FINANCE_CASH_BANK_BOOK already exists - skipped';

INSERT INTO dbo.RolePermissions (RoleId, PermissionId, CanView, CanAdd, CanEdit, CanDelete)
SELECT DISTINCT RP.RoleId, P.Id, 1, 0, 0, 0
FROM dbo.RolePermissions RP
JOIN dbo.Permissions P
  ON P.PermissionCode IN ('MANAGE_FINANCE_CASH_BOOK', 'MANAGE_FINANCE_CASH_BANK_BOOK')
WHERE RP.PermissionId = @ParentId
  AND NOT EXISTS (
        SELECT 1 FROM dbo.RolePermissions RX
        WHERE RX.RoleId = RP.RoleId AND RX.PermissionId = P.Id
  );
PRINT CONCAT(@@ROWCOUNT, ' role grant(s) added');