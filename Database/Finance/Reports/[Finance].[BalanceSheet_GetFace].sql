USE [DigisureERP_Dev]
GO
-- ============================================================================
-- AUTHOR      : Raja
-- CREATE DATE : 29.Oct.2026
-- DESCRIPTION : Balance Sheet Face — Schedule III Vertical (Companies Act 2013)
--               RS0 : metadata (AsOnDate, PrevAsOnDate)
--               RS1 : BS face rows with live balances rolled up via
--                     TrialGroups.BsplHeadCode → BSPL_HEADS hierarchy
--               Amount  = Net Dr − Net Cr (positive = Dr balance)
--               PrevAmount = same computation for @PrevAsOnDate
-- ============================================================================
CREATE OR ALTER PROCEDURE [Finance].[BalanceSheet_GetFace]
    @AsOnDate     DATE,
    @PrevAsOnDate DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @PrevAsOnDate IS NULL
        SET @PrevAsOnDate = DATEADD(YEAR, -1, @AsOnDate);

    -- RS0: metadata
    SELECT AsOnDate = @AsOnDate, PrevAsOnDate = @PrevAsOnDate;

    -- RS1: BS face rows
    ;WITH AccountOpening AS (
        SELECT
            A.A_CODE,
            A.A_GroupCode,
            OpDr = CASE WHEN ISNULL(A.A_DB_CR, 0) = 0 THEN ISNULL(A.A_OP_BAL, 0) ELSE 0 END,
            OpCr = CASE WHEN A.A_DB_CR = 1             THEN ISNULL(A.A_OP_BAL, 0) ELSE 0 END
        FROM Finance.ACCOUNTS A
        WHERE A.A_GroupCode IS NOT NULL
    ),
    VoucherTotals AS (
        SELECT
            VD.VD_AC_CODE,
            TxDr     = SUM(CASE WHEN ISNULL(VD.VD_DB_CR, 0) = 0 THEN VD.VD_AMOUNT ELSE 0 END),
            TxCr     = SUM(CASE WHEN VD.VD_DB_CR = 1             THEN VD.VD_AMOUNT ELSE 0 END),
            PrevTxDr = SUM(CASE WHEN V.V_DATE <= @PrevAsOnDate AND ISNULL(VD.VD_DB_CR, 0) = 0 THEN VD.VD_AMOUNT ELSE 0 END),
            PrevTxCr = SUM(CASE WHEN V.V_DATE <= @PrevAsOnDate AND VD.VD_DB_CR = 1             THEN VD.VD_AMOUNT ELSE 0 END)
        FROM Finance.VOUCHER_DETAIL VD
        INNER JOIN Finance.VOUCHER V
            ON  V.V_TYPE       = VD.VD_TYPE
            AND V.V_NUMBER     = VD.VD_NUMBER
            AND V.V_DATAPERIOD = VD.VD_DATAPERIOD
        WHERE V.V_DATE <= @AsOnDate
        GROUP BY VD.VD_AC_CODE
    ),
    AccountNet AS (
        SELECT
            AO.A_CODE,
            AO.A_GroupCode,
            Net     = (AO.OpDr + ISNULL(VT.TxDr,     0)) - (AO.OpCr + ISNULL(VT.TxCr,     0)),
            PrevNet = (AO.OpDr + ISNULL(VT.PrevTxDr, 0)) - (AO.OpCr + ISNULL(VT.PrevTxCr, 0))
        FROM AccountOpening AO
        LEFT JOIN VoucherTotals VT ON VT.VD_AC_CODE = AO.A_CODE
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
    -- Expand each BSPL_HEAD node to include all its descendants
    BsplDesc AS (
        SELECT BS_CODE AS NodeCode, BS_CODE AS DescCode
        FROM Finance.BSPL_HEADS
        UNION ALL
        SELECT BD.NodeCode, BH.BS_CODE
        FROM BsplDesc BD
        INNER JOIN Finance.BSPL_HEADS BH ON BH.BS_PARENT_CODE = BD.DescCode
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
    ORDER BY BH.BS_PRINT_ORDER, BH.BS_CODE
    OPTION (MAXRECURSION 20);
END
GO