-- ============================================================================
-- Finance.Accounts_GetInvalidLedger
-- Returns all Finance.ACCOUNTS rows where A_LEDGER is not NULL but the
-- referenced Finance.LEDGER row does not exist — most commonly happens when
-- A_LEDGER is set to a stale / test value like 'Z' that was never created
-- as a proper ledger.  These accounts fall through both paths in the Trial
-- Balance SP and are silently excluded from all reports.
-- ============================================================================
CREATE OR ALTER PROCEDURE [Finance].[Accounts_GetInvalidLedger]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        A.A_CODE   AS ACode,
        A.A_NAME   AS AName,
        A.A_LEDGER AS ALedger
    FROM Finance.ACCOUNTS A
    WHERE A.A_LEDGER IS NOT NULL
      AND NOT EXISTS (
            SELECT 1
            FROM Finance.LEDGER L
            WHERE L.L_CODE = A.A_LEDGER
          )
    ORDER BY A.A_CODE;
END
GO
