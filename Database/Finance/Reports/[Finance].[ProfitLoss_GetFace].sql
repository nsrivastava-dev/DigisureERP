-- ==============================================================================
-- AUTHOR      : Raja
-- CREATE DATE : 29.Oct.2026
-- DESCRIPTION : Profit & Loss Face (Schedule III Vertical, Companies Act 2013)
--               Period-only: no opening balance; vouchers between @FromDate and @ToDate.
--               Returns RS0 (metadata) then RS1 (all BSPL_HEADS rows >= 3000 with amounts).
-- PARAMS      : @FromDate      DATE          -- period start
--               @ToDate        DATE          -- period end  (as-on)
--               @PrevFromDate  DATE = NULL   -- prior period start (default 1 year back)
--               @PrevToDate    DATE = NULL   -- prior period end   (default 1 year back)
-- ==============================================================================
CREATE OR ALTER PROCEDURE [Finance].[ProfitLoss_GetFace]
    @FromDate     DATE,
    @ToDate       DATE,
    @PrevFromDate DATE = NULL,
    @PrevToDate   DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Default prior period = same duration shifted back 1 year
    IF @PrevToDate   IS NULL SET @PrevToDate   = DATEADD(YEAR, -1, @ToDate);
    IF @PrevFromDate IS NULL SET @PrevFromDate = DATEADD(YEAR, -1, @FromDate);

    -- RS0: metadata
    SELECT
        FromDate     = @FromDate,
        ToDate       = @ToDate,
        PrevFromDate = @PrevFromDate,
        PrevToDate   = @PrevToDate;

    -- RS1: P&L rows with rolled-up amounts
    ;WITH
    VoucherTotals AS (
        SELECT
            VD.VD_AC_CODE,
            TxDr     = SUM(CASE WHEN V.V_DATE BETWEEN @FromDate     AND @ToDate     AND ISNULL(VD.VD_DB_CR, 0) = 0 THEN VD.VD_AMOUNT ELSE 0 END),
            TxCr     = SUM(CASE WHEN V.V_DATE BETWEEN @FromDate     AND @ToDate     AND VD.VD_DB_CR = 1             THEN VD.VD_AMOUNT ELSE 0 END),
            PrevTxDr = SUM(CASE WHEN V.V_DATE BETWEEN @PrevFromDate AND @PrevToDate AND ISNULL(VD.VD_DB_CR, 0) = 0 THEN VD.VD_AMOUNT ELSE 0 END),
            PrevTxCr = SUM(CASE WHEN V.V_DATE BETWEEN @PrevFromDate AND @PrevToDate AND VD.VD_DB_CR = 1             THEN VD.VD_AMOUNT ELSE 0 END)
        FROM Finance.VOUCHER_DETAIL VD
        INNER JOIN Finance.VOUCHER V
            ON  V.V_TYPE       = VD.VD_TYPE
            AND V.V_NUMBER     = VD.VD_NUMBER
            AND V.V_DATAPERIOD = VD.VD_DATAPERIOD
        WHERE V.V_DATE BETWEEN @PrevFromDate AND @ToDate
        GROUP BY VD.VD_AC_CODE
    ),
    AccountNet AS (
        SELECT
            A.A_CODE,
            A.A_GroupCode,
            Net     = ISNULL(VT.TxDr,     0) - ISNULL(VT.TxCr,     0),
            PrevNet = ISNULL(VT.PrevTxDr, 0) - ISNULL(VT.PrevTxCr, 0)
        FROM Finance.ACCOUNTS A
        LEFT JOIN VoucherTotals VT ON VT.VD_AC_CODE = A.A_CODE
        WHERE A.A_GroupCode IS NOT NULL
    ),
    GroupNet AS (
        SELECT
            TG.BsplHeadCode,
            Net     = SUM(AN.Net),
            PrevNet = SUM(AN.PrevNet)
        FROM AccountNet AN
        INNER JOIN Finance.TrialGroups TG ON TG.GroupCode = AN.A_GroupCode
        WHERE TG.BsplHeadCode IS NOT NULL
        GROUP BY TG.BsplHeadCode
    ),
    BsplDesc AS (
        SELECT BS_CODE AS NodeCode, BS_CODE AS DescCode
        FROM Finance.BSPL_HEADS
        WHERE BS_CODE >= 3000
        UNION ALL
        SELECT BD.NodeCode, BH.BS_CODE
        FROM BsplDesc BD
        INNER JOIN Finance.BSPL_HEADS BH ON BH.BS_PARENT_CODE = BD.DescCode
        WHERE BH.BS_CODE >= 3000
    ),
    BsplRolled AS (
        SELECT
            BD.NodeCode,
            Net     = SUM(ISNULL(GN.Net,     0)),
            PrevNet = SUM(ISNULL(GN.PrevNet, 0))
        FROM BsplDesc BD
        LEFT JOIN GroupNet GN ON GN.BsplHeadCode = BD.DescCode
        GROUP BY BD.NodeCode
    )

    -- Final output
    SELECT
        BH.BS_CODE         AS BsCode,
        BH.BS_NAME         AS BsName,
        BH.BS_NATURE       AS BsNature,
        BH.BS_PRINT_ORDER  AS PrintOrder,
        BH.BS_PRINT_NUMBER AS NoteNumber,
        BH.BS_PARENT_CODE  AS ParentCode,
        IsMain             = ISNULL(BH.BS_MAIN,     0),
        IsSchedule         = ISNULL(BH.BS_SCHEDULE, 0),
        IsVertical         = ISNULL(BH.BS_VERTICAL, 0),
        Amount             = ISNULL(BR.Net,     0),
        PrevAmount         = ISNULL(BR.PrevNet, 0)
    FROM Finance.BSPL_HEADS BH
    LEFT JOIN BsplRolled BR ON BR.NodeCode = BH.BS_CODE
    WHERE BH.BS_CODE >= 3000
    ORDER BY BH.BS_PRINT_ORDER, BH.BS_CODE
    OPTION (MAXRECURSION 20);
END
GO
