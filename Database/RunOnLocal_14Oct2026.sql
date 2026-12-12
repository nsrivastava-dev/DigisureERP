-- ============================================================================
-- COMBINED MIGRATION SCRIPT
-- Generated : 14-Oct-2026
-- Target DB : DigisureERP (production restore on local)
-- Run on    : SQL Server Management Studio connected to local instance
-- NOTE      : Run the entire script in one go (F5 from SSMS).
--             Script is idempotent for SP/table creation (IF NOT EXISTS guards
--             or CREATE OR ALTER used throughout).
-- ============================================================================

USE [DigisureERP]
GO

PRINT '=== [1/9] Admin: ALTER Users table - add Username column ==='
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.Users') AND name = 'Username'
)
BEGIN
    ALTER TABLE [dbo].[Users] ADD Username NVARCHAR(200);
    PRINT 'Username column added to dbo.Users';
END
ELSE
    PRINT 'Username column already exists - skipped';
GO

-- ============================================================================
PRINT '=== [2/9] Admin: PasswordResetRequest table ==='
GO

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'PasswordResetRequest' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE [dbo].[PasswordResetRequest]
    (
        [RequestId]    INT           IDENTITY(1,1) NOT NULL,
        [Username]     NVARCHAR(200) NOT NULL,
        [PasswordHash] NVARCHAR(500) NOT NULL,
        [CreatedAt]    DATETIME      NOT NULL CONSTRAINT [DF_PasswordResetRequest_CreatedAt] DEFAULT (GETDATE()),
        [Status]       INT           NOT NULL CONSTRAINT [DF_PasswordResetRequest_Status]   DEFAULT (0),
        CONSTRAINT [PK_PasswordResetRequest] PRIMARY KEY CLUSTERED ([RequestId] ASC)
    ) ON [PRIMARY];

    EXEC sys.sp_addextendedproperty
        @name = N'MS_Description',
        @value = N'0 = Raised, 1 = Consumed',
        @level0type = N'SCHEMA', @level0name = N'dbo',
        @level1type = N'TABLE',  @level1name = N'PasswordResetRequest',
        @level2type = N'COLUMN', @level2name = N'Status';

    CREATE UNIQUE INDEX [UX_PasswordResetRequest_Raised_Username]
    ON [dbo].[PasswordResetRequest] ([Username])
    WHERE [Status] = 0;

    PRINT 'PasswordResetRequest table created';
END
ELSE
    PRINT 'PasswordResetRequest table already exists - skipped';
GO

-- ============================================================================
PRINT '=== [3/9] Admin: Password Reset Request stored procedures ==='
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE ERP_CreatePasswordResetRequest
    @Username     NVARCHAR(200),
    @PasswordHash NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @UserExist INT, @PendingRequestExist INT, @PendingRequestDate NVARCHAR(20), @RequestId INT;

    SELECT @UserExist = COUNT(*) FROM [dbo].[Users] WHERE [Username] = @Username;
    SELECT @PendingRequestExist = COUNT(*) FROM [dbo].[PasswordResetRequest]
    WHERE Username = @Username AND ISNULL(Status,0) = 0;
    SELECT @PendingRequestDate = FORMAT(CreatedAt,'dd/MMM/yyyy') FROM [dbo].[PasswordResetRequest]
    WHERE Username = @Username AND ISNULL(Status,0) = 0;

    IF @UserExist = 0
    BEGIN
        SELECT Message = 'No user exist on this username', Code = 404, Success = 'false';
        RETURN;
    END
    ELSE
    BEGIN
        IF @PendingRequestExist > 0
        BEGIN
            SELECT Message = 'There is pending request raised on ' + @PendingRequestDate, Code = 202, Success = 'false';
            RETURN;
        END
        ELSE
        BEGIN
            INSERT INTO [dbo].[PasswordResetRequest]([Username],[PasswordHash],[CreatedAt])
            VALUES (@Username, @PasswordHash, GETDATE());
            SET @RequestId = SCOPE_IDENTITY();
            IF ISNULL(@RequestId,0) > 0
                SELECT Message = 'Request Raised Successfully', Code = 200, Success = 'true';
            ELSE
                SELECT Message = 'Request Creation Failed', Code = 500, Success = 'false';
        END
    END
END
GO

CREATE OR ALTER PROCEDURE ERP_GetPasswordResetRequest
AS
BEGIN
    SET NOCOUNT ON;
    SELECT [RequestId], [Username], [PasswordHash],
           [CreatedAt]    = FORMAT(CreatedAt,'dd/MMM/yyyy'),
           [Status],
           [StatusValue]  = CASE WHEN Status = 0 THEN 'Raised' WHEN Status = 1 THEN 'Consumed' END
    FROM [dbo].[PasswordResetRequest];
END
GO

CREATE OR ALTER PROCEDURE ERP_ConsumePasswordResetRequest
    @RequestId INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Username NVARCHAR(200), @PasswordHash NVARCHAR(500), @Status INT, @RequestExist INT;

    SELECT @Username = Username, @PasswordHash = PasswordHash, @Status = Status
    FROM [dbo].[PasswordResetRequest] WHERE [RequestId] = @RequestId;

    SELECT @RequestExist = COUNT(*) FROM [dbo].[PasswordResetRequest]
    WHERE Username = @Username AND Status = 0;

    IF @RequestExist = 0
    BEGIN
        SELECT Message = 'This request is already Consumed.Please raise another', Code = 404, Success = 'false';
        RETURN;
    END
    ELSE
    BEGIN
        UPDATE Users SET PasswordHash = @PasswordHash WHERE Username = @Username;
        UPDATE [dbo].[PasswordResetRequest] SET Status = 1 WHERE [RequestId] = @RequestId;
        SELECT Message = 'Password Reset successfully.Please Login', Code = 200, Success = 'true';
    END
END
GO

CREATE OR ALTER PROCEDURE [dbo].[Create_ERPUser]
    @FullName     NVARCHAR(200),
    @Username     NVARCHAR(200),
    @Email        NVARCHAR(200),
    @PasswordHash NVARCHAR(500),
    @Phone        NVARCHAR(20),
    @RoleId       INT,
    @IsActive     BIT,
    @CreatedAt    NVARCHAR(200),
    @CreatedBy    NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @userId INT;
    INSERT INTO dbo.Users (FullName, Username, Email, PasswordHash, Phone, RoleId, IsActive, CreatedAt, CreatedBy)
    VALUES (@FullName, @Username, @Email, @PasswordHash, @Phone, @RoleId, @IsActive, @CreatedAt, @CreatedBy);
    SET @userId = CAST(SCOPE_IDENTITY() AS INT);
    INSERT INTO UserRoles VALUES (@userId, @RoleId);
    SELECT @userId;
END
GO

-- Permission
IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = 'MANAGE_PASSWORD_RESET_REQUEST')
BEGIN
    INSERT INTO [dbo].[Permissions]([PermissionCode],[PermissionName],[MenuParentId],[Url],[Icon],[Module],[OrderIndex])
    VALUES ('MANAGE_PASSWORD_RESET_REQUEST','Password Reset Requests',2,'/Users/PasswordResetRequestIndex','bi-person-gear','System',7);
    PRINT 'MANAGE_PASSWORD_RESET_REQUEST permission inserted';
END
ELSE
    PRINT 'MANAGE_PASSWORD_RESET_REQUEST permission already exists - skipped';
GO

-- ============================================================================
PRINT '=== [4/9] Financial Year: FinancialYear table + data + SPs ==='
GO

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'FinancialYear' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE [dbo].[FinancialYear](
        [FinancialYearID]   INT          IDENTITY(1,1) NOT NULL,
        [FinancialYearName] NVARCHAR(50) NOT NULL,
        [Finance]           INT          NULL,
        [HRMS]              INT          NULL,
        [Material]          INT          NULL,
        [Sales]             INT          NULL,
        PRIMARY KEY CLUSTERED ([FinancialYearID] ASC),
        CONSTRAINT [UQ_DataPeriod_Name] UNIQUE NONCLUSTERED ([FinancialYearName] ASC)
    ) ON [PRIMARY];

    INSERT INTO [dbo].[FinancialYear] (FinancialYearName, Finance, HRMS, Material, Sales)
    VALUES ('2026-2027', 101, 401, 201, 501);
    PRINT 'FinancialYear table created and seeded';
END
ELSE
    PRINT 'FinancialYear table already exists - skipped';
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE ERP_GetFinancialYear
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 1
        FinancialYearID   = ISNULL(FinancialYearID,0),
        FinancialYearName = ISNULL(FinancialYearName,'NA'),
        Finance           = ISNULL(Finance,0),
        HRMS              = ISNULL(HRMS,0),
        Material          = ISNULL(Material,0),
        Sales             = ISNULL(Sales,0)
    FROM [dbo].[FinancialYear]
    ORDER BY FinancialYearID DESC;
END
GO

CREATE OR ALTER PROCEDURE ERP_GetFinancialYearList
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        FinancialYearID   = ISNULL(FinancialYearID,0),
        FinancialYearName = ISNULL(FinancialYearName,'NA'),
        Finance           = ISNULL(Finance,0),
        HRMS              = ISNULL(HRMS,0),
        Material          = ISNULL(Material,0),
        Sales             = ISNULL(Sales,0)
    FROM [dbo].[FinancialYear]
    ORDER BY FinancialYearID DESC;
END
GO

-- ============================================================================
PRINT '=== [5/9] FA Location: stored procedures ==='
GO

