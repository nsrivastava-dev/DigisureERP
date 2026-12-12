-- ============================================================================
-- Finance.Accounts_FixInvalidLedger
-- Sets A_LEDGER = NULL for every Finance.ACCOUNTS row whose A_LEDGER value
-- references a non-existent Finance.LEDGER row.  After this fix the accounts
-- appear directly in the GL Trial Balance (Path 1 of AcctLedgerMap CTE).
-- Returns: AffectedRows INT, Success BIT, Message NVARCHAR(500)
-- ============================================================================
CREATE OR ALTER PROCEDURE [Finance].[Accounts_FixInvalidLedger]
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @AffectedRows INT = 0;

    BEGIN TRY
        UPDATE Finance.ACCOUNTS
        SET A_LEDGER = NULL
        WHERE A_LEDGER IS NOT NULL
          AND NOT EXISTS (
                SELECT 1
                FROM Finance.LEDGER L
                WHERE L.L_CODE = Finance.ACCOUNTS.A_LEDGER
              );

        SET @AffectedRows = @@ROWCOUNT;

        SELECT
            @AffectedRows      AS AffectedRows,
            CAST(1 AS BIT)     AS Success,
            CAST('Fixed ' + CAST(@AffectedRows AS NVARCHAR(10)) + ' account(s) successfully.' AS NVARCHAR(500)) AS Message;
    END TRY
    BEGIN CATCH
        SELECT
            0                                                        AS AffectedRows,
            CAST(0 AS BIT)                                           AS Success,
            CAST(ERROR_MESSAGE() AS NVARCHAR(500))                   AS Message;
    END CATCH
END
GO
