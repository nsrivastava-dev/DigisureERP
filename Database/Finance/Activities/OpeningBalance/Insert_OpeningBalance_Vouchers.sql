USE [DigisureERP]
GO
-- ==============================================================================
-- AUTHOR      : Raja
-- CREATE DATE : 14.Nov.2026
-- DESCRIPTION : Opening Balance Vouchers for Forever Global Enterprises Limited
--               Three vouchers dated 18 June 2026 using type 'OP'.
--               DataPeriod = 101 (Finance period for FY 2026-2027)
--               VD_DB_CR  : 0 = Debit, 1 = Credit
-- ==============================================================================

-- ── Step 1: Create VOUCHER_TYPE 'OP' (idempotent) ────────────────────────────
IF NOT EXISTS (SELECT 1 FROM Finance.VOUCHER_TYPE WHERE VT_CODE = 'OP')
BEGIN
    INSERT INTO Finance.VOUCHER_TYPE (VT_CODE, VT_NAME, VT_L_NUMBER, VT_NATURE, VT_MONTHLY_NUMBER, VT_DATEWISE_NUMBER)
    VALUES ('OP', 'Opening Entry', 0, NULL, 0, 0);
    PRINT 'VOUCHER_TYPE OP created.';
END
ELSE
    PRINT 'VOUCHER_TYPE OP already exists – skipping insert.';

-- ── Step 2: Guard – abort if any OP voucher already exists for this period ───
IF EXISTS (
    SELECT 1 FROM Finance.VOUCHER
    WHERE V_TYPE = 'OP' AND V_DATAPERIOD = 101 AND V_DATE = '2026-06-18'
)
BEGIN
    PRINT 'ERROR: Opening Balance vouchers for 18-Jun-2026 already exist. Script aborted.';
    RETURN;
END

-- ── Step 3: Validate all account codes exist ──────────────────────────────────
DECLARE @MissingCode NVARCHAR(10);
SELECT TOP 1 @MissingCode = Code
FROM (VALUES
      ('ZAL00'), ('ZABW0'), ('ZAB00'), ('ZAP00'), ('ZATB0'), ('ZAT00'), ('ZLH00')   -- V1
    , ('ZABG0'), ('ZAST0'), ('ZASL0'), ('ZAE00'), ('ZAR00'), ('ZACD0'), ('ZAPB0')   -- V2 Dr
    , ('ZARF0'), ('ZABS0'), ('ZAMS0'), ('ZASS0')                                    -- V2 Dr
    , ('ZLT00'), ('ZLEB0'), ('ZLG00'), ('ZLEW0'), ('ZLA00'), ('ZLR00')             -- V2 Cr
    , ('ZASI0'), ('ZLS00')                                                          -- V3
) AS T(Code)
WHERE NOT EXISTS (SELECT 1 FROM Finance.ACCOUNTS WHERE A_CODE = T.Code);

IF @MissingCode IS NOT NULL
BEGIN
    PRINT 'ERROR: Account code not found: ' + @MissingCode + '. Script aborted.';
    RETURN;
END
PRINT 'All account codes validated.';

-- ── Step 4: Post all three vouchers inside a single transaction ───────────────
DECLARE @DataPeriod  SMALLINT = 101;
DECLARE @Date        DATE     = '2026-06-18';
DECLARE @Entry       NVARCHAR(3) = 'SA';

