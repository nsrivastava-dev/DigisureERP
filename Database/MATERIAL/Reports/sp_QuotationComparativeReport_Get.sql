CREATE OR ALTER PROCEDURE Material.QuotationComparativeReport_Get
    @IndNo      INT           = NULL,
    @DataPeriod SMALLINT      = NULL,
    @DateFrom   DATETIME      = NULL,
    @DateTill   DATETIME      = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Last PO per item (most recent PO across all data periods)
    ;WITH LastPO AS (
        SELECT
            pi.pi_item,
            po.p_no          AS LastPONo,
            po.p_date        AS LastPODate,
            po.p_supp        AS LastPOSupp,
            sp.SP_NAME       AS LastPOSuppName,
            ROW_NUMBER() OVER (PARTITION BY pi.pi_item ORDER BY po.p_date DESC, po.p_no DESC) AS rn
        FROM Material.Pur_Item  pi
        JOIN Material.PurOrder  po ON po.p_no = pi.pi_no AND po.p_dataperiod = pi.pi_dataperiod
        JOIN Material.Supplier  sp ON sp.SP_CODE = po.p_supp
    )

    SELECT
        IndNo           = ind.IM_NO,
        IndDate         = ind.IM_DATE,
        IndDataPeriod   = ind.IM_DATAPERIOD,
        IndCostCode     = ind.IM_CCNT,
        IndCostName     = cc.CC_NAME,
        IndIndentor     = ind.IM_INDTR,
        IndEmpName      = emp.E_NAME,

        ItemSrNo        = it.IT_SRNO,
        ItemCode        = it.IT_ITEM,
        ItemName        = itm.I_NAME,
        ItemUOM         = itm.I_UOM,
        ItemQty         = it.IT_ORDQTY,
        ItemSpec        = itm.I_NARR,

        QuotSupp        = q.Q_SUPP,
        SuppName        = sp.SP_NAME,
        SuppCity        = sp.SP_CITY,
        QuotNo          = q.Q_NO,
        QuotDate        = q.Q_DATE,
        QuotEnqNo       = q.Q_ENQNO,
        QuotEnqDataPeriod = q.Q_ENQ_DATAPERIOD,
        QuotNego        = q.Q_NEGO,
        QuotQty         = q.Q_QTY,
        QuotARate       = q.Q_ARATE,
        QuotDisc        = q.Q_DISC,
        QuotRate        = q.Q_RATE,
        QuotLandingRate = q.Q_LANDINGRATE,
        QuotPacking     = q.Q_PACKING,
        QuotForwarding  = q.Q_FORWORDING,
        QuotInsurance   = q.Q_INSURANCE,
        QuotFreight     = q.Q_FREIGHT,
        QuotMisc        = q.Q_MISC,
        QuotDeliveryPeriod = q.Q_TCDELIVERYPERIOD,
        QuotPaymentPeriod  = q.Q_TCPAYMENTPERIOD,
        QuotTot         = q.Q_TOT,
        QuotCancel      = ISNULL(q.Q_CANCEL, 0),
        QuotModvat      = q.Q_MODVAT,
        QuotHigherEdCess = q.Q_HIGHER_EDCESS,

        QuotGSTRate     = q.Q_GSTRate,
        LastPONo        = lpo.LastPONo,
        LastPODate      = lpo.LastPODate,
        LastPOSuppName  = lpo.LastPOSuppName

    FROM Material.Indents ind
    JOIN Material.C_Centre      cc  ON cc.CC_CODE   = ind.IM_CCNT
    JOIN Material.Ind_Tran      it  ON it.IT_NO     = ind.IM_NO
                                   AND it.IT_DATAPERIOD = ind.IM_DATAPERIOD
    JOIN Material.Item          itm ON itm.I_CODE   = it.IT_ITEM
    JOIN Material.Quotation     q   ON q.Q_ITEM     = it.IT_ITEM
                                   AND q.Q_IND_DATAPERIOD = it.IT_DATAPERIOD
                                   AND q.Q_INDNO    = ind.IM_NO
    JOIN Material.Supplier      sp  ON sp.SP_CODE   = q.Q_SUPP
    LEFT JOIN Material.Employee emp ON emp.E_CODE   = ind.IM_INDTR
    LEFT JOIN LastPO            lpo ON lpo.pi_item  = it.IT_ITEM AND lpo.rn = 1
    WHERE
        ISNULL(q.Q_CANCEL, 0) = 0
        AND (
            (@IndNo IS NOT NULL AND @DataPeriod IS NOT NULL
             AND ind.IM_NO = @IndNo AND ind.IM_DATAPERIOD = @DataPeriod)
            OR
            (@IndNo IS NULL AND @DateFrom IS NOT NULL AND @DateTill IS NOT NULL
             AND ind.IM_DATE >= @DateFrom AND ind.IM_DATE <= @DateTill)
        )
    ORDER BY
        ind.IM_DATE,
        ind.IM_NO,
        it.IT_SRNO,
        it.IT_ITEM,
        q.Q_DATE,
        q.Q_SUPP,
        q.Q_NO,
        q.Q_NEGO DESC;
END
