-- ==============================================================================
-- AUTHOR      : Raja
-- CREATE DATE : 29.Oct.2026
-- DESCRIPTION : Seed Finance.BSPL_HEADS with Schedule III (Companies Act 2013)
--               structure for Balance Sheet Face, P&L Face, and Notes to Accounts.
--               Safe to re-run: uses MERGE (insert or update by BS_CODE).
--
-- BS_NATURE values:
--   0 = Section header / computed row (no direct amount)
--   1 = Asset (Dr-side; positive amount = Dr net)
--   2 = Equity (Cr-side; positive amount = Cr net)
--   3 = Liability (Cr-side; positive amount = Cr net)
--   4 = P&L Income (Cr-side)
--   5 = P&L Expense (Dr-side)
-- ==============================================================================
USE [DigisureERP]
GO

;WITH Source AS (
    SELECT * FROM (VALUES
        (1000, N'ASSETS', 0, 10, NULL, NULL, 0, 0, 0, 0),
        (1100, N'I.  Non-current Assets', 1, 20, NULL, 1000, 0, 0, 0, 0),
        (1110, N'(a) Property, Plant and Equipment', 1, 30, N'1', 1100, 1, 0, 1, 0),
        (1120, N'(b) Capital Work-in-Progress', 1, 40, N'2', 1100, 1, 0, 1, 0),
        (1130, N'(c) Other Intangible Assets', 1, 50, N'3', 1100, 1, 0, 1, 0),
        (1140, N'(d) Financial Assets', 1, 60, NULL, 1100, 0, 0, 0, 1),
        (1141, N'    (i) Investments', 1, 70, N'4', 1140, 1, 0, 1, 0),
        (1142, N'    (ii) Loans', 1, 80, N'5', 1140, 1, 0, 1, 0),
        (1143, N'    (iii) Bank Balances other than (ii) above', 1, 90, N'6', 1140, 1, 0, 1, 0),
        (1144, N'    (iv) Others', 1, 100, N'7', 1140, 1, 0, 1, 0),
        (1150, N'(e) Deferred Tax Asset (Net)', 1, 110, N'8', 1100, 1, 0, 1, 0),
        (1160, N'(f) Other Non-current Assets', 1, 120, N'9', 1100, 1, 0, 1, 0),
        (1200, N'II.  Current Assets', 1, 130, NULL, 1000, 0, 0, 0, 0),
        (1210, N'(a) Inventories', 1, 140, N'10', 1200, 1, 0, 1, 0),
        (1220, N'(b) Biological Assets', 1, 150, N'11', 1200, 1, 0, 1, 0),
        (1230, N'(b) Assets Held for Disposal', 1, 160, N'12', 1200, 1, 0, 1, 0),
        (1240, N'(D) Financial Assets', 1, 170, NULL, 1200, 0, 0, 0, 1),
        (1241, N'    (i) Trade Receivables', 1, 180, N'13', 1240, 1, 0, 1, 0),
        (1242, N'    (ii) Cash and Cash Equivalents', 1, 190, N'14', 1240, 1, 0, 1, 0),
        (1243, N'    (iii) Bank Balances other than (ii) above', 1, 200, N'15', 1240, 1, 0, 1, 0),
        (1244, N'    (iv) Others', 1, 210, N'16', 1240, 1, 0, 1, 0),
        (1250, N'(d) Other Current Assets', 1, 220, N'17', 1200, 1, 0, 1, 0),
        (1260, N'(c) Current Tax Assets (Net)', 1, 230, N'18', 1200, 1, 0, 1, 0),
        (1300, N'III.  Fictitious Assets', 1, 240, NULL, 1000, 0, 0, 0, 0),
        (1310, N'Pre-Operative Expenses (Distillery)', 1, 250, N'19', 1300, 1, 0, 1, 0),
        (2000, N'EQUITY AND LIABILITIES', 0, 260, NULL, NULL, 0, 0, 0, 0),
        (2100, N'I.  Equity', 2, 270, NULL, 2000, 0, 0, 0, 0),
        (2110, N'(a) Paid-up Share Capital', 2, 280, N'20', 2100, 1, 0, 1, 0),
        (2120, N'(b) Other Equity', 2, 290, N'21', 2100, 1, 0, 1, 0),
        (2200, N'II.  Non-current Liabilities', 3, 300, NULL, 2000, 0, 0, 0, 0),
        (2210, N'(a) Financial Liabilities', 3, 310, NULL, 2200, 0, 0, 0, 1),
        (2211, N'    (i) Borrowings', 3, 320, N'22', 2210, 1, 0, 1, 0),
        (2212, N'    (ia) Lease Liabilities', 3, 330, N'23', 2210, 1, 0, 1, 0),
        (2213, N'    (ii) Trade Payables', 3, 340, NULL, 2210, 0, 0, 0, 1),
        (2214, N'         (A) MSME', 3, 350, N'24', 2213, 1, 0, 1, 0),
        (2215, N'    (iii) Other Financial Liabilities', 3, 360, N'25', 2210, 1, 0, 1, 0),
        (2220, N'(b) Other Non-current Liabilities', 3, 370, N'26', 2200, 1, 0, 1, 0),
        (2230, N'(c) Provisions', 3, 380, N'27', 2200, 1, 0, 1, 0),
        (2240, N'(d) Deferred Tax Liabilities (Net)', 3, 390, N'28', 2200, 1, 0, 1, 0),
        (2300, N'III.  Current Liabilities', 3, 400, NULL, 2000, 0, 0, 0, 0),
        (2310, N'(a) Financial Liabilities', 3, 410, NULL, 2300, 0, 0, 0, 1),
        (2311, N'    (i) Borrowings', 3, 420, N'29', 2310, 1, 0, 1, 0),
        (2312, N'    (ia) Lease Liabilities', 3, 430, N'30', 2310, 1, 0, 1, 0),
        (2313, N'    (ii) Trade Payables', 3, 440, NULL, 2310, 0, 0, 0, 1),
        (2314, N'         (a) MSME', 3, 450, N'31', 2313, 1, 0, 1, 0),
        (2315, N'         (b) Others', 3, 460, N'31', 2313, 1, 0, 0, 0),
        (2316, N'    (iii) Other Financial Liabilities', 3, 470, N'32', 2310, 1, 0, 1, 0),
        (2320, N'(b) Other Current Liabilities', 3, 480, N'33', 2300, 1, 0, 1, 0),
        (2330, N'(c) Provisions', 3, 490, N'34', 2300, 1, 0, 1, 0),
        (2340, N'(d) Current Tax Liabilities (Net)', 3, 500, N'35', 2300, 1, 0, 1, 0),
        (2350, N'(e) Others - DBOL Liabilities', 3, 510, N'36', 2300, 1, 0, 1, 0),
        (3000, N'STATEMENT OF PROFIT AND LOSS', 0, 520, NULL, NULL, 0, 0, 0, 0),
        (3100, N'I.  Income', 4, 530, NULL, 3000, 0, 0, 0, 0),
        (3110, N'Revenue from Operations', 4, 540, N'37', 3100, 1, 0, 1, 0),
        (3120, N'Other Income', 4, 550, N'38', 3100, 1, 0, 1, 0),
        (3200, N'II.  Expenses', 5, 560, NULL, 3000, 0, 0, 0, 0),
        (3210, N'Cost of Materials Consumed', 5, 570, N'39', 3200, 1, 0, 1, 0),
        (3220, N'Purchase of Goods for Resale', 5, 580, N'40', 3200, 1, 0, 1, 0),
        (3230, N'Changes in Inventories of FG, Stock-in-Trade and WIP', 5, 590, N'41', 3200, 1, 0, 1, 0),
        (3240, N'Employee Benefits Expenses', 5, 600, N'42', 3200, 1, 0, 1, 0),
        (3250, N'Depreciation and Amortization Expenses', 5, 610, N'43', 3200, 1, 0, 1, 0),
        (3260, N'Finance Costs', 5, 620, N'44', 3200, 1, 0, 1, 0),
        (3270, N'Other Expenses', 5, 630, N'45', 3200, 1, 0, 1, 0),
        (3280, N'Pre-operative and Trial Run Expenses Capitalised', 5, 640, N'46', 3200, 1, 0, 1, 0),
        (3300, N'III.  Profit / (Loss)', 0, 650, NULL, 3000, 0, 0, 0, 0),
        (3310, N'Profit/(Loss) before Exceptional Items and Tax', 0, 660, NULL, 3300, 0, 0, 0, 0),
        (3320, N'Exceptional Items', 0, 670, NULL, 3300, 1, 0, 0, 0),
        (3330, N'Profit/(Loss) before Tax', 0, 680, NULL, 3300, 0, 0, 0, 0),
        (3340, N'Tax Expense', 0, 690, NULL, 3300, 0, 0, 0, 1),
        (3341, N'    Current Tax', 0, 700, NULL, 3340, 1, 0, 0, 0),
        (3342, N'    Deferred Tax', 0, 710, NULL, 3340, 1, 0, 0, 0),
        (3350, N'Profit/(Loss) for the Period', 0, 720, NULL, 3300, 0, 0, 0, 0),
        (3400, N'IV.  Other Comprehensive Income', 0, 730, NULL, 3000, 0, 0, 0, 0),
        (3410, N'(A) Items that will not be reclassified to P&L', 0, 740, NULL, 3400, 0, 0, 0, 0),
        (3420, N'(B) Items that will be reclassified to P&L', 0, 750, NULL, 3400, 0, 0, 0, 0),
        (3430, N'Total Comprehensive Income for the Period', 0, 760, NULL, 3400, 0, 0, 0, 0),
        (3440, N'Add: Deferred Expenses', 0, 770, NULL, 3400, 0, 0, 0, 0),
        (3450, N'Total Comprehensive Income (Net)', 0, 780, NULL, 3400, 0, 0, 0, 0)
    ) AS v (BS_CODE, BS_NAME, BS_NATURE, BS_PRINT_ORDER, BS_PRINT_NUMBER, BS_PARENT_CODE, BS_MAIN, BS_ADD, BS_SCHEDULE, BS_VERTICAL)
)
MERGE Finance.BSPL_HEADS AS target
USING Source AS source ON target.BS_CODE = source.BS_CODE
WHEN MATCHED THEN
    UPDATE SET
        BS_NAME         = source.BS_NAME,
        BS_NATURE       = source.BS_NATURE,
        BS_PRINT_ORDER  = source.BS_PRINT_ORDER,
        BS_PRINT_NUMBER = source.BS_PRINT_NUMBER,
        BS_PARENT_CODE  = source.BS_PARENT_CODE,
        BS_MAIN         = source.BS_MAIN,
        BS_ADD          = source.BS_ADD,
        BS_SCHEDULE     = source.BS_SCHEDULE,
        BS_VERTICAL     = source.BS_VERTICAL
WHEN NOT MATCHED THEN
    INSERT (BS_CODE, BS_NAME, BS_NATURE, BS_PRINT_ORDER, BS_PRINT_NUMBER, BS_PARENT_CODE, BS_MAIN, BS_ADD, BS_SCHEDULE, BS_VERTICAL)
    VALUES (source.BS_CODE, source.BS_NAME, source.BS_NATURE, source.BS_PRINT_ORDER, source.BS_PRINT_NUMBER, source.BS_PARENT_CODE, source.BS_MAIN, source.BS_ADD, source.BS_SCHEDULE, source.BS_VERTICAL);
GO

-- Total rows seeded: 78
-- BS Face items (BS_MAIN=1, Notes 1-19 Assets, 20-36 Equity&Liabilities): run BalanceSheet_GetFace SP
-- PL Face items (BS_MAIN=1, Notes 37-46):                                  run ProfitLoss_GetFace SP
-- Notes to Accounts: link Finance.TrialGroups.BsplHeadCode to leaf BS_CODEs above
SELECT 'Done: ' + CAST(@@ROWCOUNT AS NVARCHAR) + ' rows merged into Finance.BSPL_HEADS';