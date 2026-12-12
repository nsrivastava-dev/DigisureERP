USE [DigisureERP]
GO
-- ==============================================================================
-- AUTHOR      : Raja
-- CREATE DATE : 18.Nov.2026
-- DESCRIPTION : Consolidated Opening Balance – Single Voucher (replaces OP/1,2,3)
--               Client requested one voucher in place of the deleted OP/1-3.
--               Voucher Date : 18.06.2026
--               DataPeriod   : 101 (FY 2026-2027)
--               VD_DB_CR     : 0 = Debit, 1 = Credit
--               Total        : Dr 3,147,342,555.00 = Cr 3,147,342,555.00
-- ==============================================================================

-- ── Step 1: Ensure VOUCHER_TYPE 'OP' exists ───────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM Finance.VOUCHER_TYPE WHERE VT_CODE = 'OP')
BEGIN
    INSERT INTO Finance.VOUCHER_TYPE (VT_CODE, VT_NAME, VT_L_NUMBER, VT_NATURE, VT_MONTHLY_NUMBER, VT_DATEWISE_NUMBER)
    VALUES ('OP', 'Opening Entry', 0, NULL, 0, 0);
    PRINT 'VOUCHER_TYPE OP created.';
END
ELSE
    PRINT 'VOUCHER_TYPE OP exists.';

-- ── Step 2: Guard – abort if any OP voucher already exists for this date ─────
IF EXISTS (
    SELECT 1 FROM Finance.VOUCHER
    WHERE V_TYPE = 'OP' AND V_DATAPERIOD = 101 AND V_DATE = '2026-06-18'
)
BEGIN
    PRINT 'ERROR: An OP voucher for 18-Jun-2026 already exists. Script aborted.';
    RETURN;
END

-- ── Step 3: Validate all account codes ───────────────────────────────────────
DECLARE @MissingCode NVARCHAR(10);
SELECT TOP 1 @MissingCode = Code
FROM (VALUES
    -- Debits
      ('ZLEB0'), ('ZD003'), ('ZD004'), ('ZD002'), ('ZD006')
    , ('ZD001'), ('ZD005'), ('ZD007'), ('ZLEW0'), ('ZLA00')
    , ('ZLHO0')
    -- Credits
    , ('ZAL00'), ('ZABW0'), ('ZAB00'), ('ZAP00'), ('ZATB0')
    , ('ZAT00'), ('ZLR00'), ('ZABS0'), ('ZAMS0'), ('ZASS0')
    , ('ZASI0'), ('ZABG0'), ('ZAST0'), ('ZASC0'), ('ZAPB0')
    , ('ZARF0'), ('SB003')
) AS T(Code)
WHERE NOT EXISTS (SELECT 1 FROM Finance.ACCOUNTS WHERE A_CODE = T.Code);

IF @MissingCode IS NOT NULL
BEGIN
    PRINT 'ERROR: Account code not found: ' + @MissingCode + '. Script aborted.';
    RETURN;
END
PRINT 'All account codes validated.';

-- ── Step 4: Reset VT_L_NUMBER to 0 if no OP vouchers remain ──────────────────
-- (safe reset after the previously deleted OP/1-3)
IF NOT EXISTS (SELECT 1 FROM Finance.VOUCHER WHERE V_TYPE = 'OP')
BEGIN
    UPDATE Finance.VOUCHER_TYPE SET VT_L_NUMBER = 0 WHERE VT_CODE = 'OP';
    PRINT 'VT_L_NUMBER reset to 0 (no existing OP vouchers found).';
END

-- ── Step 5: Post single consolidated voucher ─────────────────────────────────
DECLARE @DataPeriod  SMALLINT    = 101;
DECLARE @Date        DATE        = '2026-06-18';
DECLARE @Entry       NVARCHAR(3) = 'SA';

