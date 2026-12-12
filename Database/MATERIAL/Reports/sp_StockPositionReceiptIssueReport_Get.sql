CREATE OR ALTER PROCEDURE Material.StockPositionReceiptIssueReport_Get
    @DateFrom   DATETIME = NULL,
    @DateTill   DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET DATEFORMAT DMY;

    -- Default to current month if not provided
    IF @DateFrom IS NULL SET @DateFrom = DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1);
    IF @DateTill IS NULL SET @DateTill  = CONVERT(DATE, GETDATE());

    -- Normalize to start/end of day
    DECLARE @FromDate DATETIME = CONVERT(DATE, @DateFrom);
    DECLARE @TillDate DATETIME = DATEADD(SECOND, -1, DATEADD(DAY, 1, CONVERT(DATETIME, CONVERT(DATE, @DateTill))));

    ;WITH ItemBase AS (
        SELECT
            ig.IG_CODE   AS InvGroupCode,
            ig.IG_NAME   AS InvGroupName,
            mg.MG_CODE   AS MainGroupCode,
            mg.MG_NAME   AS MainGroupName,
            cg.CG_CODE   AS CategoryCode,
            cg.CG_NAME   AS CategoryName,
            it.I_CODE    AS ItemCode,
            it.I_NAME    AS ItemName,
            it.I_UOM     AS ItemUom,
            it.I_AVR_RT  AS AverageRate,
            it.I_MinLev  AS MinLevel,
            it.I_MaxLev  AS MaxLevel,
            it.I_Reorder AS ReorderLevel,
            -- Opening balance from last stock record before FromDate, else item master opening
            OpeningQty = ISNULL(
                (
                    SELECT TOP 1
                        ISNULL(sl.SL_CLOS_QTY, 0)
                    FROM Material.Stock sl
                    WHERE sl.SL_ITEM = it.I_CODE
                      AND sl.SL_DATE < @FromDate
                    ORDER BY sl.SL_DATE DESC, sl.SL_ID_COL DESC
                ),
                ISNULL(it.I_OP_BAL, 0)
            ),
            OpeningAmt = ISNULL(
                (
                    SELECT TOP 1
                        ISNULL(sl.SL_CLOS_AMT, 0)
                    FROM Material.Stock sl
                    WHERE sl.SL_ITEM = it.I_CODE
                      AND sl.SL_DATE < @FromDate
                    ORDER BY sl.SL_DATE DESC, sl.SL_ID_COL DESC
                ),
                ISNULL(it.I_OP_VAL, 0)
            ),
            -- Receipt: GI_Detail records in date range
            ReceiptQty = ISNULL(
                (
                    SELECT SUM(ISNULL(gd.GD_QTY, 0))
                    FROM Material.GI_Detail gd
                    JOIN Material.GI_Master gm ON gm.GI_NO = gd.GD_NO
                                               AND gm.GI_DATAPERIOD = gd.GD_DATAPERIOD
                    WHERE gd.GD_ITEM = it.I_CODE
                      AND gm.GI_DATE >= @FromDate
                      AND gm.GI_DATE <= @TillDate
                      AND gm.GI_NO > 0
                ), 0
            ),
            ReceiptAmt = ISNULL(
                (
                    SELECT SUM(ISNULL(gd.GD_AMT, 0) + ISNULL(gd.GD_DUTYAMT, 0) - ISNULL(gd.GD_M_AMT, 0))
                    FROM Material.GI_Detail gd
                    JOIN Material.GI_Master gm ON gm.GI_NO = gd.GD_NO
                                               AND gm.GI_DATAPERIOD = gd.GD_DATAPERIOD
                    WHERE gd.GD_ITEM = it.I_CODE
                      AND gm.GI_DATE >= @FromDate
                      AND gm.GI_DATE <= @TillDate
                      AND gm.GI_NO > 0
                ), 0
            ),
            -- Issue: Issue records in date range
            IssueQty = ISNULL(
                (
                    SELECT SUM(ISNULL(iss.IS_QTY, 0))
                    FROM Material.Issue iss
                    WHERE iss.IS_ITEM = it.I_CODE
                      AND iss.IS_DATE >= @FromDate
                      AND iss.IS_DATE <= @TillDate
                      AND iss.IS_NO > 0
                ), 0
            ),
            IssueAmt = ISNULL(
                (
                    SELECT SUM(ISNULL(iss.IS_AMT, 0))
                    FROM Material.Issue iss
                    WHERE iss.IS_ITEM = it.I_CODE
                      AND iss.IS_DATE >= @FromDate
                      AND iss.IS_DATE <= @TillDate
                      AND iss.IS_NO > 0
                ), 0
            )
        FROM Material.Item it
        JOIN Material.Category cg ON cg.CG_CODE = it.I_Category
        JOIN Material.M_Group  mg ON mg.MG_CODE  = cg.CG_MGroup
        JOIN Material.I_Group  ig ON ig.IG_CODE  = mg.MG_IGroup
    )
    SELECT
        SrNo          = ROW_NUMBER() OVER (ORDER BY InvGroupCode, MainGroupCode, CategoryCode, ItemCode),
        InvGroupCode,
        InvGroupName,
        MainGroupCode,
        MainGroupName,
        CategoryCode,
        CategoryName,
        ItemCode,
        ItemName,
        ItemUom,
        AverageRate,
        MinLevel,
        MaxLevel,
        ReorderLevel,
        OpeningQty,
        OpeningAmt,
        ReceiptQty,
        ReceiptAmt,
        IssueQty,
        IssueAmt,
        ClosingQty    = OpeningQty + ReceiptQty - IssueQty,
        ClosingAmt    = OpeningAmt + ReceiptAmt - IssueAmt
    FROM ItemBase
    ORDER BY InvGroupCode, MainGroupCode, CategoryCode, ItemCode;
END
