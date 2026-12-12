-- ════════════════════════════════════════════════════════════════════════════
-- RBAC upgrade migration for databases created BEFORE the multi-role / per-user
-- override system. Idempotent and safe to run multiple times. Fresh databases
-- generated from 001_Schema.sql + 002_SeedData.sql do NOT need this script.
-- ════════════════════════════════════════════════════════════════════════════

-- 1. Permissions.Module ───────────────────────────────────────────────────────
IF COL_LENGTH('dbo.Permissions', 'Module') IS NULL
    ALTER TABLE dbo.Permissions ADD Module NVARCHAR(50) NULL;
GO

-- 2. Roles.IsActive (older schemas may lack it) ───────────────────────────────
IF COL_LENGTH('dbo.Roles', 'IsActive') IS NULL
    ALTER TABLE dbo.Roles ADD IsActive BIT NOT NULL CONSTRAINT DF_Roles_IsActive DEFAULT 1;
GO

-- 3. UserRoles (multi-role) ───────────────────────────────────────────────────
IF OBJECT_ID(N'dbo.UserRoles', N'U') IS NULL
CREATE TABLE dbo.UserRoles (
    UserId INT NOT NULL,
    RoleId INT NOT NULL,
    CONSTRAINT PK_UserRoles PRIMARY KEY (UserId, RoleId),
    CONSTRAINT FK_UserRoles_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(Id),
    CONSTRAINT FK_UserRoles_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles(Id)
);
GO

-- 4. UserPermissions (per-user overrides) ─────────────────────────────────────
IF OBJECT_ID(N'dbo.UserPermissions', N'U') IS NULL
CREATE TABLE dbo.UserPermissions (
    UserId       INT NOT NULL,
    PermissionId INT NOT NULL,
    CanView      BIT NOT NULL CONSTRAINT DF_UserPermissions_CanView   DEFAULT 0,
    CanAdd       BIT NOT NULL CONSTRAINT DF_UserPermissions_CanAdd    DEFAULT 0,
    CanEdit      BIT NOT NULL CONSTRAINT DF_UserPermissions_CanEdit   DEFAULT 0,
    CanDelete    BIT NOT NULL CONSTRAINT DF_UserPermissions_CanDelete DEFAULT 0,
    CONSTRAINT PK_UserPermissions PRIMARY KEY (UserId, PermissionId),
    CONSTRAINT FK_UserPermissions_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(Id),
    CONSTRAINT FK_UserPermissions_Permissions FOREIGN KEY (PermissionId) REFERENCES dbo.Permissions(Id)
);
GO

-- 5. Backfill UserRoles from the legacy Users.RoleId ──────────────────────────
IF COL_LENGTH('dbo.Users', 'RoleId') IS NOT NULL
    INSERT INTO dbo.UserRoles (UserId, RoleId)
    SELECT u.Id, u.RoleId
    FROM   dbo.Users u
    WHERE  u.RoleId IS NOT NULL
      AND  NOT EXISTS (SELECT 1 FROM dbo.UserRoles ur WHERE ur.UserId = u.Id AND ur.RoleId = u.RoleId);
GO

-- 6. Backfill Module values for existing permission rows ──────────────────────
UPDATE dbo.Permissions SET Module = N'Finance'  WHERE Module IS NULL AND PermissionCode LIKE N'%[_]FINANCE';
UPDATE dbo.Permissions SET Module = N'Material' WHERE Module IS NULL AND PermissionCode LIKE N'%[_]MATERIAL';
UPDATE dbo.Permissions SET Module = N'Sales'    WHERE Module IS NULL AND PermissionCode LIKE N'%[_]SALES';
UPDATE dbo.Permissions SET Module = N'HRMS'     WHERE Module IS NULL AND PermissionCode LIKE N'%[_]HRMS';
UPDATE dbo.Permissions SET Module = N'Gate'     WHERE Module IS NULL AND PermissionCode LIKE N'%[_]GATE';
UPDATE dbo.Permissions SET Module = N'System'   WHERE Module IS NULL;
GO