BEGIN TRANSACTION;
BEGIN TRY

    -- =========================================================================
    -- VOUCHER 1 : Fixed Assets → Head Office
    -- Dr: Land, Boundary Wall, Building, Plant & Machinery, Borewell, Tree
    -- Cr: Head Office
    -- =========================================================================
    DECLARE @V1 INT;
    UPDATE Finance.VOUCHER_TYPE WITH (UPDLOCK, ROWLOCK)
    SET VT_L_NUMBER = VT_L_NUMBER + 1 WHERE VT_CODE = 'OP';
    SELECT @V1 = VT_L_NUMBER FROM Finance.VOUCHER_TYPE WHERE VT_CODE = 'OP';

    INSERT INTO Finance.VOUCHER (V_DATAPERIOD, V_TYPE, V_NUMBER, V_DATE, V_TRANSACTION, V_ENTRY, V_NARRATION)
    VALUES (@DataPeriod, 'OP', @V1, @Date, 30, @Entry,
            'Opening Balance – Fixed Assets (Land, Building, Plant & Machinery, Borewell, Tree, Boundary Wall)');

    INSERT INTO Finance.VOUCHER_DETAIL
        (VD_DATAPERIOD, VD_TYPE, VD_NUMBER, VD_SR_NO, VD_AC_CODE, VD_AMOUNT, VD_DB_CR, VD_QTY)
    VALUES
      -- Debits
      (@DataPeriod, 'OP', @V1,  1, 'ZAL00', 2413600000.00, 0, NULL)   -- Land
    , (@DataPeriod, 'OP', @V1,  2, 'ZABW0',   12800000.00, 0, NULL)   -- Boundary Wall
    , (@DataPeriod, 'OP', @V1,  3, 'ZAB00',  233300000.00, 0, NULL)   -- Building
    , (@DataPeriod, 'OP', @V1,  4, 'ZAP00',  388800000.00, 0, NULL)   -- Plant & Machinery
    , (@DataPeriod, 'OP', @V1,  5, 'ZATB0',     100000.00, 0, NULL)   -- Borewell
    , (@DataPeriod, 'OP', @V1,  6, 'ZAT00',   1400000.00, 0, NULL)   -- Tree
      -- Credit
    , (@DataPeriod, 'OP', @V1,  7, 'ZLH00', 3050000000.00, 1, NULL);  -- Head Office

    PRINT 'Voucher 1 (OP/' + CAST(@V1 AS VARCHAR) + ') posted.';

    -- =========================================================================
    -- VOUCHER 2 : Current Assets / Sundry Liabilities
    -- Dr: Bagasse, Scraps, Employee Benefit, Repair, Cane Dev., Power Banked,
    --     Recoverable from Farmers, Bagasse Stock, Molasses Stock, Scrap Stock
    -- Cr: Turbine Liability, Employee Benefit Liabilities, Gratuity & Leave,
    --     Employee Welfare, Advance from Buyer, Store Inventory R/off
    --     (balancing debit to Head Office for the difference)
    -- =========================================================================
    DECLARE @V2 INT;
    UPDATE Finance.VOUCHER_TYPE WITH (UPDLOCK, ROWLOCK)
    SET VT_L_NUMBER = VT_L_NUMBER + 1 WHERE VT_CODE = 'OP';
    SELECT @V2 = VT_L_NUMBER FROM Finance.VOUCHER_TYPE WHERE VT_CODE = 'OP';

    INSERT INTO Finance.VOUCHER (V_DATAPERIOD, V_TYPE, V_NUMBER, V_DATE, V_TRANSACTION, V_ENTRY, V_NARRATION)
    VALUES (@DataPeriod, 'OP', @V2, @Date, 30, @Entry,
            'Opening Balance – Current Assets and Sundry Liabilities');

    INSERT INTO Finance.VOUCHER_DETAIL
        (VD_DATAPERIOD, VD_TYPE, VD_NUMBER, VD_SR_NO, VD_AC_CODE, VD_AMOUNT, VD_DB_CR, VD_QTY)
    VALUES
      -- Debits
      (@DataPeriod, 'OP', @V2,  1, 'ZABG0',   9250000.00, 0, NULL)   -- Bagasse
    , (@DataPeriod, 'OP', @V2,  2, 'ZAST0',   5200000.00, 0, NULL)   -- Scrap Value of Turbine
    , (@DataPeriod, 'OP', @V2,  3, 'ZASL0',   2399000.00, 0, NULL)   -- Scrap Value of Transformer & Other
    , (@DataPeriod, 'OP', @V2,  4, 'ZAE00',   5011000.00, 0, NULL)   -- Employee Benefit 10 Days
    , (@DataPeriod, 'OP', @V2,  5, 'ZAR00',   4647000.00, 0, NULL)   -- Repair from April till date
    , (@DataPeriod, 'OP', @V2,  6, 'ZACD0',   8713000.00, 0, NULL)   -- Cane Development from April to till date
    , (@DataPeriod, 'OP', @V2,  7, 'ZAPB0',   3712000.00, 0, NULL)   -- Power Banked 8.67 Lakhs Unit @ 4.28
    , (@DataPeriod, 'OP', @V2,  8, 'ZARF0',   4280000.00, 0, NULL)   -- Recoverable from Farmers
    , (@DataPeriod, 'OP', @V2,  9, 'ZABS0',  16555927.50, 0, NULL)   -- Bagasse Stock
    , (@DataPeriod, 'OP', @V2, 10, 'ZAMS0',  97302801.00, 0, NULL)   -- Molasses Stock
    , (@DataPeriod, 'OP', @V2, 11, 'ZASS0',  10571000.00, 0, NULL)   -- Scrap Stock
      -- Credits
    , (@DataPeriod, 'OP', @V2, 12, 'ZLT00',  70298000.00, 1, NULL)   -- Turbine Liability
    , (@DataPeriod, 'OP', @V2, 13, 'ZLEB0',  34822000.00, 1, NULL)   -- Employee Benefit Liabilities
    , (@DataPeriod, 'OP', @V2, 14, 'ZLG00',  59629886.00, 1, NULL)   -- Gratuity & Leave Liability
    , (@DataPeriod, 'OP', @V2, 15, 'ZLEW0',    321680.00, 1, NULL)   -- Employee Welfare A/c Balances
    , (@DataPeriod, 'OP', @V2, 16, 'ZLA00',   2568534.00, 1, NULL)   -- Advance from Buyer
    , (@DataPeriod, 'OP', @V2, 17, 'ZLR00',      1628.50, 1, NULL);  -- Store Inventory R/off

    PRINT 'Voucher 2 (OP/' + CAST(@V2 AS VARCHAR) + ') posted.';

    -- =========================================================================
    -- VOUCHER 3 : Store Inventory
    -- Dr: Store Inventory
    -- Cr: Store Inventory Liability
    -- =========================================================================
    DECLARE @V3 INT;
    UPDATE Finance.VOUCHER_TYPE WITH (UPDLOCK, ROWLOCK)
    SET VT_L_NUMBER = VT_L_NUMBER + 1 WHERE VT_CODE = 'OP';
    SELECT @V3 = VT_L_NUMBER FROM Finance.VOUCHER_TYPE WHERE VT_CODE = 'OP';

    INSERT INTO Finance.VOUCHER (V_DATAPERIOD, V_TYPE, V_NUMBER, V_DATE, V_TRANSACTION, V_ENTRY, V_NARRATION)
    VALUES (@DataPeriod, 'OP', @V3, @Date, 30, @Entry,
            'Opening Balance – Store Inventory');

    INSERT INTO Finance.VOUCHER_DETAIL
        (VD_DATAPERIOD, VD_TYPE, VD_NUMBER, VD_SR_NO, VD_AC_CODE, VD_AMOUNT, VD_DB_CR, VD_QTY)
    VALUES
      (@DataPeriod, 'OP', @V3, 1, 'ZASI0', 22351244.60, 0, NULL)   -- Dr Store Inventory
    , (@DataPeriod, 'OP', @V3, 2, 'ZLS00', 22351244.60, 1, NULL);  -- Cr Store Inventory Liability

    PRINT 'Voucher 3 (OP/' + CAST(@V3 AS VARCHAR) + ') posted.';

    COMMIT TRANSACTION;
    PRINT '=== All 3 Opening Balance Vouchers posted successfully. ===';

END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'ERROR: ' + ERROR_MESSAGE();
    THROW;
END CATCH
GO
