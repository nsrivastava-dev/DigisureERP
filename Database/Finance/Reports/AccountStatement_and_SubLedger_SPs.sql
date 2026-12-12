-- ============================================================================
-- Finance.usp_GetAccountStatement
-- Returns: (1) summary row, (2) transaction rows with running balance
-- Schema: Finance.VOUCHER_DETAIL (VD_AC_CODE, VD_DB_CR BIT 0=Dr/1=Cr, VD_AMOUNT)
--         Finance.VOUCHER        (V_TYPE, V_NUMBER, V_DATAPERIOD, V_DATE)
--         Finance.ACCOUNTS       (A_CODE, A_NAME, A_DB_CR, A_OP_BAL)
-- ============================================================================
IF OBJECT_ID('Finance.usp_GetAccountStatement', 'P') IS NOT NULL
    DROP PROCEDURE Finance.usp_GetAccountStatement;
GO

CREATE PROCEDURE Finance.usp_GetAccountStatement
    @AccountCode    NVARCHAR(20),
    @FromDate       DATE,
    @ToDate         DATE,
    @OnlyPosted     BIT = 0,
    @ShowContra     BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Finance.ACCOUNTS WHERE A_CODE = @AccountCode)
    BEGIN
        SELECT @AccountCode AS AccountCode, 'Account Not Found' AS AccountName,
               NULL AS AccountType,
               0 AS OpeningBalance, 'Dr' AS OpeningDrCr,
               0 AS PeriodDebit, 0 AS PeriodCredit,
               0 AS ClosingBalance, 'Dr' AS ClosingDrCr,
               0 AS TransactionCount, NULL AS CompanyName;
        SELECT TOP 0 CAST(NULL AS INT) AS RowNum;
        RETURN;
    END

    -- Opening balance = A_OP_BAL (sign) + pre-period vouchers
    DECLARE @InitDr DECIMAL(18,2), @InitCr DECIMAL(18,2);
    SELECT
        @InitDr = ISNULL(CASE WHEN A_DB_CR = 0 OR A_DB_CR IS NULL THEN A_OP_BAL ELSE 0 END, 0),
        @InitCr = ISNULL(CASE WHEN A_DB_CR = 1 THEN A_OP_BAL ELSE 0 END, 0)
    FROM Finance.ACCOUNTS WHERE A_CODE = @AccountCode;

    DECLARE @PreDr DECIMAL(18,2) = 0, @PreCr DECIMAL(18,2) = 0;
    SELECT
        @PreDr = ISNULL(SUM(CASE WHEN VD.VD_DB_CR = 0 OR VD.VD_DB_CR IS NULL THEN VD.VD_AMOUNT ELSE 0 END), 0),
        @PreCr = ISNULL(SUM(CASE WHEN VD.VD_DB_CR = 1 THEN VD.VD_AMOUNT ELSE 0 END), 0)
    FROM Finance.VOUCHER_DETAIL VD
    INNER JOIN Finance.VOUCHER V ON V.V_TYPE = VD.VD_TYPE AND V.V_NUMBER = VD.VD_NUMBER AND V.V_DATAPERIOD = VD.VD_DATAPERIOD
    WHERE VD.VD_AC_CODE = @AccountCode
      AND V.V_DATE < @FromDate;

    DECLARE @OpeningBalance DECIMAL(18,2) = @InitDr - @InitCr + @PreDr - @PreCr;
    DECLARE @OpeningDrCr    NVARCHAR(2)   = CASE WHEN @OpeningBalance >= 0 THEN 'Dr' ELSE 'Cr' END;

    -- Period totals
    DECLARE @PeriodDr DECIMAL(18,2) = 0, @PeriodCr DECIMAL(18,2) = 0, @TxCount INT = 0;
    SELECT
        @PeriodDr = ISNULL(SUM(CASE WHEN VD.VD_DB_CR = 0 OR VD.VD_DB_CR IS NULL THEN VD.VD_AMOUNT ELSE 0 END), 0),
        @PeriodCr = ISNULL(SUM(CASE WHEN VD.VD_DB_CR = 1 THEN VD.VD_AMOUNT ELSE 0 END), 0),
        @TxCount  = COUNT(*)
    FROM Finance.VOUCHER_DETAIL VD
    INNER JOIN Finance.VOUCHER V ON V.V_TYPE = VD.VD_TYPE AND V.V_NUMBER = VD.VD_NUMBER AND V.V_DATAPERIOD = VD.VD_DATAPERIOD
    WHERE VD.VD_AC_CODE = @AccountCode
      AND V.V_DATE BETWEEN @FromDate AND @ToDate;

    DECLARE @ClosingBalance DECIMAL(18,2) = @OpeningBalance + @PeriodDr - @PeriodCr;

    -- *** Result set 1: Summary ***
    SELECT
        A.A_CODE  AS AccountCode,
        A.A_NAME  AS AccountName,
        NULL      AS AccountType,
        ABS(@OpeningBalance) AS OpeningBalance,
        @OpeningDrCr         AS OpeningDrCr,
        @PeriodDr            AS PeriodDebit,
        @PeriodCr            AS PeriodCredit,
        ABS(@ClosingBalance) AS ClosingBalance,
        CASE WHEN @ClosingBalance >= 0 THEN 'Dr' ELSE 'Cr' END AS ClosingDrCr,
        @TxCount             AS TransactionCount,
        (SELECT TOP 1 CN_NAME FROM Finance.CONTROL) AS CompanyName
    FROM Finance.ACCOUNTS A
    WHERE A.A_CODE = @AccountCode;

    -- *** Result set 2: Transaction detail with running balance ***
    ;WITH PeriodTx AS (
        SELECT
            VD.VD_TYPE, VD.VD_NUMBER, VD.VD_DATAPERIOD, VD.VD_SR_NO,
            V.V_DATE   AS VoucherDate,
            V.V_TYPE   AS Book,
            V.V_NUMBER AS VoucherNumber,
            ISNULL(VT.VT_NAME, V.V_TYPE) AS VoucherType,
            CASE WHEN VD.VD_DB_CR = 0 OR VD.VD_DB_CR IS NULL THEN VD.VD_AMOUNT ELSE 0 END AS DebitAmount,
            CASE WHEN VD.VD_DB_CR = 1 THEN VD.VD_AMOUNT ELSE 0 END AS CreditAmount,
            CASE WHEN VD.VD_DB_CR = 0 OR VD.VD_DB_CR IS NULL THEN VD.VD_AMOUNT ELSE -VD.VD_AMOUNT END AS NetAmount,
            V.V_NARRATION AS Narration
        FROM Finance.VOUCHER_DETAIL VD
        INNER JOIN Finance.VOUCHER V
            ON V.V_TYPE = VD.VD_TYPE AND V.V_NUMBER = VD.VD_NUMBER AND V.V_DATAPERIOD = VD.VD_DATAPERIOD
        LEFT JOIN Finance.VOUCHER_TYPE VT ON VT.VT_CODE = V.V_TYPE
        WHERE VD.VD_AC_CODE = @AccountCode
          AND V.V_DATE BETWEEN @FromDate AND @ToDate
    )
    SELECT
        ROW_NUMBER() OVER (ORDER BY VoucherDate, VD_TYPE, VD_NUMBER, VD_SR_NO) AS RowNum,
        Book,
        VoucherDate,
        VoucherType,
        VoucherNumber,
        NULL AS ChequeNo,
        NULL AS RefNo,
        DebitAmount,
        CreditAmount,
        @OpeningBalance + SUM(NetAmount) OVER (
            ORDER BY VoucherDate, VD_TYPE, VD_NUMBER, VD_SR_NO
            ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
        ) AS RunningBalance,
        CASE
            WHEN @OpeningBalance + SUM(NetAmount) OVER (
                ORDER BY VoucherDate, VD_TYPE, VD_NUMBER, VD_SR_NO
                ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
            ) >= 0 THEN 'Dr' ELSE 'Cr'
        END AS RunningDrCr,
        Narration
    FROM PeriodTx
    ORDER BY VoucherDate, VD_TYPE, VD_NUMBER, VD_SR_NO;