/****** Object:  StoredProcedure [Finance].[FaLocation_GetAll] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL GET ALL FA_Location DATA
-- ======================================================================
CREATE OR ALTER PROCEDURE [Finance].[FaLocation_GetAll]
AS
BEGIN
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;
	BEGIN TRY
		SELECT [L_CODE] AS [LCode], [L_NAME] AS [LName]
		FROM [Finance].[FA_Location]
		ORDER BY [L_CODE] DESC;
	END TRY
	BEGIN CATCH
		SELECT Message = ERROR_MESSAGE(), Success = 'FALSE', Code = '403';
	END CATCH
END
GO

/****** Object:  StoredProcedure [Finance].[FaLocation_Get] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL GET FA_Location DATA BY LCode
-- ======================================================================
CREATE OR ALTER PROCEDURE [Finance].[FaLocation_Get]
    @LCode TINYINT
AS
BEGIN
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;
	BEGIN TRY
		SELECT [L_CODE] AS [LCode], [L_NAME] AS [LName]
		FROM [Finance].[FA_Location]
		WHERE [L_CODE] = @LCode;
	END TRY
	BEGIN CATCH
		SELECT Message = ERROR_MESSAGE(), Success = 'FALSE', Code = '403';
	END CATCH
END
GO

/****** Object:  StoredProcedure [Finance].[FaLocation_Insert] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL INSERT FA_Location DATA
-- ======================================================================
CREATE OR ALTER PROCEDURE [Finance].[FaLocation_Insert]
    @LCode TINYINT,
    @LName NVARCHAR(100) = NULL
AS
BEGIN
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;
	BEGIN TRY
		INSERT INTO [Finance].[FA_Location]([L_CODE],[L_NAME]) VALUES(@LCode,@LName);
		SELECT Message = 'Location saved successfully.', Success = 'TRUE', Code = '201';
	END TRY
	BEGIN CATCH
		SELECT Message = ERROR_MESSAGE(), Success = 'FALSE', Code = '403';
	END CATCH
END
GO

/****** Object:  StoredProcedure [Finance].[FaLocation_Update] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL UPDATE FA_Location DATA
-- ======================================================================
CREATE OR ALTER PROCEDURE [Finance].[FaLocation_Update]
    @LCode TINYINT,
    @LName NVARCHAR(100) = NULL
AS
BEGIN
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;
	BEGIN TRY
		IF NOT EXISTS (SELECT 1 FROM [Finance].[FA_Location] WHERE [L_CODE] = @LCode)
		BEGIN
			SELECT Message = 'Location not found.', Success = 'FALSE', Code = '404';
			RETURN;
		END
		UPDATE [Finance].[FA_Location] SET [L_NAME] = @LName WHERE [L_CODE] = @LCode;
		SELECT Message = 'Location updated successfully.', Success = 'TRUE', Code = '202';
	END TRY
	BEGIN CATCH
		SELECT Message = ERROR_MESSAGE(), Success = 'FALSE', Code = '403';
	END CATCH
END
GO

/****** Object:  StoredProcedure [Finance].[FaLocation_Delete] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL DELETE FA_Location DATA
-- ======================================================================
CREATE OR ALTER PROCEDURE [Finance].[FaLocation_Delete]
    @LCode TINYINT
AS
BEGIN
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;
	BEGIN TRY
		IF NOT EXISTS (SELECT 1 FROM [Finance].[FA_Location] WHERE [L_CODE] = @LCode)
		BEGIN
			SELECT Message = 'Location not found.', Success = 'FALSE', Code = '404';
			RETURN;
		END
		DELETE FROM [Finance].[FA_Location] WHERE [L_CODE] = @LCode;
		SELECT Message = 'Location deleted successfully.', Success = 'TRUE', Code = '203';
	END TRY
	BEGIN CATCH
		SELECT Message = ERROR_MESSAGE(), Success = 'FALSE', Code = '403';
	END CATCH
END
GO

-- ============================================================================
PRINT '=== [6/9] Voucher Entry: TVP + all SPs + BillVch upgrade ==='
GO

-- Step 6a: Create TVP with BillVch columns (drop dependents first)
IF OBJECT_ID('[Finance].[VoucherEntry_SaveVoucher]', 'P') IS NOT NULL
    DROP PROCEDURE [Finance].[VoucherEntry_SaveVoucher];
GO
IF OBJECT_ID('[Finance].[VoucherEntry_UpdateVoucher]', 'P') IS NOT NULL
    DROP PROCEDURE [Finance].[VoucherEntry_UpdateVoucher];
GO
IF EXISTS (SELECT 1 FROM sys.types WHERE name = 'VoucherEntryLineItemType' AND schema_id = SCHEMA_ID('Finance'))
    DROP TYPE [Finance].[VoucherEntryLineItemType];
GO

CREATE TYPE [Finance].[VoucherEntryLineItemType] AS TABLE
(
    SerialNo          INT              NOT NULL,
    AccountCode       NVARCHAR(5)      NOT NULL,
    Amount            NUMERIC(18,2)    NOT NULL,
    DbCrBit           BIT              NULL,
    Narration1        NVARCHAR(50)     NULL,
    Narration2        NVARCHAR(50)     NULL,
    Narration3        NVARCHAR(50)     NULL,
    CostCentreDetail  NVARCHAR(3)      NULL,
    CostCentreCode    SMALLINT         NULL,
    ChequeNo          NVARCHAR(30)     NULL,
    ChequeDate        DATETIME         NULL,
    ChequeName        NVARCHAR(50)     NULL,
    RefNo             INT              NULL,
    RefDate           DATETIME         NULL,
    ReceiptNo         INT              NULL,
    ReceiptDate       DATETIME         NULL,
    BillNo            NVARCHAR(30)     NULL,
    BillDate          DATETIME         NULL,
    DueDate           DATETIME         NULL,
    PONo              NVARCHAR(10)     NULL,
    PODate            DATETIME         NULL,
    Quantity          NUMERIC(18,2)    NULL,
    Tag               TINYINT          NULL,
    -- Bill voucher reference columns
    BillVchType       NVARCHAR(2)      NULL,
    BillVchNumber     INT              NULL,
    BillVchSrNo       SMALLINT         NULL,
    BillVchDataPeriod SMALLINT         NULL
);
GO

-- Step 6b: All VoucherEntry SPs (from 3.VoucherEntry_All Scripts.sql, DB fixed)
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Drop all before recreating
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_UpdateVoucher]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Finance].[VoucherEntry_UpdateVoucher];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_SearchAccounts]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Finance].[VoucherEntry_SearchAccounts];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_SaveVoucher]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Finance].[VoucherEntry_SaveVoucher];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetVoucherTypes]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Finance].[VoucherEntry_GetVoucherTypes];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetVoucherMaster]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Finance].[VoucherEntry_GetVoucherMaster];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetVoucherDetails]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Finance].[VoucherEntry_GetVoucherDetails];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetTransactionTypes]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Finance].[VoucherEntry_GetTransactionTypes];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetPartyChequeName]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Finance].[VoucherEntry_GetPartyChequeName];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetNextReceiptNumber]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Finance].[VoucherEntry_GetNextReceiptNumber];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetMaxVoucherNumber]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Finance].[VoucherEntry_GetMaxVoucherNumber];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetLastVoucherTypeNumber]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Finance].[VoucherEntry_GetLastVoucherTypeNumber];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetCostCentres]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Finance].[VoucherEntry_GetCostCentres];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetControlSettings]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Finance].[VoucherEntry_GetControlSettings];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetCashAccounts]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Finance].[VoucherEntry_GetCashAccounts];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetBankAccounts]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Finance].[VoucherEntry_GetBankAccounts];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetAccountBalance]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Finance].[VoucherEntry_GetAccountBalance];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetOutstandingBills]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Finance].[VoucherEntry_GetOutstandingBills];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetPartyTdsInfo]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Finance].[VoucherEntry_GetPartyTdsInfo];
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [Finance].[VoucherEntry_GetAccountBalance]
(
    @AccountCode NVARCHAR(5)
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT (ISNULL(A.A_OP_BAL, 0) * CASE WHEN ISNULL(A.A_DB_CR, 0) = 0 THEN 1.0 ELSE -1.0 END)
         + ISNULL(SUM(CASE WHEN VD.VD_DB_CR = 0 OR VD.VD_DB_CR IS NULL THEN VD.VD_AMOUNT ELSE -VD.VD_AMOUNT END), 0.0)
    FROM Finance.ACCOUNTS A
    LEFT JOIN Finance.VOUCHER_DETAIL VD ON A.A_CODE = VD.VD_AC_CODE
    WHERE A.A_CODE = @AccountCode
    GROUP BY A.A_OP_BAL, A.A_DB_CR;
END;
GO

CREATE PROCEDURE [Finance].[VoucherEntry_GetBankAccounts]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT B.B_CODE AS BankCode, B.B_NAME AS BankName, B.B_AC_CODE AS AccountCode,
           B.b_Acnumber AS AccountNumber, ISNULL(B.B_CC_ACCOUNT, 0) AS IsCCAccount,
           B.B_CC_LIMIT AS CCLimit, CAST(0 AS DECIMAL(18,2)) AS CurrentBalance
    FROM Finance.BANK B
    WHERE ISNULL(B.B_LOCK, 0) = 0
    ORDER BY B.B_NAME;
END;
GO

CREATE PROCEDURE [Finance].[VoucherEntry_GetCashAccounts]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT A.A_CODE AS AccountCode, A.A_NAME AS AccountName,
           CAST(0 AS DECIMAL(18,2)) AS CurrentBalance
    FROM Finance.ACCOUNTS A
    WHERE ISNULL(A.A_LOCK, 0) = 0
      AND A.A_CODE = (SELECT TOP 1 ISNULL(NULLIF(CN_OWN_AC_CODE, ''), 'B0016') FROM Finance.CONTROL);
END;
GO

CREATE PROCEDURE [Finance].[VoucherEntry_GetControlSettings]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 1
           ISNULL(cn_MaxCashPayment, 2000000)               AS MaxCashPayment,
           ISNULL(cn_donotallownegativecashbalance, 1)       AS DoNotAllowNegativeCashBalance,
           ISNULL(cn_restrict_cash_bank_in_JV, 0)           AS RestrictCashBankInJV,
           ISNULL(Cn_DataPeriod, 101)                        AS DataPeriod,
           ISNULL(CN_L_RCPT_NO, 0)                          AS LastReceiptNo,
           ISNULL(NULLIF(CN_OWN_AC_CODE, ''), 'B0016')      AS CashAccountCode,
           ISNULL(Cn_Rounding_Off_AC, '')                   AS RoundingOffAccountCode
    FROM Finance.CONTROL
    ORDER BY Cn_DataPeriod DESC;
END;
GO

CREATE PROCEDURE [Finance].[VoucherEntry_GetCostCentres]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MC.MC_CODE AS MainHeadCode, MC.MC_NAME AS MainHeadName,
           DC.DC_CODE AS DetailHeadCode, DC.DC_NAME AS DetailHeadName,
           CC.CC_CODE AS CostCentreCode, CC.CC_NAME AS CostCentreName
    FROM Finance.COST_CENTRE CC
    INNER JOIN Finance.DETAIL_COST_HEAD DC ON CC.CC_DETAIL_HEAD = DC.DC_CODE
    INNER JOIN Finance.MAIN_COST_HEAD MC   ON DC.DC_MAIN_HEAD = MC.MC_CODE
    ORDER BY MC.MC_CODE, DC.DC_CODE, CC.CC_CODE;
END;
GO

CREATE PROCEDURE [Finance].[VoucherEntry_GetLastVoucherTypeNumber]
(
    @VoucherType NVARCHAR(2)
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ISNULL(VT_L_NUMBER, 0) FROM Finance.VOUCHER_TYPE WHERE VT_CODE = @VoucherType;
END;
GO

CREATE PROCEDURE [Finance].[VoucherEntry_GetMaxVoucherNumber]
(
    @VoucherType NVARCHAR(2),
    @DataPeriod  SMALLINT
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ISNULL(MAX(V_NUMBER), 0)
    FROM Finance.VOUCHER
    WHERE V_TYPE = @VoucherType AND V_DATAPERIOD = @DataPeriod;
END;
GO

CREATE PROCEDURE [Finance].[VoucherEntry_GetNextReceiptNumber]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ISNULL(CN_L_RCPT_NO, 0) + 1 FROM Finance.CONTROL;
END;
GO

CREATE PROCEDURE [Finance].[VoucherEntry_GetPartyChequeName]
(
    @AccountCode NVARCHAR(5)
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT P_CHEQUE_NAME FROM Finance.PARTY WHERE P_AC_CODE = @AccountCode;
END;
GO

CREATE PROCEDURE [Finance].[VoucherEntry_GetTransactionTypes]
(
    @VoucherType NVARCHAR(2) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TT_CODE AS Code, TT_NAME AS Name, TT_VCH_TYPE AS VoucherType,
           ISNULL(TT_PYMT_RECPT, 0) AS IsReceipt
    FROM Finance.TRANSACTION_TYPE
    WHERE (@VoucherType IS NULL OR TT_VCH_TYPE = @VoucherType)
    ORDER BY TT_CODE;
END;
GO

-- Step 6c: GetVoucherDetails WITH BillVch columns (authoritative version)
CREATE PROCEDURE [Finance].[VoucherEntry_GetVoucherDetails]
(
    @VoucherType   NVARCHAR(2),
    @VoucherNumber INT,
    @DataPeriod    SMALLINT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    IF @DataPeriod IS NULL
        SELECT @DataPeriod = MAX(V_DATAPERIOD)
        FROM Finance.VOUCHER
        WHERE V_TYPE = @VoucherType AND V_NUMBER = @VoucherNumber;

    DECLARE @Nature INT = (SELECT TOP 1 VT_NATURE FROM Finance.VOUCHER_TYPE WHERE VT_CODE = @VoucherType);
    DECLARE @CounterpartSr INT = -1;

    IF @Nature = 1
        SELECT TOP 1 @CounterpartSr = VD_SR_NO
        FROM Finance.VOUCHER_DETAIL
        WHERE VD_DATAPERIOD = @DataPeriod AND VD_TYPE = @VoucherType AND VD_NUMBER = @VoucherNumber
          AND VD_SR_NO IN (0, 1) AND VD_AC_CODE IN (SELECT B_AC_CODE FROM Finance.BANK)
        ORDER BY VD_SR_NO;
    ELSE IF @Nature = 0
        SELECT TOP 1 @CounterpartSr = VD_SR_NO
        FROM Finance.VOUCHER_DETAIL
        WHERE VD_DATAPERIOD = @DataPeriod AND VD_TYPE = @VoucherType AND VD_NUMBER = @VoucherNumber
          AND VD_SR_NO IN (0, 1)
          AND VD_AC_CODE IN (SELECT CN_CASH_CODE FROM Finance.CONTROL WHERE CN_CASH_CODE IS NOT NULL
                             UNION SELECT CN_OWN_AC_CODE FROM Finance.CONTROL WHERE ISNULL(CN_OWN_AC_CODE, '') <> ''
                             UNION SELECT 'B0016')
        ORDER BY VD_SR_NO;

    SELECT
        VD.VD_SR_NO       AS SerialNo,
        VD.VD_AC_CODE     AS AccountCode,
        A.A_NAME          AS AccountName,
        VD.VD_DB_CR       AS DbCrBit,
        VD.VD_AMOUNT      AS Amount,
        VD.VD_NARR1       AS Narration1,
        VD.VD_NARR2       AS Narration2,
        VD.VD_NARR3       AS Narration3,
        VD.VD_BILLNO      AS BillNo,
        VD.VD_BILLDATE    AS BillDate,
        VD.VD_DUEDATE     AS DueDate,
        VD.VD_PONO        AS PoNo,
        VD.VD_PODATE      AS PoDate,
        VD.VD_CC_CODE     AS CostCentreCode,
        CC.CC_NAME        AS CostCentreName,
        VD.VD_CC_DETAIL   AS CostCentreDetail,
        VD.VD_RCPT_NO     AS ReceiptNo,
        VD.VD_RCPT_DATE   AS ReceiptDate,
        VD.VD_REF_NO      AS RefNo,
        VD.VD_REF_DATE    AS RefDate,
        VD.VD_QTY         AS Quantity,
        VD.VD_TAG         AS Tag,
        VD.VD_BILL_VCH_TYPE                    AS BillVchType,
        VD.VD_BILL_VCH_NUMBER                  AS BillVchNumber,
        CAST(VD.VD_BILL_VCH_SRNO AS SMALLINT)  AS BillVchSrNo,
        CAST(VD.VD_BILL_VCH_DATAPERIOD AS SMALLINT) AS BillVchDataPeriod
    FROM Finance.VOUCHER_DETAIL VD
    LEFT JOIN Finance.ACCOUNTS A      ON A.A_CODE   = VD.VD_AC_CODE
    LEFT JOIN Finance.COST_CENTRE CC  ON CC.CC_CODE = VD.VD_CC_CODE
                                     AND CC.CC_DETAIL_HEAD = VD.VD_CC_DETAIL
    WHERE VD.VD_DATAPERIOD = @DataPeriod
      AND VD.VD_TYPE       = @VoucherType
      AND VD.VD_NUMBER     = @VoucherNumber
      AND VD.VD_SR_NO > 0
      AND VD.VD_SR_NO <> @CounterpartSr
    ORDER BY VD.VD_SR_NO;
END;
GO

CREATE PROCEDURE [Finance].[VoucherEntry_GetVoucherMaster]
(
    @VoucherType   NVARCHAR(2),
    @VoucherNumber INT,
    @DataPeriod    SMALLINT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    IF @DataPeriod IS NULL
        SELECT @DataPeriod = MAX(V_DATAPERIOD)
        FROM Finance.VOUCHER
        WHERE V_TYPE = @VoucherType AND V_NUMBER = @VoucherNumber;

    DECLARE @Nature INT = (SELECT TOP 1 VT_NATURE FROM Finance.VOUCHER_TYPE WHERE VT_CODE = @VoucherType);
    DECLARE @CounterpartSr INT = -1;

    IF @Nature = 1
        SELECT TOP 1 @CounterpartSr = VD_SR_NO
        FROM Finance.VOUCHER_DETAIL
        WHERE VD_DATAPERIOD = @DataPeriod AND VD_TYPE = @VoucherType AND VD_NUMBER = @VoucherNumber
          AND VD_SR_NO IN (0, 1) AND VD_AC_CODE IN (SELECT B_AC_CODE FROM Finance.BANK)
        ORDER BY VD_SR_NO;
    ELSE IF @Nature = 0
        SELECT TOP 1 @CounterpartSr = VD_SR_NO
        FROM Finance.VOUCHER_DETAIL
        WHERE VD_DATAPERIOD = @DataPeriod AND VD_TYPE = @VoucherType AND VD_NUMBER = @VoucherNumber
          AND VD_SR_NO IN (0, 1)
          AND VD_AC_CODE IN (SELECT CN_CASH_CODE FROM Finance.CONTROL WHERE CN_CASH_CODE IS NOT NULL
                             UNION SELECT CN_OWN_AC_CODE FROM Finance.CONTROL WHERE ISNULL(CN_OWN_AC_CODE, '') <> ''
                             UNION SELECT 'B0016')
        ORDER BY VD_SR_NO;

    SELECT
        V.V_TYPE          AS VoucherType,
        V.V_NUMBER        AS VoucherNumber,
        V.V_DATAPERIOD    AS DataPeriod,
        (SELECT TOP 1 CONCAT('Finance ', FinancialYearName)
           FROM FinancialYear C WHERE C.Finance = V.V_DATAPERIOD) AS DataPeriodName,
        V.V_DATE          AS VoucherDate,
        V.V_TRANSACTION   AS TransactionType,
        TT.TT_NAME        AS TransactionTypeName,
        V.V_NARRATION     AS MasterNarration,
        CP.VD_AC_CODE     AS CashBankCode,
        CP.VD_CHQ_NO      AS ChequeNo,
        CP.VD_CHQ_DATE    AS ChequeDate,
        CP.VD_CHQ_NAME    AS ChequeName
    FROM Finance.VOUCHER V
    LEFT JOIN Finance.TRANSACTION_TYPE TT ON V.V_TRANSACTION = TT.TT_CODE
    LEFT JOIN Finance.VOUCHER_DETAIL CP
           ON CP.VD_TYPE = V.V_TYPE AND CP.VD_NUMBER = V.V_NUMBER
          AND CP.VD_DATAPERIOD = V.V_DATAPERIOD AND CP.VD_SR_NO = @CounterpartSr
    WHERE V.V_TYPE = @VoucherType AND V.V_NUMBER = @VoucherNumber AND V.V_DATAPERIOD = @DataPeriod;
END;
GO

CREATE PROCEDURE [Finance].[VoucherEntry_GetVoucherTypes]
(
    @Nature TINYINT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT VT_CODE AS Code, VT_NAME AS Name, VT_NATURE AS Nature,
           ISNULL(VT_L_NUMBER, 0) AS LastNumber,
           ISNULL(VT_MONTHLY_NUMBER, 0) AS MonthlyNumber,
           ISNULL(VT_DATEWISE_NUMBER, 0) AS DateWiseNumber
    FROM Finance.VOUCHER_TYPE
    WHERE (@Nature IS NULL OR VT_NATURE = @Nature)
    ORDER BY VT_NATURE, VT_CODE;
END;
GO

-- Step 6d: SaveVoucher WITH BillVch columns (authoritative version from 2.Migrate...)
CREATE OR ALTER PROCEDURE [Finance].[VoucherEntry_SaveVoucher]
(
    @DataPeriod       SMALLINT,
    @VoucherType      NVARCHAR(2),
    @VoucherNumber    INT,
    @VoucherDate      DATETIME,
    @TransactionType  INT,
    @UserInitials     NVARCHAR(3),
    @MasterNarration  NVARCHAR(3000),
    @LineItems        [Finance].[VoucherEntryLineItemType] READONLY,
    @IsEdit           BIT = 0
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        IF @IsEdit = 1
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM Finance.VOUCHER
                           WHERE V_DATAPERIOD = @DataPeriod AND V_TYPE = @VoucherType AND V_NUMBER = @VoucherNumber)
                THROW 50001, 'Voucher not found in the current data period, so it cannot be edited.', 1;

            UPDATE Finance.VOUCHER
            SET V_DATE = @VoucherDate, V_TRANSACTION = @TransactionType, V_NARRATION = @MasterNarration
            WHERE V_DATAPERIOD = @DataPeriod AND V_TYPE = @VoucherType AND V_NUMBER = @VoucherNumber;

            DELETE FROM Finance.VOUCHER_DETAIL
            WHERE VD_DATAPERIOD = @DataPeriod AND VD_TYPE = @VoucherType AND VD_NUMBER = @VoucherNumber;
        END
        ELSE
        BEGIN
            INSERT INTO Finance.VOUCHER (V_DATAPERIOD, V_TYPE, V_NUMBER, V_DATE, V_TRANSACTION, V_ENTRY, V_NARRATION, V_P_TYPE, V_ENCLS)
            VALUES (@DataPeriod, @VoucherType, @VoucherNumber, @VoucherDate, @TransactionType, @UserInitials, @MasterNarration, 1, 0);
        END;

        INSERT INTO Finance.VOUCHER_DETAIL (
            VD_DATAPERIOD, VD_TYPE, VD_NUMBER, VD_SR_NO, VD_AC_CODE,
            VD_AMOUNT, VD_DB_CR, VD_NARR1, VD_NARR2, VD_NARR3,
            VD_CC_DETAIL, VD_CC_CODE, VD_CHQ_NO, VD_CHQ_DATE, VD_CHQ_NAME,
            VD_REF_NO, VD_REF_DATE, VD_RCPT_NO, VD_RCPT_DATE,
            VD_BILLNO, VD_BILLDATE, VD_DUEDATE, VD_PONO, VD_PODATE,
            VD_QTY, VD_TAG,
            VD_BILL_VCH_TYPE, VD_BILL_VCH_NUMBER, VD_BILL_VCH_SRNO, VD_BILL_VCH_DATAPERIOD
        )
        SELECT
            @DataPeriod, @VoucherType, @VoucherNumber,
            SerialNo, AccountCode, Amount, DbCrBit,
            Narration1, Narration2, Narration3,
            CostCentreDetail, CostCentreCode, ChequeNo, ChequeDate, ChequeName,
            RefNo, RefDate, ReceiptNo, ReceiptDate,
            BillNo, BillDate, DueDate, PONo, PODate,
            Quantity, Tag,
            BillVchType, BillVchNumber, BillVchSrNo, BillVchDataPeriod
        FROM @LineItems;

        UPDATE Finance.VOUCHER_TYPE
        SET VT_L_NUMBER = @VoucherNumber
        WHERE VT_CODE = @VoucherType AND (VT_L_NUMBER IS NULL OR VT_L_NUMBER < @VoucherNumber);

        DECLARE @MaxRcptNo INT;
        SELECT @MaxRcptNo = ISNULL(MAX(ReceiptNo), 0) FROM @LineItems;
        IF @MaxRcptNo > 0
            UPDATE Finance.CONTROL SET CN_L_RCPT_NO = @MaxRcptNo WHERE CN_L_RCPT_NO < @MaxRcptNo;

        COMMIT TRANSACTION;

        SELECT CAST(1 AS BIT) AS Success, @VoucherType AS VoucherType, @VoucherNumber AS VoucherNumber,
               CONCAT('Voucher ', @VoucherType, '-', @VoucherNumber,
                      CASE WHEN @IsEdit = 1 THEN ' updated successfully!' ELSE ' saved successfully!' END) AS Message;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

-- Step 6e-extra: GetOutstandingBills
CREATE PROCEDURE [Finance].[VoucherEntry_GetOutstandingBills]
(
    @AccountCode         NVARCHAR(5),
    @CurrentVoucherType  NVARCHAR(2)  = NULL,
    @CurrentVoucherNumber INT          = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    -- Returns debit entries for the account that still have an outstanding balance
    -- (VD_AMOUNT > VD_BILL_VCH_AMOUNT or VD_BILL_VCH_AMOUNT IS NULL).
    -- Excludes the current voucher being edited so it doesn't tag itself.
    SELECT
        VD.VD_TYPE                              AS VoucherType,
        VD.VD_NUMBER                            AS VoucherNumber,
        VD.VD_SR_NO                             AS SerialNo,
        VD.VD_DATAPERIOD                        AS DataPeriod,
        VD.VD_AMOUNT                            AS BillAmount,
        ISNULL(VD.VD_BILL_VCH_AMOUNT, 0)        AS PaidAmount,
        (VD.VD_AMOUNT - ISNULL(VD.VD_BILL_VCH_AMOUNT, 0)) AS BalanceAmount,
        VD.VD_BILLNO                            AS BillNo,
        VD.VD_BILLDATE                          AS BillDate,
        V.V_DATE                                AS VoucherDate
    FROM Finance.VOUCHER_DETAIL VD
    LEFT JOIN Finance.VOUCHER V
           ON V.V_TYPE       = VD.VD_TYPE
          AND V.V_NUMBER     = VD.VD_NUMBER
          AND V.V_DATAPERIOD = VD.VD_DATAPERIOD
    WHERE VD.VD_AC_CODE                  = @AccountCode
      AND ISNULL(VD.VD_CONTRA, 0)        = 0
      AND ISNULL(VD.VD_DB_CR, 0)         = 0          -- debit rows only (bills receivable / payable)
      AND (VD.VD_AMOUNT - ISNULL(VD.VD_BILL_VCH_AMOUNT, 0)) > 0
      AND NOT (@CurrentVoucherType IS NOT NULL
               AND VD.VD_TYPE   = @CurrentVoucherType
               AND VD.VD_NUMBER = @CurrentVoucherNumber)
    ORDER BY V.V_DATE, VD.VD_TYPE, VD.VD_NUMBER, VD.VD_SR_NO;
END;
GO

-- Step 6e-extra2: GetPartyTdsInfo
CREATE PROCEDURE [Finance].[VoucherEntry_GetPartyTdsInfo]
(
    @AccountCode NVARCHAR(5)
)
AS
BEGIN
    SET NOCOUNT ON;

    -- Returns TDS configuration for a party account.
    -- P_TDS_AC_CODE  : the TDS payable ledger account code
    -- P_TDS_RATE     : default TDS deduction percentage
    -- P_PAN          : party PAN number
    -- P_NAME / A_NAME: party name
    -- P_TYPE         : party type (vendor / contractor etc.)
    SELECT
        P.P_TDS_CODE  AS TdsAcCode,
        ISNULL(P.P_TDS_RATE, 0) AS TdsRate,
        P.P_PAN_NO          AS PanNumber,
        A.A_NAME         AS PartyName,
        P.P_TYPE         AS PartyType
    FROM Finance.PARTY P
    INNER JOIN Finance.ACCOUNTS A ON A.A_CODE = P.P_AC_CODE
    WHERE P.P_AC_CODE = @AccountCode
      AND ISNULL(P.P_TDS_CODE, '') <> '';
END;
GO

-- Step 6e: UpdateVoucher (from script 3, without BillVch insert - OK since TVP columns default NULL)
CREATE PROCEDURE [Finance].[VoucherEntry_UpdateVoucher]
(
    @DataPeriod      INT,
    @VoucherType     NVARCHAR(2),
    @VoucherNumber   INT,
    @VoucherDate     DATETIME,
    @TransactionType INT,
    @UserInitials    NVARCHAR(3),
    @MasterNarration NVARCHAR(3000),
    @LineItems       [Finance].[VoucherEntryLineItemType] READONLY
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM Finance.VOUCHER
                       WHERE V_DATAPERIOD = @DataPeriod AND V_TYPE = @VoucherType AND V_NUMBER = @VoucherNumber)
            THROW 50001, 'Voucher not found for the given data period.', 1;

        UPDATE Finance.VOUCHER
        SET V_DATE = @VoucherDate, V_TRANSACTION = @TransactionType, V_NARRATION = @MasterNarration
        WHERE V_DATAPERIOD = @DataPeriod AND V_TYPE = @VoucherType AND V_NUMBER = @VoucherNumber;

        DELETE FROM Finance.VOUCHER_DETAIL
        WHERE VD_DATAPERIOD = @DataPeriod AND VD_TYPE = @VoucherType AND VD_NUMBER = @VoucherNumber;

        INSERT INTO Finance.VOUCHER_DETAIL (
            VD_DATAPERIOD, VD_TYPE, VD_NUMBER, VD_SR_NO, VD_AC_CODE,
            VD_AMOUNT, VD_DB_CR, VD_NARR1, VD_NARR2, VD_NARR3,
            VD_CC_DETAIL, VD_CC_CODE, VD_CHQ_NO, VD_CHQ_DATE, VD_CHQ_NAME,
            VD_REF_NO, VD_REF_DATE, VD_RCPT_NO, VD_RCPT_DATE,
            VD_BILLNO, VD_BILLDATE, VD_DUEDATE, VD_PONO, VD_PODATE,
            VD_QTY, VD_TAG
        )
        SELECT @DataPeriod, @VoucherType, @VoucherNumber,
               SerialNo, AccountCode, Amount, DbCrBit,
               Narration1, Narration2, Narration3,
               CostCentreDetail, CostCentreCode, ChequeNo, ChequeDate, ChequeName,
               RefNo, RefDate, ReceiptNo, ReceiptDate,
               BillNo, BillDate, DueDate, PONo, PODate,
               Quantity, Tag
        FROM @LineItems;

        DECLARE @MaxRcptNo INT;
        SELECT @MaxRcptNo = ISNULL(MAX(ReceiptNo), 0) FROM @LineItems;
        IF @MaxRcptNo > 0
            UPDATE Finance.CONTROL SET CN_L_RCPT_NO = @MaxRcptNo WHERE CN_L_RCPT_NO < @MaxRcptNo;

        COMMIT TRANSACTION;

        SELECT CAST(1 AS BIT) AS Success, @VoucherType AS VoucherType, @VoucherNumber AS VoucherNumber,
               CONCAT('Voucher ', @VoucherType, '-', @VoucherNumber, ' updated successfully!') AS Message;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

CREATE PROCEDURE [Finance].[VoucherEntry_SearchAccounts]
(
    @Pattern    NVARCHAR(4000),
    @MaxResults INT = 30
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@MaxResults)
        A.A_CODE AS AccountCode, A.A_NAME AS AccountName, A.A_LEDGER AS Ledger,
        CASE WHEN L.L_AC_CODE IS NOT NULL THEN 1 ELSE 0 END AS IsControlAccount,
        CASE WHEN ISNULL(A.A_CC_MANDATORY, 0) = 1 THEN 1 ELSE 0 END AS RequiresCostCentre
    FROM Finance.ACCOUNTS A
    LEFT JOIN (SELECT DISTINCT L_AC_CODE FROM Finance.LEDGER) L ON A.A_CODE = L.L_AC_CODE
    WHERE ISNULL(A.A_LOCK, 0) = 0
      AND (A.A_CODE LIKE @Pattern OR A.A_NAME LIKE @Pattern)
    ORDER BY A.A_NAME;
END;
GO

-- Step 6f: Voucher Entry menu wiring
DECLARE @ParentId INT;
SELECT @ParentId = Id FROM dbo.Permissions WHERE PermissionCode = N'ACTIVITIES_FINANCE';

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_FINANCE_VOUCHER_ENTRY')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, Module, OrderIndex)
    VALUES (N'MANAGE_FINANCE_VOUCHER_ENTRY', N'Finance Voucher Entry (API)', @ParentId, N'', N'bi-receipt', N'Finance', 0);
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_FINANCE_VOUCHER_CASH')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, Module, OrderIndex)
    VALUES (N'MANAGE_FINANCE_VOUCHER_CASH', N'Cash Voucher Entry', @ParentId, N'/Finance/Activities/VoucherEntry/Cash', N'bi-cash-coin', N'Finance', 10);
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_FINANCE_VOUCHER_BANK')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, Module, OrderIndex)
    VALUES (N'MANAGE_FINANCE_VOUCHER_BANK', N'Bank Voucher Entry', @ParentId, N'/Finance/Activities/VoucherEntry/Bank', N'bi-bank', N'Finance', 20);
END

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_FINANCE_VOUCHER_JOURNAL')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, Module, OrderIndex)
    VALUES (N'MANAGE_FINANCE_VOUCHER_JOURNAL', N'Journal Voucher Entry', @ParentId, N'/Finance/Activities/VoucherEntry/Journal', N'bi-journal-text', N'Finance', 30);
END

DECLARE @AdminRoleId INT;
SELECT @AdminRoleId = Id FROM dbo.Roles WHERE Name = N'Admin';
INSERT INTO dbo.RolePermissions (RoleId, PermissionId, CanView, CanAdd, CanEdit, CanDelete)
SELECT @AdminRoleId, Id, 1, 1, 1, 1
FROM dbo.Permissions
WHERE PermissionCode IN (N'MANAGE_FINANCE_VOUCHER_ENTRY', N'MANAGE_FINANCE_VOUCHER_CASH',
                         N'MANAGE_FINANCE_VOUCHER_BANK',  N'MANAGE_FINANCE_VOUCHER_JOURNAL')
  AND NOT EXISTS (SELECT 1 FROM dbo.RolePermissions RP
                  WHERE RP.RoleId = @AdminRoleId AND RP.PermissionId = dbo.Permissions.Id);

SELECT 'Done. Cash, Bank, and Journal Voucher Entry added to menu.' AS Result;
GO

-- ============================================================================
PRINT '=== [7/9] Bill Reconciliation: stored procedures ==='
GO

DROP PROCEDURE IF EXISTS [Finance].[BillReco_VoucherTagReset];
GO
DROP PROCEDURE IF EXISTS [Finance].[BillReco_VoucherLinkUpdate];
GO
DROP PROCEDURE IF EXISTS [Finance].[BillReco_VoucherLinkGet];
GO
DROP PROCEDURE IF EXISTS [Finance].[BillReco_VoucherBalanceGet];
GO
DROP PROCEDURE IF EXISTS [Finance].[BillReco_VoucherAmountUpdate];
GO
DROP PROCEDURE IF EXISTS [Finance].[BillReco_TaggingDataGet];
GO
DROP PROCEDURE IF EXISTS [Finance].[BillReco_SearchAccounts];
GO
DROP PROCEDURE IF EXISTS [Finance].[BillReco_PartyTagReset];
GO
DROP PROCEDURE IF EXISTS [Finance].[BillReco_OpeningTagUpdate];
GO
DROP PROCEDURE IF EXISTS [Finance].[BillReco_OpeningTagReduce];
GO
DROP PROCEDURE IF EXISTS [Finance].[BillReco_OpeningTagClear];
GO
DROP PROCEDURE IF EXISTS [Finance].[BillReco_OpeningGet];
GO
DROP PROCEDURE IF EXISTS [Finance].[BillReco_FifoDataGet];
GO
DROP PROCEDURE IF EXISTS [Finance].[BillReco_AccountInfoGet];
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [Finance].[BillReco_AccountInfoGet]
    @AccountCode NVARCHAR(5)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT A_CODE AS AccountCode, A_NAME AS AccountName,
           ISNULL(A_OP_BAL, 0) AS OpeningBalance,
           CAST(ISNULL(A_DB_CR, 0) AS bit) AS IsCredit,
           ISNULL(A_TAG_OPENING, 0) AS TaggedOpening
    FROM Finance.Accounts
    WHERE A_CODE = @AccountCode;
END
GO

CREATE PROCEDURE [Finance].[BillReco_FifoDataGet]
    @AccountCode NVARCHAR(5),
    @FromDate    DATETIME,
    @ToDate      DATETIME,
    @IsDebit     BIT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT A.VD_DATAPERIOD AS VdDataPeriod, A.VD_TYPE AS VdType, A.VD_NUMBER AS VdNumber,
           A.VD_SR_NO AS VdSrNo, V.V_DATE AS VdDate, A.VD_AMOUNT AS VdAmount,
           ISNULL(A.VD_BILL_VCH_AMOUNT, 0) AS TagAmount,
           (ISNULL(A.VD_AMOUNT, 0) - ISNULL(A.VD_BILL_VCH_AMOUNT, 0)) AS BalanceAmount
    FROM Finance.VOUCHER_DETAIL A
    LEFT OUTER JOIN Finance.VOUCHER V ON V.V_TYPE = A.VD_TYPE AND V.V_NUMBER = A.VD_NUMBER AND V.V_DATAPERIOD = A.VD_DATAPERIOD
    WHERE A.VD_AC_CODE = @AccountCode AND ISNULL(A.VD_CONTRA, 0) = 0
      AND (ISNULL(A.VD_AMOUNT, 0) - ISNULL(A.VD_BILL_VCH_AMOUNT, 0)) > 0
      AND (V.V_DATE IS NULL OR V.V_DATE BETWEEN @FromDate AND @ToDate)
      AND ((@IsDebit = 1 AND ISNULL(A.VD_DB_CR, 0) = 0) OR (@IsDebit = 0 AND ISNULL(A.VD_DB_CR, 0) <> 0))
    ORDER BY V.V_DATE, A.VD_TYPE, A.VD_NUMBER, A.VD_SR_NO;
END
GO

CREATE PROCEDURE [Finance].[BillReco_OpeningGet]
    @AccountCode NVARCHAR(5)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ISNULL(A_OP_BAL, 0) AS OpeningBalance, CAST(ISNULL(A_DB_CR, 0) AS bit) AS IsCredit,
           ISNULL(A_TAG_OPENING, 0) AS TaggedOpening
    FROM Finance.Accounts WITH (UPDLOCK) WHERE A_CODE = @AccountCode;
END
GO

CREATE PROCEDURE [Finance].[BillReco_OpeningTagClear]
    @AccountCode NVARCHAR(5)
AS
BEGIN
    UPDATE Finance.Accounts SET A_TAG_OPENING = 0 WHERE A_CODE = @AccountCode;
END
GO

CREATE PROCEDURE [Finance].[BillReco_OpeningTagReduce]
    @TagAmount   NUMERIC(18,2),
    @AccountCode NVARCHAR(5)
AS
BEGIN
    UPDATE Finance.Accounts
    SET A_TAG_OPENING = CASE WHEN ISNULL(A_TAG_OPENING, 0) >= @TagAmount THEN A_TAG_OPENING - @TagAmount ELSE 0 END
    WHERE A_CODE = @AccountCode;
END
GO

CREATE PROCEDURE [Finance].[BillReco_OpeningTagUpdate]
    @TagAmount   NUMERIC(18,2),
    @AccountCode NVARCHAR(5)
AS
BEGIN
    UPDATE Finance.Accounts SET A_TAG_OPENING = ISNULL(A_TAG_OPENING, 0) + @TagAmount
    WHERE A_CODE = @AccountCode;
END
GO

CREATE PROCEDURE [Finance].[BillReco_PartyTagReset]
    @AccountCode NVARCHAR(5)
AS
BEGIN
    UPDATE Finance.VOUCHER_DETAIL
    SET VD_BILL_VCH_TYPE = NULL, VD_BILL_VCH_NUMBER = NULL, VD_BILL_VCH_SRNO = NULL,
        VD_BILL_VCH_DATAPERIOD = NULL, VD_BILL_VCH_AMOUNT = 0
    WHERE VD_AC_CODE = @AccountCode;
END
GO

CREATE PROCEDURE [Finance].[BillReco_SearchAccounts]
    @Term NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 50 A_CODE AS AccountCode, A_NAME AS AccountName
    FROM Finance.Accounts
    WHERE (@Term IS NULL OR @Term = '' OR A_CODE LIKE '%' + @Term + '%' OR A_NAME LIKE '%' + @Term + '%')
    ORDER BY A_NAME;
END
GO

CREATE PROCEDURE [Finance].[BillReco_TaggingDataGet]
    @AccountCode NVARCHAR(5),
    @FromDate    DATETIME,
    @ToDate      DATETIME,
    @IsDebit     BIT,
    @OnlyBalance BIT,
    @RefFilter   NVARCHAR(50)  = NULL,
    @AmtFilter   NUMERIC(18,2) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
          A.VD_DATAPERIOD AS VdDataPeriod, A.VD_TYPE AS VdType, A.VD_NUMBER AS VdNumber,
          A.VD_SR_NO AS VdSrNo, V.V_DATE AS VdDate, A.VD_AMOUNT AS VdAmount,
          ISNULL(A.VD_BILL_VCH_AMOUNT, 0) AS TagAmount,
          (ISNULL(A.VD_AMOUNT, 0) - ISNULL(A.VD_BILL_VCH_AMOUNT, 0)) AS BalanceAmount,
          CAST(A.VD_REF_NO AS varchar(50)) AS VdRefNo, A.VD_REF_DATE AS VdRefDate,
          ISNULL(A.VD_CHQ_NO, PrSub.PrNo) AS VdChqNo, ISNULL(A.VD_CHQ_DATE, PrSub.PrDate) AS VdChqDate,
          PrSub.PrNo AS PrNo, PrSub.PrDate AS PrDate, A.VD_PONO AS PoNo, A.VD_PODATE AS PoDate,
          A.VD_BILL_VCH_TYPE AS BillVchType, A.VD_BILL_VCH_NUMBER AS BillVchNumber,
          A.VD_BILL_VCH_SRNO AS BillVchSrNo, A.VD_BILL_VCH_DATAPERIOD AS BillVchDataPeriod
    FROM Finance.VOUCHER_DETAIL A
    LEFT OUTER JOIN Finance.VOUCHER V ON V.V_TYPE = A.VD_TYPE AND V.V_NUMBER = A.VD_NUMBER AND V.V_DATAPERIOD = A.VD_DATAPERIOD
    OUTER APPLY (
        SELECT TOP 1 CAST(PR.PR_NUMBER AS varchar(50)) AS PrNo, PR.PR_Date AS PrDate
        FROM Sales.INVOICE INV
        INNER JOIN Sales.PAYMENT_RECEIPT PR ON PR.PR_DATAPERIOD = INV.I_PR_DATAPERIOD AND PR.PR_NUMBER = INV.I_PR_NUMBER
        WHERE INV.I_NUMBER = A.VD_REF_NO AND INV.I_DATE = A.VD_REF_DATE
    ) PrSub
    WHERE A.VD_AC_CODE = @AccountCode AND ISNULL(A.VD_CONTRA, 0) = 0
      AND (V.V_DATE IS NULL OR V.V_DATE BETWEEN @FromDate AND @ToDate)
      AND ((@IsDebit = 1 AND ISNULL(A.VD_DB_CR, 0) = 0) OR (@IsDebit = 0 AND ISNULL(A.VD_DB_CR, 0) <> 0))
      AND (@OnlyBalance = 0 OR (ISNULL(A.VD_AMOUNT, 0) - ISNULL(A.VD_BILL_VCH_AMOUNT, 0)) > 0)
      AND (@RefFilter IS NULL OR @RefFilter = ''
           OR (CAST(A.VD_REF_NO AS varchar(50)) LIKE '%' + @RefFilter + '%' OR A.VD_CHQ_NO LIKE '%' + @RefFilter + '%' OR PrSub.PrNo LIKE '%' + @RefFilter + '%'))
      AND (@AmtFilter IS NULL OR @AmtFilter <= 0
           OR (A.VD_AMOUNT = @AmtFilter OR (ISNULL(A.VD_AMOUNT, 0) - ISNULL(A.VD_BILL_VCH_AMOUNT, 0)) = @AmtFilter))
    ORDER BY V.V_DATE, A.VD_TYPE, A.VD_NUMBER, A.VD_SR_NO;
END
GO

CREATE PROCEDURE [Finance].[BillReco_VoucherAmountUpdate]
    @TagAmount  NUMERIC(18,2),
    @DataPeriod SMALLINT,
    @Type       NVARCHAR(2),
    @Number     INT,
    @SrNo       INT
AS
BEGIN
    UPDATE Finance.VOUCHER_DETAIL
    SET VD_BILL_VCH_AMOUNT = ISNULL(VD_BILL_VCH_AMOUNT, 0) + @TagAmount
    WHERE VD_DATAPERIOD = @DataPeriod AND VD_TYPE = @Type AND VD_NUMBER = @Number AND VD_SR_NO = @SrNo;
END
GO

CREATE PROCEDURE [Finance].[BillReco_VoucherBalanceGet]
    @DataPeriod SMALLINT,
    @Type       NVARCHAR(2),
    @Number     INT,
    @SrNo       INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT VD_AMOUNT, ISNULL(VD_BILL_VCH_AMOUNT, 0) AS TagAmount
    FROM Finance.VOUCHER_DETAIL WITH (UPDLOCK)
    WHERE VD_DATAPERIOD = @DataPeriod AND VD_TYPE = @Type AND VD_NUMBER = @Number AND VD_SR_NO = @SrNo;
END
GO

CREATE PROCEDURE [Finance].[BillReco_VoucherLinkGet]
    @DataPeriod SMALLINT,
    @Type       NVARCHAR(2),
    @Number     INT,
    @SrNo       INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT VD_AC_CODE AS AccountCode, VD_BILL_VCH_TYPE AS LinkedType, VD_BILL_VCH_NUMBER AS LinkedNumber,
           VD_BILL_VCH_SRNO AS LinkedSrNo, VD_BILL_VCH_DATAPERIOD AS LinkedDataPeriod,
           ISNULL(VD_BILL_VCH_AMOUNT, 0) AS TagAmount
    FROM Finance.VOUCHER_DETAIL WITH (UPDLOCK)
    WHERE VD_DATAPERIOD = @DataPeriod AND VD_TYPE = @Type AND VD_NUMBER = @Number AND VD_SR_NO = @SrNo;
END
GO

CREATE PROCEDURE [Finance].[BillReco_VoucherLinkUpdate]
    @LinkType       NVARCHAR(2),
    @LinkNumber     INT,
    @LinkSrNo       SMALLINT,
    @LinkDataPeriod SMALLINT,
    @TagAmount      NUMERIC(18,2),
    @DataPeriod     SMALLINT,
    @Type           NVARCHAR(2),
    @Number         INT,
    @SrNo           INT
AS
BEGIN
    UPDATE Finance.VOUCHER_DETAIL
    SET VD_BILL_VCH_TYPE = @LinkType, VD_BILL_VCH_NUMBER = @LinkNumber, VD_BILL_VCH_SRNO = @LinkSrNo,
        VD_BILL_VCH_DATAPERIOD = @LinkDataPeriod, VD_BILL_VCH_AMOUNT = ISNULL(VD_BILL_VCH_AMOUNT, 0) + @TagAmount
    WHERE VD_DATAPERIOD = @DataPeriod AND VD_TYPE = @Type AND VD_NUMBER = @Number AND VD_SR_NO = @SrNo;
END
GO

CREATE PROCEDURE [Finance].[BillReco_VoucherTagReset]
    @DataPeriod SMALLINT,
    @Type       NVARCHAR(2),
    @Number     INT,
    @SrNo       INT
AS
BEGIN
    UPDATE Finance.VOUCHER_DETAIL
    SET VD_BILL_VCH_TYPE = NULL, VD_BILL_VCH_NUMBER = NULL, VD_BILL_VCH_SRNO = NULL,
        VD_BILL_VCH_DATAPERIOD = NULL, VD_BILL_VCH_AMOUNT = 0
    WHERE VD_DATAPERIOD = @DataPeriod AND VD_TYPE = @Type AND VD_NUMBER = @Number AND VD_SR_NO = @SrNo;
END
GO

-- Bill Reco menu wiring
DECLARE @BrParentId INT;
SELECT @BrParentId = Id FROM dbo.Permissions WHERE PermissionCode = N'ACTIVITIES_FINANCE';

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_FINANCE_BILL_RECO')
BEGIN
    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, Module, OrderIndex)
    VALUES (N'MANAGE_FINANCE_BILL_RECO', N'Bill Reconciliation (Tag Debtors/Creditors)',
            @BrParentId, N'/Finance/Activities/BillReco/Index', N'bi-link-45deg', N'Finance', 50);
END

DECLARE @BrPermId INT, @BrRoleId INT;
SELECT @BrPermId = Id FROM dbo.Permissions WHERE PermissionCode = N'MANAGE_FINANCE_BILL_RECO';
SELECT @BrRoleId = Id FROM dbo.Roles WHERE Name = N'Admin';
IF @BrPermId IS NOT NULL AND @BrRoleId IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT 1 FROM dbo.RolePermissions WHERE RoleId = @BrRoleId AND PermissionId = @BrPermId)
        INSERT INTO dbo.RolePermissions (RoleId, PermissionId, CanView, CanAdd, CanEdit, CanDelete)
        VALUES (@BrRoleId, @BrPermId, 1, 1, 1, 1);
END
GO

-- ============================================================================
PRINT '=== [8/9] Sales: Sale Advice stored procedures ==='
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Sales].[Sale_Advice_Update]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Sales].[Sale_Advice_Update];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Sales].[Sale_Advice_Insert]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Sales].[Sale_Advice_Insert];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Sales].[Sale_Advice_GetAll]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Sales].[Sale_Advice_GetAll];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Sales].[Sale_Advice_Get]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Sales].[Sale_Advice_Get];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Sales].[Sale_Advice_Detail_Get]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Sales].[Sale_Advice_Detail_Get];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Sales].[Sale_Advice_Delete]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Sales].[Sale_Advice_Delete];
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [Sales].[Sale_Advice_Delete]
(
    @SaleAdviceNumber INT,
    @DataPeriod       SMALLINT = 501
)
AS
BEGIN
    SET NOCOUNT ON; SET FMTONLY OFF; SET DATEFORMAT DMY;

    IF NOT EXISTS (SELECT 1 FROM [Sales].[SALE_ADVICE] WHERE [SA_Dataperiod] = @DataPeriod AND [SA_NO] = @SaleAdviceNumber)
    BEGIN SELECT Message = 'SALE ADVICE not found.', Success = 'FALSE', Code = '404'; RETURN; END

    IF EXISTS (SELECT 1 FROM [Sales].[SA_QUOTA] WHERE [Sq_Dataperiod] = @DataPeriod AND [SQ_NO] = @SaleAdviceNumber AND ISNULL([SQ_LIFT_QTY], 0) > 0)
    BEGIN SELECT Message = 'Lifting already done against this SALE ADVICE. It cannot be deleted.', Success = 'FALSE', Code = '409'; RETURN; END

    DECLARE @own BIT = CASE WHEN @@TRANCOUNT = 0 THEN 1 ELSE 0 END;
    BEGIN TRY
        IF @own = 1 BEGIN TRAN; ELSE SAVE TRAN SaleAdviceDelete;
        DELETE FROM [Sales].[SA_QUOTA]  WHERE [Sq_Dataperiod] = @DataPeriod AND [SQ_NO] = @SaleAdviceNumber;
        DELETE FROM [Sales].[SALE_ADVICE] WHERE [SA_Dataperiod] = @DataPeriod AND [SA_NO] = @SaleAdviceNumber;
        IF @own = 1 COMMIT TRAN;
        SELECT Message = 'SALE ADVICE deleted successfully.', Success = 'TRUE', Code = '203';
    END TRY
    BEGIN CATCH
        IF XACT_STATE() = -1 ROLLBACK TRAN;
        ELSE IF @own = 1 AND @@TRANCOUNT > 0 ROLLBACK TRAN;
        ELSE IF @own = 0 ROLLBACK TRAN SaleAdviceDelete;
        SELECT Message = ERROR_MESSAGE(), Success = 'FALSE', Code = '403';
    END CATCH
END
GO

CREATE PROCEDURE [Sales].[Sale_Advice_Detail_Get]
(
    @SaleAdviceNumber INT,
    @DataPeriod       SMALLINT = 501
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT [Sq_Dataperiod] AS [DataPeriod], [SQ_NO] AS [SaleAdviceNumber], [SQ_SR_NO] AS [SerialNumber],
           [SQ_PRODUCT] AS [ProductCode], [SQ_GRADE] AS [ProductGradeCode], [SQ_QTY] AS [Quantity],
           [SQ_RATE] AS [Rate], [Sq_Season] AS [Season]
    FROM [Sales].[SA_QUOTA]
    WHERE [Sq_Dataperiod] = @DataPeriod AND [SQ_NO] = @SaleAdviceNumber
    ORDER BY [SQ_SR_NO];
END
GO

CREATE PROCEDURE [Sales].[Sale_Advice_Get]
(
    @SaleAdviceNumber INT,
    @DataPeriod       SMALLINT = 501
)
AS
BEGIN
    SET NOCOUNT ON; SET FMTONLY OFF; SET DATEFORMAT DMY;
    BEGIN TRY
        SELECT [SA_Dataperiod] AS [DataPeriod], [SA_NO] AS [SaleAdviceNumber], [SA_AGENT] AS [AgentCode],
               [SA_DT_FR] AS [ValidFromDate], [SA_DT_TL] AS [ValidTillDate], [SA_TOTAL_QTY] AS [TotalQuantity],
               [SA_Reference_No] AS [ReferenceNumber], [SA_Approved_By] AS [ApprovedBy], [SA_Approved_Date] AS [ApprovedDate]
        FROM [Sales].[SALE_ADVICE]
        WHERE [SA_Dataperiod] = @DataPeriod AND [SA_NO] = @SaleAdviceNumber;
    END TRY
    BEGIN CATCH SELECT Message = ERROR_MESSAGE(), Success = 'FALSE', Code = '403'; END CATCH
END
GO

CREATE PROCEDURE [Sales].[Sale_Advice_GetAll]
(
    @DataPeriod SMALLINT = 501
)
AS
BEGIN
    SET NOCOUNT ON; SET FMTONLY OFF; SET DATEFORMAT DMY;
    BEGIN TRY
        SELECT SA.[SA_Dataperiod] AS [DataPeriod], SA.[SA_NO] AS [SaleAdviceNumber], SA.[SA_AGENT] AS [AgentCode],
               SA.[SA_DT_FR] AS [ValidFromDate], SA.[SA_DT_TL] AS [ValidTillDate], SA.[SA_TOTAL_QTY] AS [TotalQuantity],
               SA.[SA_Reference_No] AS [ReferenceNumber], SA.[SA_Approved_By] AS [ApprovedBy], SA.[SA_Approved_Date] AS [ApprovedDate],
               SQ.[SQ_SR_NO] AS [SerialNumber], SQ.[SQ_PRODUCT] AS [ProductCode], SQ.[SQ_GRADE] AS [ProductGradeCode],
               SQ.[SQ_QTY] AS [Quantity], SQ.[SQ_RATE] AS [Rate], SQ.[Sq_Season] AS [Season]
        FROM [Sales].[SALE_ADVICE] SA
        LEFT JOIN [Sales].[SA_QUOTA] SQ ON SQ.[Sq_Dataperiod] = SA.[SA_Dataperiod] AND SQ.[SQ_NO] = SA.[SA_NO]
        WHERE SA.[SA_Dataperiod] = @DataPeriod
        ORDER BY SA.[SA_NO] DESC, SQ.[SQ_SR_NO];
    END TRY
    BEGIN CATCH SELECT Message = ERROR_MESSAGE(), Success = 'FALSE', Code = '403'; END CATCH
END
GO

CREATE PROCEDURE [Sales].[Sale_Advice_Insert]
(
    @SaleAdviceNumber INT,
    @ValidFromDate    DATETIME,
    @ValidTillDate    DATETIME,
    @AgentCode        INT = NULL,
    @ReferenceNumber  NVARCHAR(30) = NULL,
    @ApprovedBy       NVARCHAR(3)  = NULL,
    @ApprovedDate     DATETIME     = NULL,
    @TotalQuantity    NUMERIC(18,1)= NULL,
    @DetailsJson      NVARCHAR(MAX),
    @DataPeriod       SMALLINT = 501
)
AS
BEGIN
    SET NOCOUNT ON; SET FMTONLY OFF; SET DATEFORMAT DMY;

    IF EXISTS (SELECT 1 FROM [Sales].[SALE_ADVICE] WHERE [SA_Dataperiod] = @DataPeriod AND [SA_NO] = @SaleAdviceNumber)
    BEGIN SELECT Message = 'Sale Advice No already exists for this period.', Success = 'FALSE', Code = '409'; RETURN; END

    IF @ValidTillDate < @ValidFromDate
    BEGIN SELECT Message = 'Valid Till cannot be before Valid From.', Success = 'FALSE', Code = '400'; RETURN; END

    IF ISJSON(@DetailsJson) = 0 OR NOT EXISTS (SELECT 1 FROM OPENJSON(@DetailsJson))
    BEGIN SELECT Message = 'At least one valid detail is required.', Success = 'FALSE', Code = '400'; RETURN; END

    DECLARE @own BIT = CASE WHEN @@TRANCOUNT = 0 THEN 1 ELSE 0 END;
    BEGIN TRY
        IF @own = 1 BEGIN TRAN; ELSE SAVE TRAN SaleAdviceInsert;
        INSERT INTO [Sales].[SALE_ADVICE] ([SA_Dataperiod],[SA_NO],[SA_AGENT],[SA_DT_FR],[SA_DT_TL],[SA_TOTAL_QTY],[SA_Reference_No],[SA_Approved_By],[SA_Approved_Date])
        VALUES (@DataPeriod,@SaleAdviceNumber,@AgentCode,@ValidFromDate,@ValidTillDate,@TotalQuantity,@ReferenceNumber,@ApprovedBy,@ApprovedDate);
        INSERT INTO [Sales].[SA_QUOTA] ([Sq_Dataperiod],[SQ_NO],[SQ_SR_NO],[SQ_PRODUCT],[SQ_GRADE],[SQ_QTY],[SQ_RATE],[Sq_Season])
        SELECT @DataPeriod,@SaleAdviceNumber,CAST(j.[key] AS TINYINT)+1,d.ProductCode,d.ProductGradeCode,d.Quantity,d.Rate,d.Season
        FROM OPENJSON(@DetailsJson) j
        CROSS APPLY OPENJSON(j.[value]) WITH (ProductCode TINYINT '$.ProductCode', ProductGradeCode TINYINT '$.ProductGradeCode',
            Quantity NUMERIC(18,2) '$.Quantity', Rate NUMERIC(18,5) '$.Rate', Season NVARCHAR(10) '$.Season') d;
        IF @own = 1 COMMIT TRAN;
        SELECT Message = 'SALE ADVICE saved successfully.', Success = 'TRUE', Code = '201';
    END TRY
    BEGIN CATCH
        IF XACT_STATE() = -1 ROLLBACK TRAN;
        ELSE IF @own = 1 AND @@TRANCOUNT > 0 ROLLBACK TRAN;
        ELSE IF @own = 0 ROLLBACK TRAN SaleAdviceInsert;
        SELECT Message = ERROR_MESSAGE(), Success = 'FALSE', Code = '403';
    END CATCH
END
GO

CREATE PROCEDURE [Sales].[Sale_Advice_Update]
(
    @SaleAdviceNumber INT,
    @ValidFromDate    DATETIME,
    @ValidTillDate    DATETIME,
    @AgentCode        INT = NULL,
    @ReferenceNumber  NVARCHAR(30) = NULL,
    @ApprovedBy       NVARCHAR(3)  = NULL,
    @ApprovedDate     DATETIME     = NULL,
    @TotalQuantity    NUMERIC(18,1)= NULL,
    @DetailsJson      NVARCHAR(MAX),
    @DataPeriod       SMALLINT = 501
)
AS
BEGIN
    SET NOCOUNT ON; SET FMTONLY OFF; SET DATEFORMAT DMY;

    IF NOT EXISTS (SELECT 1 FROM [Sales].[SALE_ADVICE] WHERE [SA_Dataperiod] = @DataPeriod AND [SA_NO] = @SaleAdviceNumber)
    BEGIN SELECT Message = 'SALE ADVICE not found.', Success = 'FALSE', Code = '404'; RETURN; END

    IF @ValidTillDate < @ValidFromDate
    BEGIN SELECT Message = 'Valid Till cannot be before Valid From.', Success = 'FALSE', Code = '400'; RETURN; END

    IF ISJSON(@DetailsJson) = 0 OR NOT EXISTS (SELECT 1 FROM OPENJSON(@DetailsJson))
    BEGIN SELECT Message = 'At least one valid detail is required.', Success = 'FALSE', Code = '400'; RETURN; END

    DECLARE @New TABLE (SerialNumber TINYINT, ProductCode TINYINT, ProductGradeCode TINYINT,
                        Quantity NUMERIC(18,2), Rate NUMERIC(18,5), Season NVARCHAR(10), Rn INT);
    DECLARE @Old TABLE (ProductCode TINYINT, ProductGradeCode TINYINT, LiftQty NUMERIC(18,2), LiftRate NUMERIC(18,5), Rn INT);

    BEGIN TRY
        INSERT INTO @New SELECT CAST(j.[key] AS TINYINT)+1,d.ProductCode,d.ProductGradeCode,d.Quantity,d.Rate,d.Season,
            ROW_NUMBER() OVER (PARTITION BY d.ProductCode,d.ProductGradeCode ORDER BY CAST(j.[key] AS INT))
        FROM OPENJSON(@DetailsJson) j CROSS APPLY OPENJSON(j.[value])
        WITH (ProductCode TINYINT '$.ProductCode', ProductGradeCode TINYINT '$.ProductGradeCode',
              Quantity NUMERIC(18,2) '$.Quantity', Rate NUMERIC(18,5) '$.Rate', Season NVARCHAR(10) '$.Season') d;
        INSERT INTO @Old SELECT [SQ_PRODUCT],[SQ_GRADE],[SQ_LIFT_QTY],[SQ_LIFT_RATE],
            ROW_NUMBER() OVER (PARTITION BY [SQ_PRODUCT],[SQ_GRADE] ORDER BY [SQ_SR_NO])
        FROM [Sales].[SA_QUOTA] WHERE [Sq_Dataperiod]=@DataPeriod AND [SQ_NO]=@SaleAdviceNumber;
    END TRY
    BEGIN CATCH SELECT Message = ERROR_MESSAGE(), Success = 'FALSE', Code = '400'; RETURN; END CATCH

    IF EXISTS (SELECT 1 FROM @Old o WHERE ISNULL(o.LiftQty,0) > 0
               AND NOT EXISTS (SELECT 1 FROM @New n WHERE n.ProductCode=o.ProductCode AND n.ProductGradeCode=o.ProductGradeCode AND n.Rn=o.Rn))
    BEGIN SELECT Message = 'A line with lifting already done cannot be removed or changed.', Success = 'FALSE', Code = '409'; RETURN; END

    DECLARE @own BIT = CASE WHEN @@TRANCOUNT = 0 THEN 1 ELSE 0 END;
    BEGIN TRY
        IF @own = 1 BEGIN TRAN; ELSE SAVE TRAN SaleAdviceUpdate;
        UPDATE [Sales].[SALE_ADVICE] SET [SA_AGENT]=@AgentCode,[SA_DT_FR]=@ValidFromDate,[SA_DT_TL]=@ValidTillDate,
               [SA_TOTAL_QTY]=@TotalQuantity,[SA_Reference_No]=@ReferenceNumber,[SA_Approved_By]=@ApprovedBy,[SA_Approved_Date]=@ApprovedDate
        WHERE [SA_Dataperiod]=@DataPeriod AND [SA_NO]=@SaleAdviceNumber;
        DELETE FROM [Sales].[SA_QUOTA] WHERE [Sq_Dataperiod]=@DataPeriod AND [SQ_NO]=@SaleAdviceNumber;
        INSERT INTO [Sales].[SA_QUOTA] ([Sq_Dataperiod],[SQ_NO],[SQ_SR_NO],[SQ_PRODUCT],[SQ_GRADE],[SQ_QTY],[SQ_RATE],[SQ_LIFT_QTY],[SQ_LIFT_RATE],[Sq_Season])
        SELECT @DataPeriod,@SaleAdviceNumber,n.SerialNumber,n.ProductCode,n.ProductGradeCode,n.Quantity,n.Rate,o.LiftQty,o.LiftRate,n.Season
        FROM @New n LEFT JOIN @Old o ON o.ProductCode=n.ProductCode AND o.ProductGradeCode=n.ProductGradeCode AND o.Rn=n.Rn;
        IF @own = 1 COMMIT TRAN;
        SELECT Message = 'SALE ADVICE updated successfully.', Success = 'TRUE', Code = '202';
    END TRY
    BEGIN CATCH
        IF XACT_STATE() = -1 ROLLBACK TRAN;
        ELSE IF @own = 1 AND @@TRANCOUNT > 0 ROLLBACK TRAN;
        ELSE IF @own = 0 ROLLBACK TRAN SaleAdviceUpdate;
        SELECT Message = ERROR_MESSAGE(), Success = 'FALSE', Code = '403';
    END CATCH
END
GO

-- Sale Advice permission
IF NOT EXISTS (SELECT 1 FROM [dbo].[Permissions] WHERE PermissionCode = 'MANAGE_SALES_SALE_ADVICE')
BEGIN
    INSERT INTO [dbo].[Permissions] ([PermissionCode],[PermissionName],[MenuParentId],[Url],[Icon],[Module],[OrderIndex])
    VALUES ('MANAGE_SALES_SALE_ADVICE','Sale Advice Entry',21,'/sales/activities/sale-advice/Index','bi-table','Sales',1);
    PRINT 'MANAGE_SALES_SALE_ADVICE permission inserted';
END
ELSE
    PRINT 'MANAGE_SALES_SALE_ADVICE permission already exists - skipped';
GO

-- ============================================================================
PRINT '=== [9/9] Sales: Sale Order stored procedures ==='
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Sales].[Sale_Order_Update]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Sales].[Sale_Order_Update];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Sales].[Sale_Order_Insert]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Sales].[Sale_Order_Insert];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Sales].[Sale_Order_GetAll]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Sales].[Sale_Order_GetAll];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Sales].[Sale_Order_Get]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Sales].[Sale_Order_Get];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Sales].[Sale_Order_Detail_Get]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Sales].[Sale_Order_Detail_Get];
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Sales].[Sale_Order_Delete]') AND type IN (N'P', N'PC'))
    DROP PROCEDURE [Sales].[Sale_Order_Delete];
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [Sales].[Sale_Order_Delete]
(
    @SaleOrderNumber INT,
    @DataPeriod      SMALLINT = 501
)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM [Sales].[SALE_ADVICE] WHERE SA_Dataperiod=@DataPeriod AND SA_NO=@SaleOrderNumber AND SA_PARTY IS NOT NULL)
    BEGIN SELECT Message = 'SALE ORDER not found.', Success = 'FALSE', Code = '404'; RETURN; END

    IF EXISTS (SELECT 1 FROM [Sales].[SA_QUOTA] WHERE Sq_Dataperiod=@DataPeriod AND SQ_NO=@SaleOrderNumber AND ISNULL(SQ_LIFT_QTY,0)>0)
    BEGIN SELECT Message = 'Lifting already done, Sale Order cannot be deleted.', Success = 'FALSE', Code = '409'; RETURN; END

    DECLARE @own BIT = CASE WHEN @@TRANCOUNT = 0 THEN 1 ELSE 0 END;
    BEGIN TRY
        IF @own = 1 BEGIN TRAN; ELSE SAVE TRAN SaleOrderDelete;
        DELETE FROM [Sales].[SA_QUOTA]   WHERE Sq_Dataperiod=@DataPeriod AND SQ_NO=@SaleOrderNumber;
        DELETE FROM [Sales].[SALE_ADVICE] WHERE SA_Dataperiod=@DataPeriod AND SA_NO=@SaleOrderNumber AND SA_PARTY IS NOT NULL;
        IF @own = 1 COMMIT TRAN;
        SELECT Message = 'SALE ORDER deleted successfully.', Success = 'TRUE', Code = '200';
    END TRY
    BEGIN CATCH
        IF XACT_STATE() = -1 ROLLBACK TRAN;
        ELSE IF @own = 1 AND @@TRANCOUNT > 0 ROLLBACK TRAN;
        ELSE IF @own = 0 ROLLBACK TRAN SaleOrderDelete;
        SELECT Message = ERROR_MESSAGE(), Success = 'FALSE', Code = '403';
    END CATCH
END
GO

CREATE PROCEDURE [Sales].[Sale_Order_Detail_Get]
(
    @SaleOrderNumber INT,
    @DataPeriod      SMALLINT = 501
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Sq_Dataperiod AS DataPeriod, SQ_NO AS SaleOrderNumber, SQ_SR_NO AS SerialNumber,
           SQ_PRODUCT AS ProductCode, SQ_GRADE AS ProductGradeCode, SQ_QTY AS Quantity,
           SQ_RATE AS Rate, Sq_Season AS Season
    FROM [Sales].[SA_QUOTA]
    WHERE Sq_Dataperiod=@DataPeriod AND SQ_NO=@SaleOrderNumber
    ORDER BY SQ_SR_NO;
END
GO

CREATE PROCEDURE [Sales].[Sale_Order_Get]
(
    @SaleOrderNumber INT,
    @DataPeriod      SMALLINT = 501
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT SA.SA_Dataperiod AS DataPeriod, SA.SA_NO AS SaleOrderNumber, SA.SA_PARTY AS PartyCode,
           SA.SA_DT_FR AS ValidFromDate, SA.SA_DT_TL AS ValidTillDate, SA.SA_TOTAL_QTY AS TotalQuantity,
           SA.SA_Reference_No AS ReferenceNumber, SA.SA_PARTY_ORDER_NO AS PartyOrderNumber,
           SA.SA_ORDER_DATE AS OrderDate, SA.SA_Closed AS IsClosed, SA.SA_Closed_Reason AS ClosedReason,
           SA.SA_Approved_By AS ApprovedBy, SA.SA_Approved_Date AS ApprovedDate
    FROM [Sales].[SALE_ADVICE] SA
    WHERE SA.SA_Dataperiod=@DataPeriod AND SA.SA_NO=@SaleOrderNumber AND SA.SA_PARTY IS NOT NULL;
END
GO

CREATE PROCEDURE [Sales].[Sale_Order_GetAll]
(
    @DataPeriod      SMALLINT  = 501,
    @PartyCode       INT       = NULL,
    @SaleOrderNumber INT       = NULL,
    @DateFrom        DATETIME  = NULL,
    @DateTill        DATETIME  = NULL,
    @IsClosed        BIT       = NULL
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT SA.SA_Dataperiod AS DataPeriod, SA.SA_NO AS SaleOrderNumber, SA.SA_PARTY AS PartyCode,
           SA.SA_DT_FR AS ValidFromDate, SA.SA_DT_TL AS ValidTillDate, SA.SA_TOTAL_QTY AS TotalQuantity,
           SA.SA_Reference_No AS ReferenceNumber, SA.SA_PARTY_ORDER_NO AS PartyOrderNumber,
           SA.SA_ORDER_DATE AS OrderDate, SA.SA_Closed AS IsClosed, SA.SA_Closed_Reason AS ClosedReason,
           SA.SA_Approved_By AS ApprovedBy, SA.SA_Approved_Date AS ApprovedDate
    FROM [Sales].[SALE_ADVICE] SA
    WHERE SA.SA_Dataperiod=@DataPeriod AND SA.SA_PARTY IS NOT NULL
      AND (@PartyCode IS NULL OR SA.SA_PARTY=@PartyCode)
      AND (@SaleOrderNumber IS NULL OR SA.SA_NO=@SaleOrderNumber)
      AND (@DateFrom IS NULL OR SA.SA_DT_FR>=@DateFrom)
      AND (@DateTill IS NULL OR SA.SA_DT_FR < DATEADD(DAY,1,@DateTill))
      AND (@IsClosed IS NULL OR SA.SA_Closed=@IsClosed)
    ORDER BY SA.SA_NO DESC;
END
GO

CREATE PROCEDURE [Sales].[Sale_Order_Insert]
(
    @SaleOrderNumber  INT,
    @PartyCode        INT,
    @ValidFromDate    DATETIME,
    @ValidTillDate    DATETIME,
    @ReferenceNumber  NVARCHAR(500) = NULL,
    @PartyOrderNumber NVARCHAR(25)  = NULL,
    @OrderDate        DATETIME      = NULL,
    @IsClosed         BIT           = NULL,
    @ClosedReason     NVARCHAR(500) = NULL,
    @ApprovedBy       NVARCHAR(3)   = NULL,
    @ApprovedDate     DATETIME      = NULL,
    @TotalQuantity    NUMERIC(18,1) = NULL,
    @DetailsJson      NVARCHAR(MAX),
    @DataPeriod       SMALLINT = 501
)
AS
BEGIN
    SET NOCOUNT ON; SET FMTONLY OFF; SET DATEFORMAT DMY;

    IF EXISTS (SELECT 1 FROM [Sales].[SALE_ADVICE] WHERE [SA_Dataperiod]=@DataPeriod AND [SA_NO]=@SaleOrderNumber)
    BEGIN SELECT Message='Sale Order No already exists for this period.', Success='FALSE', Code='409'; RETURN; END

    IF @ValidTillDate < @ValidFromDate
    BEGIN SELECT Message='Valid Till cannot be before Valid From.', Success='FALSE', Code='400'; RETURN; END

    IF ISJSON(@DetailsJson)=0 OR NOT EXISTS (SELECT 1 FROM OPENJSON(@DetailsJson))
    BEGIN SELECT Message='At least one valid detail is required.', Success='FALSE', Code='400'; RETURN; END

    DECLARE @own BIT = CASE WHEN @@TRANCOUNT=0 THEN 1 ELSE 0 END;
    BEGIN TRY
        IF @own=1 BEGIN TRAN; ELSE SAVE TRAN SaleAdviceInsert;
        INSERT INTO [Sales].[SALE_ADVICE] ([SA_Dataperiod],[SA_NO],[SA_AGENT],[SA_PARTY],[SA_DT_FR],[SA_DT_TL],[SA_TOTAL_QTY],
            [SA_Reference_No],[SA_PARTY_ORDER_NO],[SA_ORDER_DATE],[SA_Closed],[SA_Closed_Reason],[SA_Approved_By],[SA_Approved_Date])
        VALUES (@DataPeriod,@SaleOrderNumber,0,@PartyCode,@ValidFromDate,@ValidTillDate,@TotalQuantity,
                @ReferenceNumber,@PartyOrderNumber,@OrderDate,@IsClosed,@ClosedReason,@ApprovedBy,@ApprovedDate);
        INSERT INTO [Sales].[SA_QUOTA] ([Sq_Dataperiod],[SQ_NO],[SQ_SR_NO],[SQ_PRODUCT],[SQ_GRADE],[SQ_QTY],[SQ_RATE],[Sq_Season])
        SELECT @DataPeriod,@SaleOrderNumber,CAST(j.[key] AS TINYINT)+1,d.ProductCode,d.ProductGradeCode,d.Quantity,d.Rate,d.Season
        FROM OPENJSON(@DetailsJson) j CROSS APPLY OPENJSON(j.[value])
        WITH (ProductCode TINYINT '$.ProductCode', ProductGradeCode TINYINT '$.ProductGradeCode',
              Quantity NUMERIC(18,2) '$.Quantity', Rate NUMERIC(18,5) '$.Rate', Season NVARCHAR(10) '$.Season') d;
        IF @own=1 COMMIT TRAN;
        SELECT Message='SALE ORDER saved successfully.', Success='TRUE', Code='201';
    END TRY
    BEGIN CATCH
        IF XACT_STATE()=-1 ROLLBACK TRAN;
        ELSE IF @own=1 AND @@TRANCOUNT>0 ROLLBACK TRAN;
        ELSE IF @own=0 ROLLBACK TRAN SaleAdviceInsert;
        SELECT Message=ERROR_MESSAGE(), Success='FALSE', Code='403';
    END CATCH
END
GO

CREATE PROCEDURE [Sales].[Sale_Order_Update]
(
    @SaleOrderNumber  INT,
    @PartyCode        INT,
    @ValidFromDate    DATETIME,
    @ValidTillDate    DATETIME,
    @ReferenceNumber  NVARCHAR(500) = NULL,
    @PartyOrderNumber NVARCHAR(25)  = NULL,
    @OrderDate        DATETIME      = NULL,
    @IsClosed         BIT           = NULL,
    @ClosedReason     NVARCHAR(500) = NULL,
    @ApprovedBy       NVARCHAR(3)   = NULL,
    @ApprovedDate     DATETIME      = NULL,
    @TotalQuantity    NUMERIC(18,1) = NULL,
    @DetailsJson      NVARCHAR(MAX),
    @DataPeriod       SMALLINT = 501
)
AS
BEGIN
    SET NOCOUNT ON; SET FMTONLY OFF; SET DATEFORMAT DMY;

    IF NOT EXISTS (SELECT 1 FROM [Sales].[SALE_ADVICE] WHERE [SA_Dataperiod]=@DataPeriod AND [SA_NO]=@SaleOrderNumber AND [SA_PARTY] IS NOT NULL)
    BEGIN SELECT Message='SALE ORDER not found.', Success='FALSE', Code='404'; RETURN; END

    IF @ValidTillDate < @ValidFromDate
    BEGIN SELECT Message='Valid Till cannot be before Valid From.', Success='FALSE', Code='400'; RETURN; END

    IF ISJSON(@DetailsJson)=0 OR NOT EXISTS (SELECT 1 FROM OPENJSON(@DetailsJson))
    BEGIN SELECT Message='At least one valid detail is required.', Success='FALSE', Code='400'; RETURN; END

    DECLARE @New TABLE (SerialNumber TINYINT, ProductCode TINYINT, ProductGradeCode TINYINT,
                        Quantity NUMERIC(18,2), Rate NUMERIC(18,5), Season NVARCHAR(10), Rn INT);
    DECLARE @Old TABLE (ProductCode TINYINT, ProductGradeCode TINYINT, LiftQty NUMERIC(18,2), LiftRate NUMERIC(18,5), Rn INT);

    BEGIN TRY
        INSERT INTO @New SELECT CAST(j.[key] AS TINYINT)+1,d.ProductCode,d.ProductGradeCode,d.Quantity,d.Rate,d.Season,
            ROW_NUMBER() OVER (PARTITION BY d.ProductCode,d.ProductGradeCode ORDER BY CAST(j.[key] AS INT))
        FROM OPENJSON(@DetailsJson) j CROSS APPLY OPENJSON(j.[value])
        WITH (ProductCode TINYINT '$.ProductCode', ProductGradeCode TINYINT '$.ProductGradeCode',
              Quantity NUMERIC(18,2) '$.Quantity', Rate NUMERIC(18,5) '$.Rate', Season NVARCHAR(10) '$.Season') d;
        INSERT INTO @Old SELECT [SQ_PRODUCT],[SQ_GRADE],[SQ_LIFT_QTY],[SQ_LIFT_RATE],
            ROW_NUMBER() OVER (PARTITION BY [SQ_PRODUCT],[SQ_GRADE] ORDER BY [SQ_SR_NO])
        FROM [Sales].[SA_QUOTA] WHERE [Sq_Dataperiod]=@DataPeriod AND [SQ_NO]=@SaleOrderNumber;
    END TRY
    BEGIN CATCH SELECT Message=ERROR_MESSAGE(), Success='FALSE', Code='400'; RETURN; END CATCH

    IF EXISTS (SELECT 1 FROM @Old o WHERE ISNULL(o.LiftQty,0)>0
               AND NOT EXISTS (SELECT 1 FROM @New n WHERE n.ProductCode=o.ProductCode AND n.ProductGradeCode=o.ProductGradeCode AND n.Rn=o.Rn))
    BEGIN SELECT Message='A line with lifting already done cannot be removed or changed.', Success='FALSE', Code='409'; RETURN; END

    DECLARE @own BIT = CASE WHEN @@TRANCOUNT=0 THEN 1 ELSE 0 END;
    BEGIN TRY
        IF @own=1 BEGIN TRAN; ELSE SAVE TRAN SaleOrderUpdate;
        UPDATE [Sales].[SALE_ADVICE]
        SET [SA_PARTY]=@PartyCode,[SA_DT_FR]=@ValidFromDate,[SA_DT_TL]=@ValidTillDate,[SA_TOTAL_QTY]=@TotalQuantity,
            [SA_Reference_No]=@ReferenceNumber,[SA_PARTY_ORDER_NO]=@PartyOrderNumber,[SA_ORDER_DATE]=@OrderDate,
            [SA_Closed]=@IsClosed,[SA_Closed_Reason]=@ClosedReason,[SA_Approved_By]=@ApprovedBy,[SA_Approved_Date]=@ApprovedDate
        WHERE [SA_Dataperiod]=@DataPeriod AND [SA_NO]=@SaleOrderNumber AND [SA_PARTY] IS NOT NULL;
        DELETE FROM [Sales].[SA_QUOTA] WHERE [Sq_Dataperiod]=@DataPeriod AND [SQ_NO]=@SaleOrderNumber;
        INSERT INTO [Sales].[SA_QUOTA] ([Sq_Dataperiod],[SQ_NO],[SQ_SR_NO],[SQ_PRODUCT],[SQ_GRADE],[SQ_QTY],[SQ_RATE],[SQ_LIFT_QTY],[SQ_LIFT_RATE],[Sq_Season])
        SELECT @DataPeriod,@SaleOrderNumber,n.SerialNumber,n.ProductCode,n.ProductGradeCode,n.Quantity,n.Rate,o.LiftQty,o.LiftRate,n.Season
        FROM @New n LEFT JOIN @Old o ON o.ProductCode=n.ProductCode AND o.ProductGradeCode=n.ProductGradeCode AND o.Rn=n.Rn;
        IF @own=1 COMMIT TRAN;
        SELECT Message='SALE ORDER updated successfully.', Success='TRUE', Code='202';
    END TRY
    BEGIN CATCH
        IF XACT_STATE()=-1 ROLLBACK TRAN;
        ELSE IF @own=1 AND @@TRANCOUNT>0 ROLLBACK TRAN;
        ELSE IF @own=0 ROLLBACK TRAN SaleOrderUpdate;
        SELECT Message=ERROR_MESSAGE(), Success='FALSE', Code='403';
    END CATCH
END
GO

-- Sale Order permission
IF NOT EXISTS (SELECT 1 FROM [dbo].[Permissions] WHERE PermissionCode = 'MANAGE_SALES_SALE_ORDER')
BEGIN
    INSERT INTO [dbo].[Permissions] ([PermissionCode],[PermissionName],[MenuParentId],[Url],[Icon],[Module],[OrderIndex])
    VALUES ('MANAGE_SALES_SALE_ORDER','Sale Order Entry',21,'/sales/activities/sale-order/Index','bi-table','Sales',2);
    PRINT 'MANAGE_SALES_SALE_ORDER permission inserted';
END
ELSE
    PRINT 'MANAGE_SALES_SALE_ORDER permission already exists - skipped';
GO

-- ============================================================================
PRINT '=== Migration complete ==='
GO
