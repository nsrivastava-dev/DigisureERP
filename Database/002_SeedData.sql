-- ── 1. Admin Role ────────────────────────────────────────────────────────────

IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE Name = N'Admin')
BEGIN
    INSERT INTO dbo.Roles (Name, Description)
    VALUES (N'Admin', N'System administrator with full access');
END
GO

-- ── 2. Permissions ────────────────────────────────────────────────────────────

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'DASHBOARD')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, OrderIndex)
    VALUES (N'DASHBOARD', N'Dashboard', NULL, N'/Dashboard/Index', N'bi-speedometer2', 10);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'ADMIN_SETTINGS')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, OrderIndex)
    VALUES (N'ADMIN_SETTINGS', N'Admin', NULL, NULL, N'bi-gear', 80);
END
GO

DECLARE @ParentId INT = (SELECT Id FROM dbo.Permissions WHERE PermissionCode = N'ADMIN_SETTINGS');

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_USERS')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, OrderIndex)
    VALUES (N'MANAGE_USERS', N'Users', @ParentId, N'/Users/Index', N'bi-person-gear', 1);
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_ROLE_CRUD')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, OrderIndex)
    VALUES (N'MANAGE_ROLE_CRUD', N'Roles', @ParentId, N'/RoleCrud/Index', N'bi-shield-plus', 2);
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_ROLES')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, OrderIndex)
    VALUES (N'MANAGE_ROLES', N'Assign Permissions', @ParentId, N'/Roles/Index', N'bi-shield-lock', 3);
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_EMAIL_TEMPLATES')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, OrderIndex)
    VALUES (N'MANAGE_EMAIL_TEMPLATES', N'Email Templates', @ParentId, N'/EmailTemplates/Index', N'bi-envelope-paper', 4);
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_AUDIT_LOG')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, OrderIndex)
    VALUES (N'MANAGE_AUDIT_LOG', N'Audit Log', @ParentId, N'/AuditLog/Index', N'bi-journal-text', 5);
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_GREETINGS')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, OrderIndex)
    VALUES (N'MANAGE_GREETINGS', N'Greetings', @ParentId, N'/Greetings/Index', N'bi-chat-square-text', 6);
END
GO

-- ── 2b. Fixed business menus: 4 menu groups × 5 modules ───────────────────────
-- Top groups (Masters / Activities / Processes / Reports) and, under each, a
-- placeholder for the 5 ERP modules (Finance / Material / Sales / HRMS / Gate).
-- These are navigation containers (Url = NULL); the Feature Generator attaches
-- the actual pages as a third level beneath the relevant module.

-- Top-level groups
IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'MASTERS')
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, OrderIndex)
    VALUES (N'MASTERS', N'Masters', NULL, NULL, N'bi-database', 20);

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'ACTIVITIES')
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, OrderIndex)
    VALUES (N'ACTIVITIES', N'Activities', NULL, NULL, N'bi-arrow-left-right', 30);

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'PROCESSES')
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, OrderIndex)
    VALUES (N'PROCESSES', N'Processes', NULL, NULL, N'bi-diagram-3', 40);

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'REPORTS')
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, OrderIndex)
    VALUES (N'REPORTS', N'Reports', NULL, NULL, N'bi-file-earmark-bar-graph', 50);
GO

-- Module placeholders under each group
DECLARE @Groups TABLE (Code NVARCHAR(50), Id INT);
INSERT INTO @Groups (Code, Id)
SELECT PermissionCode, Id FROM dbo.Permissions
WHERE PermissionCode IN (N'MASTERS', N'ACTIVITIES', N'PROCESSES', N'REPORTS');

DECLARE @Modules TABLE (Suffix NVARCHAR(20), Name NVARCHAR(50), Icon NVARCHAR(50), Ord INT);
INSERT INTO @Modules (Suffix, Name, Icon, Ord) VALUES
    (N'FINANCE',  N'Finance',  N'bi-cash-coin', 1),
    (N'MATERIAL', N'Material', N'bi-box-seam',  2),
    (N'SALES',    N'Sales',    N'bi-cart3',     3),
    (N'HRMS',     N'HRMS',     N'bi-people',    4),
    (N'GATE',     N'Gate',     N'bi-door-open', 5);

INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, OrderIndex)
SELECT g.Code + N'_' + m.Suffix, m.Name, g.Id, NULL, m.Icon, m.Ord
FROM @Groups g
CROSS JOIN @Modules m
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Permissions p
    WHERE p.PermissionCode = g.Code + N'_' + m.Suffix
);
GO

-- ── 2c. Module grouping (drives the Admin matrix tabs + silo/portal nav) ──────
-- The 20 module nodes get their module from the code suffix; everything else
-- (Dashboard, the 4 groups, Admin + its children, Greetings) is 'System'.
UPDATE dbo.Permissions SET Module = N'Finance'  WHERE Module IS NULL AND PermissionCode LIKE N'%[_]FINANCE';
UPDATE dbo.Permissions SET Module = N'Material' WHERE Module IS NULL AND PermissionCode LIKE N'%[_]MATERIAL';
UPDATE dbo.Permissions SET Module = N'Sales'    WHERE Module IS NULL AND PermissionCode LIKE N'%[_]SALES';
UPDATE dbo.Permissions SET Module = N'HRMS'     WHERE Module IS NULL AND PermissionCode LIKE N'%[_]HRMS';
UPDATE dbo.Permissions SET Module = N'Gate'     WHERE Module IS NULL AND PermissionCode LIKE N'%[_]GATE';
UPDATE dbo.Permissions SET Module = N'System'   WHERE Module IS NULL;
GO

-- ── 3. Grant all permissions to Admin ────────────────────────────────────────

DECLARE @AdminRoleId INT = (SELECT Id FROM dbo.Roles WHERE Name = N'Admin');

IF @AdminRoleId IS NOT NULL
BEGIN
    INSERT INTO dbo.RolePermissions (RoleId, PermissionId, CanView, CanAdd, CanEdit, CanDelete)
    SELECT @AdminRoleId, p.Id, 1, 1, 1, 1
    FROM dbo.Permissions p
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.RolePermissions rp
        WHERE rp.RoleId = @AdminRoleId AND rp.PermissionId = p.Id
    );
END
GO

-- ── 4. Admin user ─────────────────────────────────────────────────────────────

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'raja@digisure.in')
BEGIN
    DECLARE @RoleId INT = (SELECT Id FROM dbo.Roles WHERE Name = N'Admin');
    INSERT INTO dbo.Users (FullName, Email, PasswordHash, Phone, RoleId, IsActive, CreatedAt, CreatedBy)
    VALUES (N'System Admin', N'raja@digisure.in', N'$2a$11$YirWu7utlKxqSiIcZmFJIuBm1qNJdiaognrHfmuZkyR2gvBswdXGy', NULL, @RoleId, 1, SYSUTCDATETIME(), N'System');
END
GO

-- ── 5. Map the admin user to the Admin role (UserRoles many-to-many) ──────────
INSERT INTO dbo.UserRoles (UserId, RoleId)
SELECT u.Id, r.Id
FROM dbo.Users u
JOIN dbo.Roles r ON r.Name = N'Admin'
WHERE u.Email = N'raja@digisure.in'
  AND NOT EXISTS (SELECT 1 FROM dbo.UserRoles ur WHERE ur.UserId = u.Id AND ur.RoleId = r.Id);
GO