END
GO

-- ============================================================================
-- Finance.usp_GetSubLedgerTrialBalance
-- Returns: (1) summary row, (2) sub-account trial balance rows
-- Schema: Finance.ACCOUNTS (A_CODE, A_NAME, A_LEDGER, A_DB_CR BIT, A_OP_BAL)
--         Finance.VOUCHER_DETAIL (VD_AC_CODE, VD_DB_CR BIT 0=Dr/1=Cr, VD_AMOUNT)
--         Finance.VOUCHER        (V_TYPE, V_NUMBER, V_DATAPERIOD, V_DATE)
--         Finance.LEDGER         (L_CODE, L_NAME, L_AC_CODE)
-- ============================================================================
IF OBJECT_ID('Finance.usp_GetSubLedgerTrialBalance', 'P') IS NOT NULL
    DROP PROCEDURE Finance.usp_GetSubLedgerTrialBalance;
GO

CREATE PROCEDURE Finance.usp_GetSubLedgerTrialBalance
    @LedgerCode       NVARCHAR(10),
    @FromDate         DATE,
    @ToDate           DATE,
    @ShowZeroBalances BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    -- *** Result set 1: Summary ***
    SELECT
        L.L_CODE    AS LedgerCode,
        L.L_NAME    AS LedgerName,
        L.L_AC_CODE AS ControlAccountCode,
        CA.A_NAME   AS ControlAccountName,
        COUNT(A.A_CODE) AS TotalSubAccounts,
        (SELECT TOP 1 CN_NAME FROM Finance.CONTROL) AS CompanyName,
        (SELECT TOP 1 CAST(CN_YEAR AS NVARCHAR(20)) FROM Finance.CONTROL) AS FinancialYear
    FROM Finance.LEDGER L
    LEFT JOIN Finance.ACCOUNTS CA ON CA.A_CODE = L.L_AC_CODE
    LEFT JOIN Finance.ACCOUNTS  A ON A.A_LEDGER = L.L_CODE
    WHERE L.L_CODE = @LedgerCode
    GROUP BY L.L_CODE, L.L_NAME, L.L_AC_CODE, CA.A_NAME;

    -- *** Result set 2: Sub-account trial balance ***
    ;WITH SubAccounts AS (
        SELECT A_CODE, A_NAME,
               -- Initial opening balance from ACCOUNTS master
               ISNULL(CASE WHEN A_DB_CR = 0 OR A_DB_CR IS NULL THEN A_OP_BAL ELSE 0 END, 0) AS InitDr,
               ISNULL(CASE WHEN A_DB_CR = 1 THEN A_OP_BAL ELSE 0 END, 0) AS InitCr
        FROM Finance.ACCOUNTS
        WHERE A_LEDGER = @LedgerCode
    ),
    PrePeriod AS (
        SELECT
            VD.VD_AC_CODE AS Code,
            SUM(CASE WHEN VD.VD_DB_CR = 0 OR VD.VD_DB_CR IS NULL THEN VD.VD_AMOUNT ELSE 0 END) AS PreDr,
            SUM(CASE WHEN VD.VD_DB_CR = 1 THEN VD.VD_AMOUNT ELSE 0 END) AS PreCr
        FROM Finance.VOUCHER_DETAIL VD
        INNER JOIN Finance.VOUCHER V ON V.V_TYPE = VD.VD_TYPE AND V.V_NUMBER = VD.VD_NUMBER AND V.V_DATAPERIOD = VD.VD_DATAPERIOD
        WHERE VD.VD_AC_CODE IN (SELECT A_CODE FROM Finance.ACCOUNTS WHERE A_LEDGER = @LedgerCode)
          AND V.V_DATE < @FromDate
        GROUP BY VD.VD_AC_CODE
    ),
    PeriodTx AS (
        SELECT
            VD.VD_AC_CODE AS Code,
            SUM(CASE WHEN VD.VD_DB_CR = 0 OR VD.VD_DB_CR IS NULL THEN VD.VD_AMOUNT ELSE 0 END) AS TxDr,
            SUM(CASE WHEN VD.VD_DB_CR = 1 THEN VD.VD_AMOUNT ELSE 0 END) AS TxCr
        FROM Finance.VOUCHER_DETAIL VD
        INNER JOIN Finance.VOUCHER V ON V.V_TYPE = VD.VD_TYPE AND V.V_NUMBER = VD.VD_NUMBER AND V.V_DATAPERIOD = VD.VD_DATAPERIOD
        WHERE VD.VD_AC_CODE IN (SELECT A_CODE FROM Finance.ACCOUNTS WHERE A_LEDGER = @LedgerCode)
          AND V.V_DATE BETWEEN @FromDate AND @ToDate
        GROUP BY VD.VD_AC_CODE
    ),
    Calculated AS (
        SELECT
            SA.A_CODE AS Code,
            SA.A_NAME AS Name,
            -- Net Opening = InitDr - InitCr + PreDr - PreCr
            (SA.InitDr - SA.InitCr + ISNULL(PP.PreDr,0) - ISNULL(PP.PreCr,0)) AS NetOpening,
            ISNULL(PT.TxDr, 0) AS TxDr,
            ISNULL(PT.TxCr, 0) AS TxCr
        FROM SubAccounts SA
        LEFT JOIN PrePeriod PP ON PP.Code = SA.A_CODE
        LEFT JOIN PeriodTx  PT ON PT.Code = SA.A_CODE
    )
    SELECT
        Code,
        Name,
        CASE WHEN NetOpening >= 0 THEN NetOpening ELSE 0 END AS OpeningDr,
        CASE WHEN NetOpening < 0  THEN ABS(NetOpening) ELSE 0 END AS OpeningCr,
        TxDr,
        TxCr,
        CASE WHEN (NetOpening + TxDr - TxCr) >= 0 THEN (NetOpening + TxDr - TxCr) ELSE 0 END AS ClosingDr,
        CASE WHEN (NetOpening + TxDr - TxCr) < 0  THEN ABS(NetOpening + TxDr - TxCr) ELSE 0 END AS ClosingCr
    FROM Calculated
    WHERE @ShowZeroBalances = 1
       OR ABS(NetOpening) > 0 OR TxDr > 0 OR TxCr > 0
    ORDER BY Name;
END
GO
