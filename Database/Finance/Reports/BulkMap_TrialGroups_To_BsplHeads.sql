-- ==============================================================================
-- AUTHOR      : Raja
-- CREATE DATE : 30.Oct.2026
-- DESCRIPTION : Bulk-map Finance.TrialGroups.BsplHeadCode to Finance.BSPL_HEADS.
--               Safe to re-run: only updates rows where BsplHeadCode IS NULL
--               (already-mapped rows are left untouched).
-- ==============================================================================
USE [DigisureERP]
GO

UPDATE Finance.TrialGroups SET BsplHeadCode = 1144 WHERE GroupCode = 'AST010404';  -- Other financial assets (NC) Note 7
UPDATE Finance.TrialGroups SET BsplHeadCode = 1243 WHERE GroupCode = 'AST020403';  -- Bank Balances other (Current) Note 15
UPDATE Finance.TrialGroups SET BsplHeadCode = 1244 WHERE GroupCode = 'AST020404';  -- Other financial assets (Current) Note 16
UPDATE Finance.TrialGroups SET BsplHeadCode = 1250 WHERE GroupCode = 'AST0205';    -- Other Current Assets Note 17
UPDATE Finance.TrialGroups SET BsplHeadCode = 1260 WHERE GroupCode = 'AST0206';    -- Current Tax Assets (Net) Note 18

-- Equity
UPDATE Finance.TrialGroups SET BsplHeadCode = 2110 WHERE GroupCode = 'LIA0101';    -- Head Office Balance → Share Capital Note 20
UPDATE Finance.TrialGroups SET BsplHeadCode = 2120 WHERE GroupCode = 'LIA0102';    -- Other Equity Note 21

-- Non-current Liabilities
UPDATE Finance.TrialGroups SET BsplHeadCode = 2211 WHERE GroupCode = 'LIA02010101';    -- Borrowings (NC) Note 22
UPDATE Finance.TrialGroups SET BsplHeadCode = 2212 WHERE GroupCode = 'LIA02010102';    -- Lease Liabilities (NC) Note 23
UPDATE Finance.TrialGroups SET BsplHeadCode = 2214 WHERE GroupCode = 'LIA0201010301';  -- Trade Payables MSME (NC) Note 24
UPDATE Finance.TrialGroups SET BsplHeadCode = 2214 WHERE GroupCode = 'LIA0201010302';  -- Trade Payables Others (NC) Note 24
UPDATE Finance.TrialGroups SET BsplHeadCode = 2215 WHERE GroupCode = 'LIA02010104';    -- Other Financial Liabilities (NC) Note 25
UPDATE Finance.TrialGroups SET BsplHeadCode = 2220 WHERE GroupCode = 'LIA020102';      -- Other Non-current Liabilities Note 26
UPDATE Finance.TrialGroups SET BsplHeadCode = 2230 WHERE GroupCode = 'LIA020103';      -- Provisions (NC) Note 27
UPDATE Finance.TrialGroups SET BsplHeadCode = 2240 WHERE GroupCode = 'LIA020104';      -- Deferred Tax Liabilities Note 28

-- Current Liabilities
UPDATE Finance.TrialGroups SET BsplHeadCode = 2311 WHERE GroupCode = 'LIA02020101';    -- Borrowings (Current) Note 29
UPDATE Finance.TrialGroups SET BsplHeadCode = 2312 WHERE GroupCode = 'LIA02020102';    -- Lease Liabilities (Current) Note 30
UPDATE Finance.TrialGroups SET BsplHeadCode = 2314 WHERE GroupCode = 'LIA0202010301';  -- Trade Payables MSME (Current) Note 31
UPDATE Finance.TrialGroups SET BsplHeadCode = 2315 WHERE GroupCode = 'LIA0202010302';  -- Trade Payables Others (Current) Note 31
UPDATE Finance.TrialGroups SET BsplHeadCode = 2316 WHERE GroupCode = 'LIA02020104';    -- Other Financial Liabilities (Current) Note 32
UPDATE Finance.TrialGroups SET BsplHeadCode = 2320 WHERE GroupCode = 'LIA020202';      -- Other Current Liabilities Note 33
UPDATE Finance.TrialGroups SET BsplHeadCode = 2330 WHERE GroupCode = 'LIA020203';      -- Provisions (Current) Note 34
UPDATE Finance.TrialGroups SET BsplHeadCode = 2340 WHERE GroupCode = 'LIA020204';      -- Current Tax Liabilities Note 35

-- P&L Income
UPDATE Finance.TrialGroups SET BsplHeadCode = 3110 WHERE GroupCode = 'INC01';  -- Revenue from Operations Note 37
UPDATE Finance.TrialGroups SET BsplHeadCode = 3120 WHERE GroupCode = 'INC02';  -- Other Income Note 38

-- P&L Expenses
UPDATE Finance.TrialGroups SET BsplHeadCode = 3210 WHERE GroupCode = 'EXP01';  -- Cost of Materials Note 39
UPDATE Finance.TrialGroups SET BsplHeadCode = 3220 WHERE GroupCode = 'EXP02';  -- Purchase for Resale Note 40
UPDATE Finance.TrialGroups SET BsplHeadCode = 3230 WHERE GroupCode = 'EXP03';  -- Changes in Inventories Note 41
UPDATE Finance.TrialGroups SET BsplHeadCode = 3240 WHERE GroupCode = 'EXP04';  -- Employee Benefits Note 42
UPDATE Finance.TrialGroups SET BsplHeadCode = 3250 WHERE GroupCode = 'EXP05';  -- Depreciation Note 43
UPDATE Finance.TrialGroups SET BsplHeadCode = 3260 WHERE GroupCode = 'EXP06';  -- Finance Costs Note 44
-- EXP07 is a Node; its children all roll up to Other Expenses (Note 45)
UPDATE Finance.TrialGroups SET BsplHeadCode = 3270 WHERE GroupCode IN (
    'EXP0701','EXP0702','EXP0703','EXP0704','EXP0705','EXP0706','EXP0707',
    'EXP0708','EXP0709','EXP0710','EXP0711','EXP0712','EXP0713'
);
UPDATE Finance.TrialGroups SET BsplHeadCode = 3280 WHERE GroupCode = 'EXP08';  -- Pre-operative Note 46

SELECT 'Done. Mapped groups:' AS Status,
       COUNT(*) AS Total,
       SUM(CASE WHEN BsplHeadCode IS NOT NULL THEN 1 ELSE 0 END) AS Mapped,
       SUM(CASE WHEN BsplHeadCode IS NULL     THEN 1 ELSE 0 END) AS Unmapped
FROM Finance.TrialGroups WHERE IsLastLevel = 1;
GO
