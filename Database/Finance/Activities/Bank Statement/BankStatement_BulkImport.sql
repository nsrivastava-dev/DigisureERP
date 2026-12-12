USE [DigisureERP_Dev]
GO

-- ======================================================================
-- AUTHOR       : Raja
-- CREATE DATE  : 27 Oct 2026
-- DESCRIPTION  : TVP type + bulk import SP for Excel import feature.
--                Deletes existing rows for the bank+date range, then
--                inserts all rows assigning BS_SR_NO via ROW_NUMBER().
-- ======================================================================

-- Step 1: TVP type
IF TYPE_ID(N'Finance.BankStatementImportType') IS NOT NULL
    DROP TYPE [Finance].[BankStatementImportType];
GO

CREATE TYPE [Finance].[BankStatementImportType] AS TABLE
(
      [BS_DATE]        DATETIME      NOT NULL
    , [BS_AMOUNT]      NUMERIC(18,2) NOT NULL
    , [BS_DB_CR]       BIT           NOT NULL
    , [BS_CHQ_NO]      NVARCHAR(16)  NULL
    , [BS_DESCRIPTION] NVARCHAR(80)  NULL
    , [BS_VALUE_DT]    DATETIME      NULL
);
GO

-- Step 2: SP
CREATE OR ALTER PROCEDURE [Finance].[BankStatement_BulkImport]
(
      @BsBank    INT
    , @FromDate  DATETIME
    , @ToDate    DATETIME
    , @Rows      [Finance].[BankStatementImportType] READONLY
)
AS
BEGIN
    SET NOCOUNT ON;
    SET DATEFORMAT DMY;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM Finance.BANK WHERE B_CODE = @BsBank)
        BEGIN
            SELECT Message = 'Selected Bank does not exist.', Success = 'FALSE', Code = '404';
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM @Rows)
        BEGIN
            SELECT Message = 'No rows to import.', Success = 'FALSE', Code = '400';
            RETURN;
        END

        BEGIN TRANSACTION;

        -- Delete existing rows for this bank within the date range
        DELETE FROM Finance.BANK_STATEMENT
        WHERE  BS_BANK = @BsBank
          AND  BS_DATE BETWEEN @FromDate AND @ToDate;

        -- Insert rows; assign BS_SR_NO as ROW_NUMBER() per date
        INSERT INTO Finance.BANK_STATEMENT
        (
              BS_BANK, BS_DATE, BS_SR_NO
            , BS_AMOUNT, BS_DB_CR, BS_CHQ_NO
            , bs_description, bs_Value_Dt
        )
        SELECT
              @BsBank
            , BS_DATE
            , BS_SR_NO = ROW_NUMBER() OVER (PARTITION BY BS_DATE ORDER BY (SELECT NULL))
            , BS_AMOUNT
            , BS_DB_CR
            , BS_CHQ_NO
            , BS_DESCRIPTION
            , BS_VALUE_DT
        FROM @Rows;

        COMMIT TRANSACTION;

        SELECT
              Message = CAST(@@ROWCOUNT AS NVARCHAR(20)) + ' row(s) imported successfully.'
            , Success = 'TRUE'
            , Code    = '200';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '500';
    END CATCH
END
GO
