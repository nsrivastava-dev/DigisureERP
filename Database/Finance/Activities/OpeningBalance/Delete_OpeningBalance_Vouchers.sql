USE [DigisureERP]
GO
-- ==============================================================================
-- AUTHOR      : Raja
-- CREATE DATE : 18.Nov.2026
-- DESCRIPTION : Delete all Opening Entry vouchers (type 'OP') for DataPeriod 101
--               dated 18.06.2026, including all VOUCHER_DETAIL lines.
--               Resets VT_L_NUMBER to 0 so the next insert starts from OP/1.
--               Script is idempotent – safe to run even if already deleted.
-- ==============================================================================

BEGIN TRANSACTION;
BEGIN TRY

    -- Show what will be deleted (for audit trail in the PRINT output)
    DECLARE @Count INT;
    SELECT @Count = COUNT(*)
    FROM Finance.VOUCHER
    WHERE V_TYPE = 'OP' AND V_DATAPERIOD = 101 AND V_DATE = '2026-06-18';

    IF @Count = 0
    BEGIN
        PRINT 'No OP vouchers found for 18-Jun-2026 (DataPeriod 101). Nothing to delete.';
        COMMIT TRANSACTION;
        RETURN;
    END

    PRINT 'Deleting ' + CAST(@Count AS VARCHAR) + ' OP voucher(s) dated 18-Jun-2026...';

    -- Delete detail lines first (FK child)
    DELETE VD
    FROM Finance.VOUCHER_DETAIL VD
    INNER JOIN Finance.VOUCHER V
        ON  V.V_TYPE       = VD.VD_TYPE
        AND V.V_NUMBER     = VD.VD_NUMBER
        AND V.V_DATAPERIOD = VD.VD_DATAPERIOD
    WHERE V.V_TYPE       = 'OP'
      AND V.V_DATAPERIOD = 101
      AND V.V_DATE       = '2026-06-18';

    PRINT 'VOUCHER_DETAIL rows deleted: ' + CAST(@@ROWCOUNT AS VARCHAR);

    -- Delete voucher headers
    DELETE FROM Finance.VOUCHER
    WHERE V_TYPE       = 'OP'
      AND V_DATAPERIOD = 101
      AND V_DATE       = '2026-06-18';

    PRINT 'VOUCHER rows deleted: ' + CAST(@@ROWCOUNT AS VARCHAR);

    -- Reset counter so next insert produces OP/1
    UPDATE Finance.VOUCHER_TYPE
    SET VT_L_NUMBER = 0
    WHERE VT_CODE = 'OP'
      AND NOT EXISTS (SELECT 1 FROM Finance.VOUCHER WHERE V_TYPE = 'OP');

    PRINT 'VT_L_NUMBER reset to 0.';

    COMMIT TRANSACTION;
    PRINT '=== Deletion complete. ===';

END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'ERROR: ' + ERROR_MESSAGE();
    THROW;
END CATCH
GO
