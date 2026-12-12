-- ==============================================================================
-- AUTHOR      : Raja
-- CREATE DATE : 29.Oct.2026
-- DESCRIPTION : Notes to Accounts (Schedule III, Companies Act 2013)
--               RS0 : metadata (all 6 date parameters as resolved)
--               RS1 : Note headers (BSPL_HEADS where BS_MAIN=1 AND BS_SCHEDULE=1)
--               RS2 : TrialGroup line items — one row per group with BsplHeadCode,
--                     carrying both BS cumulative and P&L period amounts so the
--                     view can pick the right column based on BS_NATURE.
-- PARAMS      : @AsOnDate     DATE          -- BS balance as at (required)
--               @FromDate     DATE = NULL   -- P&L period start (default: 1-Apr of FY)
--               @ToDate       DATE = NULL   -- P&L period end   (default: @AsOnDate)
--               @PrevAsOnDate DATE = NULL   -- prior BS date    (default: 1 year back)
--               @PrevFromDate DATE = NULL   -- prior P&L start  (default: 1 year back)
--               @PrevToDate   DATE = NULL   -- prior P&L end    (default: 1 year back)
-- ==============================================================================
CREATE OR ALTER PROCEDURE [Finance].[NotesToAccounts_GetReport]
    @AsOnDate     DATE,
    @FromDate     DATE = NULL,
    @ToDate       DATE = NULL,
    @PrevAsOnDate DATE = NULL,
    @PrevFromDate DATE = NULL,
    @PrevToDate   DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Resolve defaults
    IF @PrevAsOnDate IS NULL SET @PrevAsOnDate = DATEADD(YEAR, -1, @AsOnDate);
    IF @ToDate       IS NULL SET @ToDate       = @AsOnDate;
    IF @FromDate     IS NULL
        SET @FromDate = CASE
            WHEN MONTH(@AsOnDate) >= 4 THEN DATEFROMPARTS(YEAR(@AsOnDate),     4, 1)
            ELSE                            DATEFROMPARTS(YEAR(@AsOnDate) - 1, 4, 1)
        END;
    IF @PrevToDate   IS NULL SET @PrevToDate   = DATEADD(YEAR, -1, @ToDate);
    IF @PrevFromDate IS NULL SET @PrevFromDate = DATEADD(YEAR, -1, @FromDate);

    -- RS0: metadata
    SELECT
        AsOnDate     = @AsOnDate,
        ToDate       = @ToDate,
        FromDate     = @FromDate,
        PrevAsOnDate = @PrevAsOnDate,
        PrevToDate   = @PrevToDate,
        PrevFromDate = @PrevFromDate;

    -- RS1: Note header rows
    SELECT
        BH.BS_CODE         AS BsCode,
        BH.BS_NAME         AS BsName,
        BH.BS_NATURE       AS BsNature,
        BH.BS_PRINT_ORDER  AS PrintOrder,
        BH.BS_PRINT_NUMBER AS NoteNumber
    FROM Finance.BSPL_HEADS BH
    WHERE ISNULL(BH.BS_MAIN,     0) = 1
      AND ISNULL(BH.BS_SCHEDULE, 0) = 1
    ORDER BY BH.BS_PRINT_ORDER;

    -- RS2: TrialGroup line items with BS cumulative and P&L period amounts
    ;WITH AccountOpening AS (
        SELECT
            A.A_CODE,
            A.A_GroupCode,
            OpDr = CASE WHEN ISNULL(A.A_DB_CR, 0) = 0 THEN ISNULL(A.A_OP_BAL, 0) ELSE 0 END,
            OpCr = CASE WHEN A.A_DB_CR = 1             THEN ISNULL(A.A_OP_BAL, 0) ELSE 0 END
        FROM Finance.ACCOUNTS A
        WHERE A.A_GroupCode IS NOT NULL
    ),
    -- Single scan of VOUCHER_DETAIL covering all date windows
    VoucherCombined AS (
        SELECT
            VD.VD_AC_CODE,
            BsDr     = SUM(CASE WHEN V.V_DATE <= @AsOnDate                          AND ISNULL(VD.VD_DB_CR, 0) = 0 THEN VD.VD_AMOUNT ELSE 0 END),
            BsCr     = SUM(CASE WHEN V.V_DATE <= @AsOnDate                          AND VD.VD_DB_CR = 1             THEN VD.VD_AMOUNT ELSE 0 END),
            PrevBsDr = SUM(CASE WHEN V.V_DATE <= @PrevAsOnDate                      AND ISNULL(VD.VD_DB_CR, 0) = 0 THEN VD.VD_AMOUNT ELSE 0 END),
            PrevBsCr = SUM(CASE WHEN V.V_DATE <= @PrevAsOnDate                      AND VD.VD_DB_CR = 1             THEN VD.VD_AMOUNT ELSE 0 END),
            PlDr     = SUM(CASE WHEN V.V_DATE BETWEEN @FromDate     AND @ToDate     AND ISNULL(VD.VD_DB_CR, 0) = 0 THEN VD.VD_AMOUNT ELSE 0 END),
            PlCr     = SUM(CASE WHEN V.V_DATE BETWEEN @FromDate     AND @ToDate     AND VD.VD_DB_CR = 1             THEN VD.VD_AMOUNT ELSE 0 END),
            PrevPlDr = SUM(CASE WHEN V.V_DATE BETWEEN @PrevFromDate AND @PrevToDate AND ISNULL(VD.VD_DB_CR, 0) = 0 THEN VD.VD_AMOUNT ELSE 0 END),
            PrevPlCr = SUM(CASE WHEN V.V_DATE BETWEEN @PrevFromDate AND @PrevToDate AND VD.VD_DB_CR = 1             THEN VD.VD_AMOUNT ELSE 0 END)
        FROM Finance.VOUCHER_DETAIL VD
        INNER JOIN Finance.VOUCHER V
            ON  V.V_TYPE       = VD.VD_TYPE
            AND V.V_NUMBER     = VD.VD_NUMBER
            AND V.V_DATAPERIOD = VD.VD_DATAPERIOD
        WHERE V.V_DATE <= @AsOnDate   -- single pass; all other windows are subsets of this
        GROUP BY VD.VD_AC_CODE
    ),
    AccountNetFull AS (
        SELECT
            AO.A_CODE,
            AO.A_GroupCode,
            BsNet     = (AO.OpDr + ISNULL(VC.BsDr,     0)) - (AO.OpCr + ISNULL(VC.BsCr,     0)),
            PrevBsNet = (AO.OpDr + ISNULL(VC.PrevBsDr, 0)) - (AO.OpCr + ISNULL(VC.PrevBsCr, 0)),
            PlNet     = ISNULL(VC.PlDr,     0) - ISNULL(VC.PlCr,     0),
            PrevPlNet = ISNULL(VC.PrevPlDr, 0) - ISNULL(VC.PrevPlCr, 0)
        FROM AccountOpening AO
        LEFT JOIN VoucherCombined VC ON VC.VD_AC_CODE = AO.A_CODE
    )
    SELECT
        TG.GroupCode,
        TG.GroupName,
        TG.BsplHeadCode    AS BsCode,
        TG.DisplayOrder,
        BsNet     = SUM(AN.BsNet),
        PrevBsNet = SUM(AN.PrevBsNet),
        PlNet     = SUM(AN.PlNet),
        PrevPlNet = SUM(AN.PrevPlNet)
    FROM Finance.TrialGroups TG
    INNER JOIN AccountNetFull AN ON AN.A_GroupCode = TG.GroupCode
    WHERE TG.BsplHeadCode IS NOT NULL
    GROUP BY TG.GroupCode, TG.GroupName, TG.BsplHeadCode, TG.DisplayOrder
    ORDER BY TG.BsplHeadCode, TG.DisplayOrder, TG.GroupCode;
END
GO
