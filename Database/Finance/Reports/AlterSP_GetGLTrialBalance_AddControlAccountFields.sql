-- ============================================================================
-- ALTER Finance.usp_GetGLTrialBalance
-- Adds IsControlAccount, LedgerCode, LedgerName to the output so the UI
-- can distinguish control accounts from regular GL accounts and render the
-- Sub-Ledger drill-down link.
-- ============================================================================
ALTER PROCEDURE [Finance].[usp_GetGLTrialBalance]
    @FromDate DATE = '2026-04-01',
    @ToDate DATE = '2026-09-18',
    @ShowZeroBalances BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. Map each source account to its Target GL Account
    ;WITH AcctLedgerMap AS (
        SELECT A.A_CODE AS SourceAcCode, A.A_CODE AS TargetGLCode
        FROM Finance.ACCOUNTS A
        WHERE A.A_LEDGER IS NULL
        UNION ALL
        SELECT SubA.A_CODE AS SourceAcCode, L.L_AC_CODE AS TargetGLCode
        FROM Finance.ACCOUNTS SubA
        INNER JOIN Finance.LEDGER L ON L.L_CODE = SubA.A_LEDGER
        WHERE L.L_AC_CODE IS NOT NULL
    ),
    -- 2. Aggregate raw balances per Target GL Account
    RawAccountBalances AS (
        SELECT
            M.TargetGLCode AS A_CODE,
            SUM(CASE WHEN A.A_DB_CR = 0 OR A.A_DB_CR IS NULL THEN ISNULL(A.A_OP_BAL, 0) ELSE 0 END) AS InitDr,
            SUM(CASE WHEN A.A_DB_CR = 1 THEN ISNULL(A.A_OP_BAL, 0) ELSE 0 END) AS InitCr,
            SUM(CASE WHEN V.V_DATE < @FromDate AND (VD.VD_DB_CR = 0 OR VD.VD_DB_CR IS NULL) THEN ISNULL(VD.VD_AMOUNT, 0) ELSE 0 END) AS PreDr,
            SUM(CASE WHEN V.V_DATE < @FromDate AND VD.VD_DB_CR = 1 THEN ISNULL(VD.VD_AMOUNT, 0) ELSE 0 END) AS PreCr,
            SUM(CASE WHEN V.V_DATE >= @FromDate AND V.V_DATE <= @ToDate AND (VD.VD_DB_CR = 0 OR VD.VD_DB_CR IS NULL) THEN ISNULL(VD.VD_AMOUNT, 0) ELSE 0 END) AS TxDr,
            SUM(CASE WHEN V.V_DATE >= @FromDate AND V.V_DATE <= @ToDate AND VD.VD_DB_CR = 1 THEN ISNULL(VD.VD_AMOUNT, 0) ELSE 0 END) AS TxCr
        FROM AcctLedgerMap M
        INNER JOIN Finance.ACCOUNTS A ON A.A_CODE = M.SourceAcCode
        LEFT JOIN Finance.VOUCHER_DETAIL VD ON VD.VD_AC_CODE = M.SourceAcCode
        LEFT JOIN Finance.VOUCHER V ON V.V_TYPE = VD.VD_TYPE AND V.V_NUMBER = VD.VD_NUMBER AND V.V_DATAPERIOD = VD.VD_DATAPERIOD
        GROUP BY M.TargetGLCode
    ),
    -- 3. Calculate Net Opening and Net Closing per GL Account
    AccountCalculated AS (
        SELECT
            rab.A_CODE,
            A.A_NAME,
            ISNULL(A.A_GroupCode, 'UNASSIGNED') AS A_GroupCode,
            (rab.InitDr - rab.InitCr + rab.PreDr - rab.PreCr) AS NetOpening,
            rab.TxDr,
            rab.TxCr,
            ((rab.InitDr - rab.InitCr + rab.PreDr - rab.PreCr) + rab.TxDr - rab.TxCr) AS NetClosing
        FROM RawAccountBalances rab
        INNER JOIN Finance.ACCOUNTS A ON A.A_CODE = rab.A_CODE
    ),
    -- NEW: Identify control accounts (GL accounts that are the control account of a ledger)
    ControlAccounts AS (
        SELECT L.L_AC_CODE AS ControlCode, L.L_CODE AS LedgerCode, L.L_NAME AS LedgerName
        FROM Finance.LEDGER L
        WHERE L.L_AC_CODE IS NOT NULL
    ),
    -- 4. Final Account Nodes (now includes IsControlAccount / LedgerCode / LedgerName)
    AccountNodes AS (
        SELECT
            ac.A_CODE AS Id,
            ac.A_GroupCode AS ParentId,
            ac.A_CODE AS Code,
            ac.A_NAME AS Name,
            CASE WHEN ac.NetOpening >= 0 THEN ac.NetOpening ELSE 0 END AS OpeningDr,
            CASE WHEN ac.NetOpening < 0 THEN ABS(ac.NetOpening) ELSE 0 END AS OpeningCr,
            ac.TxDr,
            ac.TxCr,
            CASE WHEN ac.NetClosing >= 0 THEN ac.NetClosing ELSE 0 END AS ClosingDr,
            CASE WHEN ac.NetClosing < 0 THEN ABS(ac.NetClosing) ELSE 0 END AS ClosingCr,
            CAST(0 AS BIT) AS IsGroup,
            ac.A_GroupCode,
            1 AS AccountCount,
            CAST(CASE WHEN ca.ControlCode IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS IsControlAccount,
            ca.LedgerCode,
            ca.LedgerName
        FROM AccountCalculated ac
        LEFT JOIN ControlAccounts ca ON ca.ControlCode = ac.A_CODE
    ),
    -- 5. Build Group Hierarchy paths for recursive aggregation
    GroupTree AS (
        SELECT GroupCode AS AncestorCode, GroupCode AS DescendantCode
        FROM Finance.TrialGroups
        UNION ALL
        SELECT gt.AncestorCode, tg.GroupCode AS DescendantCode
        FROM GroupTree gt
        JOIN Finance.TrialGroups tg ON tg.ParentGroupCode = gt.DescendantCode
    ),
    -- 6. Rolled-up balances for Standard Groups
    GroupBalances AS (
        SELECT
            gt.AncestorCode AS GroupCode,
            SUM(an.OpeningDr) AS OpeningDr,
            SUM(an.OpeningCr) AS OpeningCr,
            SUM(an.TxDr) AS TxDr,
            SUM(an.TxCr) AS TxCr,
            SUM(an.ClosingDr) AS ClosingDr,
            SUM(an.ClosingCr) AS ClosingCr,
            COUNT(an.Id) AS AccountCount
        FROM GroupTree gt
        LEFT JOIN AccountNodes an ON an.A_GroupCode = gt.DescendantCode
        GROUP BY gt.AncestorCode
    ),
    -- 7. Unassigned Group summary
    UnassignedBalance AS (
        SELECT
            'UNASSIGNED' AS GroupCode,
            ISNULL(SUM(OpeningDr), 0) AS OpeningDr,
            ISNULL(SUM(OpeningCr), 0) AS OpeningCr,
            ISNULL(SUM(TxDr), 0) AS TxDr,
            ISNULL(SUM(TxCr), 0) AS TxCr,
            ISNULL(SUM(ClosingDr), 0) AS ClosingDr,
            ISNULL(SUM(ClosingCr), 0) AS ClosingCr,
            COUNT(Id) AS AccountCount
        FROM AccountNodes
        WHERE A_GroupCode = 'UNASSIGNED'
    ),
    -- 8. Group Nodes (IsControlAccount/LedgerCode/LedgerName are NULL for groups)
    GroupNodes AS (
        SELECT
            tg.GroupCode AS Id,
            tg.ParentGroupCode AS ParentId,
            tg.GroupCode AS Code,
            tg.GroupName AS Name,
            CAST(tg.GroupLevel AS INT) AS [Level],
            CAST(1 AS BIT) AS IsGroup,
            tg.StatementType,
            tg.DisplayOrder,
            ISNULL(gb.OpeningDr, 0) AS OpeningDr,
            ISNULL(gb.OpeningCr, 0) AS OpeningCr,
            ISNULL(gb.TxDr, 0) AS TxDr,
            ISNULL(gb.TxCr, 0) AS TxCr,
            ISNULL(gb.ClosingDr, 0) AS ClosingDr,
            ISNULL(gb.ClosingCr, 0) AS ClosingCr,
            ISNULL(gb.AccountCount, 0) AS AccountCount,
            CAST(0 AS BIT) AS IsControlAccount,
            CAST(NULL AS NVARCHAR(20)) AS LedgerCode,
            CAST(NULL AS NVARCHAR(100)) AS LedgerName
        FROM Finance.TrialGroups tg
        LEFT JOIN GroupBalances gb ON gb.GroupCode = tg.GroupCode
        UNION ALL
        SELECT
            'UNASSIGNED' AS Id,
            NULL AS ParentId,
            'UNASSIGNED' AS Code,
            'Unassigned GL Accounts' AS Name,
            1 AS [Level],
            CAST(1 AS BIT) AS IsGroup,
            'NA' AS StatementType,
            9999 AS DisplayOrder,
            ub.OpeningDr,
            ub.OpeningCr,
            ub.TxDr,
            ub.TxCr,
            ub.ClosingDr,
            ub.ClosingCr,
            ub.AccountCount,
            CAST(0 AS BIT) AS IsControlAccount,
            CAST(NULL AS NVARCHAR(20)) AS LedgerCode,
            CAST(NULL AS NVARCHAR(100)) AS LedgerName
        FROM UnassignedBalance ub
        WHERE ub.AccountCount > 0
    ),
    -- 9. Combined Nodes (Groups + Accounts)
    AllNodes AS (
        SELECT
            gn.Id, gn.ParentId, gn.Code, gn.Name,
            gn.[Level], gn.IsGroup, gn.StatementType, gn.DisplayOrder,
            gn.OpeningDr, gn.OpeningCr, gn.TxDr, gn.TxCr,
            gn.ClosingDr, gn.ClosingCr, gn.AccountCount,
            gn.IsControlAccount, gn.LedgerCode, gn.LedgerName,
            gn.DisplayOrder AS SortKey1,
            CAST(gn.Code AS NVARCHAR(50)) AS SortKey2
        FROM GroupNodes gn
        UNION ALL
        SELECT
            an.Id, an.ParentId, an.Code, an.Name,
            CAST(ISNULL(tg.GroupLevel, 1) + 1 AS INT) AS [Level],
            an.IsGroup,
            ISNULL(tg.StatementType, 'NA') AS StatementType,
            ISNULL(tg.DisplayOrder, 9999) AS DisplayOrder,
            an.OpeningDr, an.OpeningCr, an.TxDr, an.TxCr,
            an.ClosingDr, an.ClosingCr, an.AccountCount,
            an.IsControlAccount, an.LedgerCode, an.LedgerName,
            ISNULL(tg.DisplayOrder, 9999) AS SortKey1,
            CAST(an.Code AS NVARCHAR(50)) AS SortKey2
        FROM AccountNodes an
        LEFT JOIN Finance.TrialGroups tg ON tg.GroupCode = an.A_GroupCode
    )
    SELECT
        Id, ParentId, Code, Name, [Level], IsGroup,
        StatementType, DisplayOrder,
        OpeningDr, OpeningCr, TxDr, TxCr, ClosingDr, ClosingCr,
        AccountCount,
        IsControlAccount, LedgerCode, LedgerName
    FROM AllNodes
    WHERE (@ShowZeroBalances = 1
           OR OpeningDr <> 0 OR OpeningCr <> 0
           OR TxDr <> 0 OR TxCr <> 0
           OR ClosingDr <> 0 OR ClosingCr <> 0)
    ORDER BY SortKey1, IsGroup DESC, SortKey2;
END
GO
