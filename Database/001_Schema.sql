-- The audit-logging proc (dbo.usp_WriteAuditLog) uses OPENJSON, which requires
-- database compatibility level 130 (SQL Server 2016) or higher. When this schema
-- is applied to an existing/restored database that is set lower, raise it so the
-- audit system works at runtime.
IF (SELECT compatibility_level FROM sys.databases WHERE database_id = DB_ID()) < 130
    ALTER DATABASE CURRENT SET COMPATIBILITY_LEVEL = 130;
GO

IF OBJECT_ID(N'dbo.Roles', N'U') IS NULL
CREATE TABLE dbo.Roles (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Name        NVARCHAR(50)  NOT NULL CONSTRAINT UQ_Roles_Name UNIQUE,
    Description NVARCHAR(200) NULL,
    IsActive    BIT           NOT NULL CONSTRAINT DF_Roles_IsActive DEFAULT 1,
    CreatedAt   DATETIME2     NOT NULL CONSTRAINT DF_Roles_CreatedAt DEFAULT SYSUTCDATETIME()
);
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
CREATE TABLE dbo.Users (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    FullName     NVARCHAR(200) NOT NULL,
    Email        NVARCHAR(200) NOT NULL CONSTRAINT UQ_Users_Email UNIQUE,
    PasswordHash NVARCHAR(500) NOT NULL,
    Phone        NVARCHAR(20)  NULL,
    RoleId       INT           NOT NULL,
    IsActive     BIT           NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT 1,
    CreatedAt    DATETIME2     NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT SYSUTCDATETIME(),
    UpdatedAt    DATETIME2     NULL,
    CreatedBy    NVARCHAR(200) NULL,
    UpdatedBy    NVARCHAR(200) NULL,
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles(Id)
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Users_Email' AND object_id = OBJECT_ID(N'dbo.Users'))
CREATE INDEX IX_Users_Email ON dbo.Users(Email);
GO

IF OBJECT_ID(N'dbo.Permissions', N'U') IS NULL
CREATE TABLE dbo.Permissions (
    Id             INT IDENTITY(1,1) PRIMARY KEY,
    PermissionCode NVARCHAR(100) NOT NULL CONSTRAINT UQ_Permissions_Code UNIQUE,
    PermissionName NVARCHAR(200) NOT NULL,
    MenuParentId   INT           NULL,
    Url            NVARCHAR(500) NULL,
    Icon           NVARCHAR(100) NULL,
    Module         NVARCHAR(50)  NULL,   -- groups permissions for the Admin matrix / silo-portal nav (e.g. 'Finance')
    OrderIndex     INT           NOT NULL CONSTRAINT DF_Permissions_OrderIndex DEFAULT 0,
    CONSTRAINT FK_Permissions_Parent FOREIGN KEY (MenuParentId) REFERENCES dbo.Permissions(Id)
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Permissions_MenuParentId' AND object_id = OBJECT_ID(N'dbo.Permissions'))
CREATE INDEX IX_Permissions_MenuParentId ON dbo.Permissions(MenuParentId);
GO

IF OBJECT_ID(N'dbo.RolePermissions', N'U') IS NULL
CREATE TABLE dbo.RolePermissions (
    RoleId       INT NOT NULL,
    PermissionId INT NOT NULL,
    CanView      BIT NOT NULL CONSTRAINT DF_RolePermissions_CanView DEFAULT 1,
    CanAdd       BIT NOT NULL CONSTRAINT DF_RolePermissions_CanAdd DEFAULT 1,
    CanEdit      BIT NOT NULL CONSTRAINT DF_RolePermissions_CanEdit DEFAULT 1,
    CanDelete    BIT NOT NULL CONSTRAINT DF_RolePermissions_CanDelete DEFAULT 1,
    CONSTRAINT PK_RolePermissions PRIMARY KEY (RoleId, PermissionId),
    CONSTRAINT FK_RolePermissions_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles(Id),
    CONSTRAINT FK_RolePermissions_Permissions FOREIGN KEY (PermissionId) REFERENCES dbo.Permissions(Id)
);
GO

-- Many-to-many: a user can belong to multiple roles. Replaces sole reliance on
-- Users.RoleId (kept as a deprecated "primary role" for back-compat).
IF OBJECT_ID(N'dbo.UserRoles', N'U') IS NULL
CREATE TABLE dbo.UserRoles (
    UserId INT NOT NULL,
    RoleId INT NOT NULL,
    CONSTRAINT PK_UserRoles PRIMARY KEY (UserId, RoleId),
    CONSTRAINT FK_UserRoles_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(Id),
    CONSTRAINT FK_UserRoles_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles(Id)
);
GO

-- Per-user overrides. A row here takes precedence over the role union for that
-- permission (its flags are used exactly — supports both elevating and revoking).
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

IF OBJECT_ID(N'dbo.EmailTemplates', N'U') IS NULL
CREATE TABLE dbo.EmailTemplates (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    TemplateKey NVARCHAR(100) NOT NULL CONSTRAINT UQ_EmailTemplates_TemplateKey UNIQUE,
    Name        NVARCHAR(200) NOT NULL,
    Category    NVARCHAR(100) NOT NULL CONSTRAINT DF_EmailTemplates_Category DEFAULT N'General',
    Subject     NVARCHAR(500) NOT NULL,
    BodyHtml    NVARCHAR(MAX) NOT NULL,
    IsActive    BIT           NOT NULL CONSTRAINT DF_EmailTemplates_IsActive DEFAULT 1,
    UpdatedBy   NVARCHAR(200) NULL,
    UpdatedAt   DATETIME2     NULL,
    CreatedAt   DATETIME2     NOT NULL CONSTRAINT DF_EmailTemplates_CreatedAt DEFAULT SYSUTCDATETIME()
);
GO

IF OBJECT_ID(N'dbo.EmailQueue', N'U') IS NULL
CREATE TABLE dbo.EmailQueue (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    ToEmail      NVARCHAR(500) NOT NULL,
    ToName       NVARCHAR(200) NOT NULL CONSTRAINT DF_EmailQueue_ToName DEFAULT N'',
    Subject      NVARCHAR(500) NOT NULL,
    Body         NVARCHAR(MAX) NOT NULL,
    Status       NVARCHAR(20)  NOT NULL CONSTRAINT DF_EmailQueue_Status DEFAULT N'Pending',
    RetryCount   INT           NOT NULL CONSTRAINT DF_EmailQueue_RetryCount DEFAULT 0,
    ErrorMessage NVARCHAR(1000) NULL,
    SentAt       DATETIME2      NULL,
    CreatedAt    DATETIME2      NOT NULL CONSTRAINT DF_EmailQueue_CreatedAt DEFAULT SYSUTCDATETIME()
);
GO

IF OBJECT_ID(N'dbo.PasswordResetTokens', N'U') IS NULL
CREATE TABLE dbo.PasswordResetTokens (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    UserId    INT           NOT NULL,
    Token     NVARCHAR(100) NOT NULL CONSTRAINT UQ_PasswordResetTokens_Token UNIQUE,
    ExpiresAt DATETIME2     NOT NULL,
    IsUsed    BIT           NOT NULL CONSTRAINT DF_PasswordResetTokens_IsUsed DEFAULT 0,
    CreatedAt DATETIME2     NOT NULL CONSTRAINT DF_PasswordResetTokens_CreatedAt DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_PasswordResetTokens_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(Id)
);
GO

IF OBJECT_ID(N'dbo.Greetings', N'U') IS NULL
CREATE TABLE dbo.Greetings (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    Message   NVARCHAR(300) NOT NULL,
    IsActive  BIT           NOT NULL CONSTRAINT DF_Greetings_IsActive DEFAULT 1,
    CreatedAt DATETIME2     NOT NULL CONSTRAINT DF_Greetings_CreatedAt DEFAULT SYSUTCDATETIME(),
    CreatedBy NVARCHAR(200) NULL
);
GO

-- ── Audit Log ──────────────────────────────────────────────────────────────────

IF OBJECT_ID(N'dbo.AuditLog', N'U') IS NULL
CREATE TABLE dbo.AuditLog (
    Id        BIGINT        IDENTITY(1,1) PRIMARY KEY,
    TableName NVARCHAR(100) NOT NULL,
    RecordId  INT           NOT NULL,
    Action    NVARCHAR(10)  NOT NULL,   -- INSERT | UPDATE | DELETE
    UserId    INT           NULL,
    UserName  NVARCHAR(200) NULL,
    LoggedAt  DATETIME2     NOT NULL CONSTRAINT DF_AuditLog_LoggedAt DEFAULT SYSUTCDATETIME()
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AuditLog_Table_Time' AND object_id = OBJECT_ID(N'dbo.AuditLog'))
CREATE NONCLUSTERED INDEX IX_AuditLog_Table_Time ON dbo.AuditLog (TableName, LoggedAt DESC);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AuditLog_User' AND object_id = OBJECT_ID(N'dbo.AuditLog'))
CREATE NONCLUSTERED INDEX IX_AuditLog_User ON dbo.AuditLog (UserId);
GO

IF OBJECT_ID(N'dbo.AuditLogDetail', N'U') IS NULL
CREATE TABLE dbo.AuditLogDetail (
    Id         BIGINT        IDENTITY(1,1) PRIMARY KEY,
    AuditLogId BIGINT        NOT NULL,
    FieldName  NVARCHAR(100) NOT NULL,
    OldValue   NVARCHAR(MAX) NULL,
    NewValue   NVARCHAR(MAX) NULL,
    CONSTRAINT FK_AuditLogDetail_AuditLog FOREIGN KEY (AuditLogId) REFERENCES dbo.AuditLog(Id) ON DELETE CASCADE
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AuditLogDetail_AuditLogId' AND object_id = OBJECT_ID(N'dbo.AuditLogDetail'))
CREATE NONCLUSTERED INDEX IX_AuditLogDetail_AuditLogId ON dbo.AuditLogDetail (AuditLogId);
GO

-- Shared helper: reads caller identity from SESSION_CONTEXT (set by UserSessionMiddleware)
-- and writes one AuditLog header + one AuditLogDetail row per changed field.
CREATE OR ALTER PROCEDURE dbo.usp_WriteAuditLog
    @TableName NVARCHAR(100),
    @RecordId  INT,
    @Action    NVARCHAR(10),
    @OldJson   NVARCHAR(MAX) = NULL,
    @NewJson   NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @UserId   INT           = TRY_CAST(SESSION_CONTEXT(N'UserId')   AS INT);
    DECLARE @UserName NVARCHAR(200) = TRY_CAST(SESSION_CONTEXT(N'UserName') AS NVARCHAR(200));
    DECLARE @AuditId  BIGINT;

    INSERT INTO dbo.AuditLog (TableName, RecordId, Action, UserId, UserName, LoggedAt)
    VALUES (@TableName, @RecordId, @Action, @UserId, @UserName, SYSUTCDATETIME());
    SET @AuditId = SCOPE_IDENTITY();

    IF @Action = 'INSERT' AND @NewJson IS NOT NULL
        INSERT INTO dbo.AuditLogDetail (AuditLogId, FieldName, OldValue, NewValue)
        SELECT @AuditId, [key], NULL, [value] FROM OPENJSON(@NewJson) WHERE [value] IS NOT NULL;

    ELSE IF @Action = 'DELETE' AND @OldJson IS NOT NULL
        INSERT INTO dbo.AuditLogDetail (AuditLogId, FieldName, OldValue, NewValue)
        SELECT @AuditId, [key], [value], NULL FROM OPENJSON(@OldJson);

    ELSE IF @Action = 'UPDATE' AND @OldJson IS NOT NULL AND @NewJson IS NOT NULL
        INSERT INTO dbo.AuditLogDetail (AuditLogId, FieldName, OldValue, NewValue)
        SELECT @AuditId, o.[key], o.[value], n.[value]
        FROM      OPENJSON(@OldJson) o
        LEFT JOIN OPENJSON(@NewJson) n ON o.[key] = n.[key]
        WHERE ISNULL(o.[value], N'<<NULL>>') <> ISNULL(n.[value], N'<<NULL>>');
END;
GO

-- Trigger: Users (PasswordHash excluded from capture)
CREATE OR ALTER TRIGGER dbo.trg_Users_AuditLog
ON dbo.Users AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS(SELECT 1 FROM inserted) AND NOT EXISTS(SELECT 1 FROM deleted) RETURN;
    DECLARE @Action NVARCHAR(10) =
        CASE WHEN EXISTS(SELECT 1 FROM inserted) AND EXISTS(SELECT 1 FROM deleted) THEN 'UPDATE'
             WHEN EXISTS(SELECT 1 FROM inserted) THEN 'INSERT' ELSE 'DELETE' END;
    DECLARE @Id INT, @OldJson NVARCHAR(MAX), @NewJson NVARCHAR(MAX);
    DECLARE csr CURSOR LOCAL FAST_FORWARD FOR
        SELECT COALESCE(i.Id, d.Id) FROM inserted i FULL JOIN deleted d ON d.Id = i.Id;
    OPEN csr; FETCH NEXT FROM csr INTO @Id;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        SELECT @OldJson = (SELECT Id,FullName,Email,Phone,RoleId,IsActive,CreatedAt,UpdatedAt,CreatedBy,UpdatedBy
                           FROM deleted  WHERE Id = @Id FOR JSON PATH, WITHOUT_ARRAY_WRAPPER);
        SELECT @NewJson = (SELECT Id,FullName,Email,Phone,RoleId,IsActive,CreatedAt,UpdatedAt,CreatedBy,UpdatedBy
                           FROM inserted WHERE Id = @Id FOR JSON PATH, WITHOUT_ARRAY_WRAPPER);
        EXEC dbo.usp_WriteAuditLog N'Users', @Id, @Action, @OldJson, @NewJson;
        FETCH NEXT FROM csr INTO @Id;
    END;
    CLOSE csr; DEALLOCATE csr;
END;
GO

-- Trigger: Roles
CREATE OR ALTER TRIGGER dbo.trg_Roles_AuditLog
ON dbo.Roles AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS(SELECT 1 FROM inserted) AND NOT EXISTS(SELECT 1 FROM deleted) RETURN;
    DECLARE @Action NVARCHAR(10) =
        CASE WHEN EXISTS(SELECT 1 FROM inserted) AND EXISTS(SELECT 1 FROM deleted) THEN 'UPDATE'
             WHEN EXISTS(SELECT 1 FROM inserted) THEN 'INSERT' ELSE 'DELETE' END;
    DECLARE @Id INT, @OldJson NVARCHAR(MAX), @NewJson NVARCHAR(MAX);
    DECLARE csr CURSOR LOCAL FAST_FORWARD FOR
        SELECT COALESCE(i.Id, d.Id) FROM inserted i FULL JOIN deleted d ON d.Id = i.Id;
    OPEN csr; FETCH NEXT FROM csr INTO @Id;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        SELECT @OldJson = (SELECT * FROM deleted  WHERE Id = @Id FOR JSON PATH, WITHOUT_ARRAY_WRAPPER);
        SELECT @NewJson = (SELECT * FROM inserted WHERE Id = @Id FOR JSON PATH, WITHOUT_ARRAY_WRAPPER);
        EXEC dbo.usp_WriteAuditLog N'Roles', @Id, @Action, @OldJson, @NewJson;
        FETCH NEXT FROM csr INTO @Id;
    END;
    CLOSE csr; DEALLOCATE csr;
END;
GO
