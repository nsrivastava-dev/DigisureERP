USE [DigisureERP_Meerganj]
GO
/****** Object:  StoredProcedure [HRMS].[Overtime_Update]    Script Date: 01/12/2026 11:55:08 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[Overtime_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[Overtime_Update]
GO
/****** Object:  StoredProcedure [HRMS].[Overtime_Insert]    Script Date: 01/12/2026 11:55:08 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[Overtime_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[Overtime_Insert]
GO
/****** Object:  StoredProcedure [HRMS].[OVERTIME_IMPORT]    Script Date: 01/12/2026 11:55:08 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[OVERTIME_IMPORT]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[OVERTIME_IMPORT]
GO
/****** Object:  StoredProcedure [HRMS].[Overtime_GetNextNumber]    Script Date: 01/12/2026 11:55:08 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[Overtime_GetNextNumber]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[Overtime_GetNextNumber]
GO
/****** Object:  StoredProcedure [HRMS].[Overtime_GetById]    Script Date: 01/12/2026 11:55:08 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[Overtime_GetById]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[Overtime_GetById]
GO
/****** Object:  StoredProcedure [HRMS].[Overtime_GetAll]    Script Date: 01/12/2026 11:55:08 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[Overtime_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[Overtime_GetAll]
GO
/****** Object:  StoredProcedure [HRMS].[Overtime_EmployeeLookup]    Script Date: 01/12/2026 11:55:08 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[Overtime_EmployeeLookup]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[Overtime_EmployeeLookup]
GO
/****** Object:  StoredProcedure [HRMS].[Overtime_Delete]    Script Date: 01/12/2026 11:55:08 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[Overtime_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[Overtime_Delete]
GO
/****** Object:  StoredProcedure [HRMS].[Overtime_ApproverLookup]    Script Date: 01/12/2026 11:55:08 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[HRMS].[Overtime_ApproverLookup]') AND type in (N'P', N'PC'))
DROP PROCEDURE [HRMS].[Overtime_ApproverLookup]
GO
/****** Object:  StoredProcedure [HRMS].[Overtime_ApproverLookup]    Script Date: 01/12/2026 11:55:08 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [HRMS].[Overtime_ApproverLookup]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT E_CODE AS id,
           LTRIM(RTRIM(CONCAT(E_FIRST_NAME, ' ', E_MIDDLE_NAME, ' ', E_LAST_NAME))) AS name
    FROM HRMS.EMPLOYEE
    ORDER BY E_CODE;
END
GO
/****** Object:  StoredProcedure [HRMS].[Overtime_Delete]    Script Date: 01/12/2026 11:55:08 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [HRMS].[Overtime_Delete]
    @OtNumber INT,
    @DataPeriod INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DECLARE @CurrentDataPeriod INT;
        SELECT @CurrentDataPeriod = HRMS FROM dbo.FinancialYear
        WHERE FinancialYearID = @DataPeriod OR HRMS = @DataPeriod;

        DELETE FROM HRMS.OVERTIME
        WHERE OT_NUMBER = @OtNumber AND OT_DATAPERIOD = @CurrentDataPeriod;

        IF @@ROWCOUNT = 0
            SELECT '404' AS Code, CAST(0 AS BIT) AS Success, 'Overtime not found.' AS Message;
        ELSE
            SELECT '200' AS Code, CAST(1 AS BIT) AS Success, 'Overtime deleted successfully.' AS Message;
    END TRY
    BEGIN CATCH
        SELECT '999' AS Code, CAST(0 AS BIT) AS Success, ERROR_MESSAGE() AS Message;
    END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[Overtime_EmployeeLookup]    Script Date: 01/12/2026 11:55:08 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [HRMS].[Overtime_EmployeeLookup]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT E_CODE AS id, LTRIM(RTRIM(ISNULL(e_name, ''))) AS name
    FROM HRMS.EMPLOYEE
    WHERE E_OVER_TIME = 1
    ORDER BY E_CODE;
END
GO
/****** Object:  StoredProcedure [HRMS].[Overtime_GetAll]    Script Date: 01/12/2026 11:55:08 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [HRMS].[Overtime_GetAll]
    @DataPeriod INT =401
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CurrentDataPeriod INT;
    SELECT @CurrentDataPeriod = HRMS FROM dbo.FinancialYear
    WHERE FinancialYearID = @DataPeriod OR HRMS = @DataPeriod;

    SELECT OT_NUMBER AS OtNumber, OT_EMPLOYEE AS OtEmployee, OT_START_DATE AS OtStartDate,
           OT_END_DATE AS OtEndDate, OT_DURATION AS OtDuration, OT_APPROVER AS OtApprover,
           OT_CANCEL AS OtCancel, OT_TYPE AS OtType, OT_SlipNo AS OtSlipNo
    FROM HRMS.OVERTIME
    WHERE OT_DATAPERIOD = @CurrentDataPeriod
    ORDER BY OT_NUMBER DESC;
END
GO
/****** Object:  StoredProcedure [HRMS].[Overtime_GetById]    Script Date: 01/12/2026 11:55:08 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [HRMS].[Overtime_GetById]
    @OtNumber INT,
    @DataPeriod INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CurrentDataPeriod INT;
    SELECT @CurrentDataPeriod = HRMS FROM dbo.FinancialYear
    WHERE FinancialYearID = @DataPeriod OR HRMS = @DataPeriod;

    SELECT OT_NUMBER AS OtNumber, OT_EMPLOYEE AS OtEmployee, OT_START_DATE AS OtStartDate,
           OT_END_DATE AS OtEndDate, OT_DURATION AS OtDuration, OT_APPROVER AS OtApprover,
           OT_CANCEL AS OtCancel, OT_TYPE AS OtType, OT_SlipNo AS OtSlipNo
    FROM HRMS.OVERTIME
    WHERE OT_NUMBER = @OtNumber AND OT_DATAPERIOD = @CurrentDataPeriod;
END
GO
/****** Object:  StoredProcedure [HRMS].[Overtime_GetNextNumber]    Script Date: 01/12/2026 11:55:08 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [HRMS].[Overtime_GetNextNumber]
    @DataPeriod INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CurrentDataPeriod INT;
    SELECT @CurrentDataPeriod = HRMS FROM dbo.FinancialYear
    WHERE FinancialYearID = @DataPeriod OR HRMS = @DataPeriod;

    SELECT ISNULL(MAX(OT_NUMBER), 0) + 1 AS NextNumber FROM HRMS.OVERTIME;
END
GO
/****** Object:  StoredProcedure [HRMS].[OVERTIME_IMPORT]    Script Date: 01/12/2026 11:55:08 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Nitesh Srivastava
-- Create date: 30.11.2026
-- Description: Excel Import Overtime Entries
-- =============================================
CREATE   PROCEDURE [HRMS].[OVERTIME_IMPORT]
(
    @OvertimeData [HRMS].[OVERTIME_IMPORT_TYPE] READONLY,
    @OT_DATAPERIOD INT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @InsertedCount INT = 0;
    DECLARE @NextOTNumber INT;
	DECLARE @HRMSDataPeriod INT;
    BEGIN TRY
       
	 SELECT @HRMSDataPeriod = HRMS FROM FinancialYear WHERE FinancialYearID = @OT_DATAPERIOD

     SELECT @NextOTNumber = ISNULL(MAX(OT_NUMBER), 0) + 1
        FROM [HRMS].[OVERTIME] WITH (UPDLOCK, HOLDLOCK);

        ;WITH PreparedData AS
        (
            SELECT
                OT_EMPLOYEE,

                DATEADD
                (
                    SECOND,
                    DATEDIFF(SECOND, CAST('00:00:00' AS TIME), OT_START_TIME),
                    CAST(OT_START_DATE AS DATETIME)
                ) AS StartDateTime,

                DATEADD
                (
                    SECOND,
                    DATEDIFF(SECOND, CAST('00:00:00' AS TIME), OT_END_TIME),
                    CAST(OT_END_DATE AS DATETIME)
                ) AS EndDateTime,

                OT_APPROVER,
                OT_TYPE
            FROM @OvertimeData
        ),
        NumberedData AS
        (
            SELECT
                ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS RowNo,
                *
            FROM PreparedData
        )
        INSERT INTO [HRMS].[OVERTIME]
        (
            OT_NUMBER,
            OT_EMPLOYEE,
            OT_START_DATE,
            OT_DURATION,
            OT_APPROVER,
            OT_CANCEL,
            OT_PAY_FLAG,
            OT_TYPE,
            OT_END_DATE,
            OT_DATAPERIOD
        )
        SELECT
            @NextOTNumber + RowNo - 1,
            OT_EMPLOYEE,
            StartDateTime,
            DATEDIFF(MINUTE, StartDateTime, EndDateTime),
            OT_APPROVER,
            0,
            0,
            OT_TYPE,
            EndDateTime,
            @HRMSDataPeriod
        FROM NumberedData
        WHERE EndDateTime > StartDateTime;

        SET @InsertedCount = @@ROWCOUNT;

        SELECT IsSuccess		= CAST(1 AS BIT),
               InsertedCount	= @InsertedCount,
			   Message			= 'Overtime imported successfully.';

    END TRY
    BEGIN CATCH

		SELECT IsSuccess		= CAST(0 AS BIT),
               InsertedCount	= 0,
			   Message			= ERROR_MESSAGE();

    END CATCH
END;

GO
/****** Object:  StoredProcedure [HRMS].[Overtime_Insert]    Script Date: 01/12/2026 11:55:08 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [HRMS].[Overtime_Insert]
    @OtNumber INT = 0,
    @DataPeriod INT,
    @OtEmployee NVARCHAR(6),
    @OtStartDate DATETIME,
    @OtEndDate DATETIME = NULL,
    @OtDuration NUMERIC(18,0) = NULL,
    @OtApprover NVARCHAR(6) = NULL,
    @OtCancel BIT = NULL,
    @OtType INT = NULL,
    @OtSlipNo INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @CurrentDataPeriod INT;
        SELECT @CurrentDataPeriod = HRMS FROM dbo.FinancialYear
        WHERE FinancialYearID = @DataPeriod OR HRMS = @DataPeriod;

        IF @CurrentDataPeriod IS NULL
            THROW 50001, 'Invalid financial year / DataPeriod.', 1;

        IF ISNULL(@OtNumber, 0) = 0
           OR EXISTS (SELECT 1 FROM HRMS.OVERTIME WITH (UPDLOCK, HOLDLOCK) WHERE OT_NUMBER = @OtNumber)
        BEGIN
            SELECT @OtNumber = ISNULL(MAX(OT_NUMBER), 0) + 1
            FROM HRMS.OVERTIME WITH (UPDLOCK, HOLDLOCK);
        END

        INSERT INTO HRMS.OVERTIME
            (OT_NUMBER, OT_DATAPERIOD, OT_EMPLOYEE, OT_START_DATE, OT_END_DATE, OT_DURATION, OT_APPROVER, OT_CANCEL, OT_TYPE, OT_SlipNo)
        VALUES
            (@OtNumber, @CurrentDataPeriod, @OtEmployee, @OtStartDate, @OtEndDate, @OtDuration, @OtApprover, ISNULL(@OtCancel, 0), @OtType, @OtSlipNo);

        COMMIT TRAN;

        SELECT '200' AS Code, CAST(1 AS BIT) AS Success,
               'Overtime saved successfully. Number: ' + CAST(@OtNumber AS VARCHAR(10)) AS Message;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        SELECT '999' AS Code, CAST(0 AS BIT) AS Success, ERROR_MESSAGE() AS Message;
    END CATCH
END
GO
/****** Object:  StoredProcedure [HRMS].[Overtime_Update]    Script Date: 01/12/2026 11:55:08 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [HRMS].[Overtime_Update]
    @OtNumber INT,
    @DataPeriod INT,
    @OtEmployee NVARCHAR(6),
    @OtStartDate DATETIME,
    @OtEndDate DATETIME = NULL,
    @OtDuration NUMERIC(18,0) = NULL,
    @OtApprover NVARCHAR(6) = NULL,
    @OtCancel BIT = NULL,
    @OtType INT = NULL,
    @OtSlipNo INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DECLARE @CurrentDataPeriod INT;
        SELECT @CurrentDataPeriod = HRMS FROM dbo.FinancialYear
        WHERE FinancialYearID = @DataPeriod OR HRMS = @DataPeriod;

        UPDATE HRMS.OVERTIME
        SET OT_EMPLOYEE = @OtEmployee,
            OT_START_DATE = @OtStartDate,
            OT_END_DATE = @OtEndDate,
            OT_DURATION = @OtDuration,
            OT_APPROVER = @OtApprover,
            OT_CANCEL = ISNULL(@OtCancel, 0),
            OT_TYPE = @OtType,
            OT_SlipNo = ISNULL(@OtSlipNo, OT_SlipNo)
        WHERE OT_NUMBER = @OtNumber AND OT_DATAPERIOD = @CurrentDataPeriod;

        IF @@ROWCOUNT = 0
            SELECT '404' AS Code, CAST(0 AS BIT) AS Success, 'Overtime not found.' AS Message;
        ELSE
            SELECT '200' AS Code, CAST(1 AS BIT) AS Success, 'Overtime updated successfully.' AS Message;
    END TRY
    BEGIN CATCH
        SELECT '999' AS Code, CAST(0 AS BIT) AS Success, ERROR_MESSAGE() AS Message;
    END CATCH
END
GO