BEGIN TRANSACTION;
BEGIN TRY

    DECLARE @VNum INT;
    UPDATE Finance.VOUCHER_TYPE WITH (UPDLOCK, ROWLOCK)
    SET VT_L_NUMBER = VT_L_NUMBER + 1 WHERE VT_CODE = 'OP';
    SELECT @VNum = VT_L_NUMBER FROM Finance.VOUCHER_TYPE WHERE VT_CODE = 'OP';

    INSERT INTO Finance.VOUCHER (V_DATAPERIOD, V_TYPE, V_NUMBER, V_DATE, V_TRANSACTION, V_ENTRY, V_NARRATION)
    VALUES (@DataPeriod, 'OP', @VNum, @Date, 30, @Entry,
            'Opening Balance Entry – 18.06.2026 (Consolidated Single Voucher)');

    INSERT INTO Finance.VOUCHER_DETAIL
        (VD_DATAPERIOD, VD_TYPE, VD_NUMBER, VD_SR_NO, VD_AC_CODE, VD_AMOUNT, VD_DB_CR, VD_QTY)
    VALUES
    -- ── Debits ────────────────────────────────────────────────────────────────
      (@DataPeriod, 'OP', @VNum,  1, 'ZLEB0',   18958285.00, 0, NULL)  -- DBOL Employees Benefits Liabilities
    , (@DataPeriod, 'OP', @VNum,  2, 'ZD003',    7654515.00, 0, NULL)  -- DBOL Provision for Retaining
    , (@DataPeriod, 'OP', @VNum,  3, 'ZD004',    8209200.00, 0, NULL)  -- DBOL Provision for Bonus
    , (@DataPeriod, 'OP', @VNum,  4, 'ZD002',    4808543.00, 0, NULL)  -- DBOL Gratuity
    , (@DataPeriod, 'OP', @VNum,  5, 'ZD006',     154081.00, 0, NULL)  -- DBOL Provision for Leave Current
    , (@DataPeriod, 'OP', @VNum,  6, 'ZD001',   52213437.00, 0, NULL)  -- DBOL Gratuity Non Current
    , (@DataPeriod, 'OP', @VNum,  7, 'ZD005',    2453814.00, 0, NULL)  -- DBOL Provision for Leave Non Current
    , (@DataPeriod, 'OP', @VNum,  8, 'ZD007',      84186.00, 0, NULL)  -- DBOL Club
    , (@DataPeriod, 'OP', @VNum,  9, 'ZLEW0',     237494.00, 0, NULL)  -- DBOL HELP FOR EMPLOYEE
    , (@DataPeriod, 'OP', @VNum, 10, 'ZLA00',    2000000.00, 0, NULL)  -- N.A. Steel
    , (@DataPeriod, 'OP', @VNum, 11, 'ZLA00',     569000.00, 0, NULL)  -- Maharaja Enterprises
    , (@DataPeriod, 'OP', @VNum, 12, 'ZLHO0', 3050000000.00, 0, NULL)  -- Payment to DBOL
    -- ── Credits ───────────────────────────────────────────────────────────────
    , (@DataPeriod, 'OP', @VNum, 13, 'ZAL00', 2413576000.00, 1, NULL)  -- Land Value
    , (@DataPeriod, 'OP', @VNum, 14, 'ZABW0',   12840600.00, 1, NULL)  -- Boundary Wall
    , (@DataPeriod, 'OP', @VNum, 15, 'ZAB00',  233338000.00, 1, NULL)  -- Building
    , (@DataPeriod, 'OP', @VNum, 16, 'ZAP00',  180730000.00, 1, NULL)  -- Plant & Machinery
    , (@DataPeriod, 'OP', @VNum, 17, 'ZAP00',   81173089.66, 1, NULL)  -- Plant & Machinery (Extra Adjustment)
    , (@DataPeriod, 'OP', @VNum, 18, 'ZATB0',     120000.00, 1, NULL)  -- Borewell
    , (@DataPeriod, 'OP', @VNum, 19, 'ZAT00',    1377500.00, 1, NULL)  -- Trees
    , (@DataPeriod, 'OP', @VNum, 20, 'ZLR00',      30900.00, 1, NULL)  -- R/off
    , (@DataPeriod, 'OP', @VNum, 21, 'ZABS0',   36627669.34, 1, NULL)  -- Bagasse Stock
    , (@DataPeriod, 'OP', @VNum, 22, 'ZAMS0',   97302000.00, 1, NULL)  -- Molasses Stock
    , (@DataPeriod, 'OP', @VNum, 23, 'ZASS0',   13627276.00, 1, NULL)  -- Scrap Stock
    , (@DataPeriod, 'OP', @VNum, 24, 'ZASI0',   24800000.00, 1, NULL)  -- Store Stock Received
    , (@DataPeriod, 'OP', @VNum, 25, 'ZABG0',    9250000.00, 1, NULL)  -- Bagasse 25000 Qtls
    , (@DataPeriod, 'OP', @VNum, 26, 'ZAST0',    5200000.00, 1, NULL)  -- Scrap Value of Turbine
    , (@DataPeriod, 'OP', @VNum, 27, 'ZASC0',    2399000.00, 1, NULL)  -- Scrap Value of Transformer & Other Related Items
    , (@DataPeriod, 'OP', @VNum, 28, 'ZAPB0',    3712000.00, 1, NULL)  -- Power Banked 8.67 Lakhs Units @ 4.28
    , (@DataPeriod, 'OP', @VNum, 29, 'ZARF0',    4280000.00, 1, NULL)  -- Recoverable from Farmers
    , (@DataPeriod, 'OP', @VNum, 30, 'SB003',   26958520.00, 1, NULL); -- DBOL Due as Per Final Hisaab

    COMMIT TRANSACTION;
    PRINT '=== Opening Balance voucher OP/' + CAST(@VNum AS VARCHAR) + ' posted successfully. ===';
    PRINT '    Dr Total = 3,147,342,555.00';
    PRINT '    Cr Total = 3,147,342,555.00';

END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'ERROR: ' + ERROR_MESSAGE();
    THROW;
END CATCH
GO
