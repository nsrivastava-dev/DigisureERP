CREATE OR ALTER PROCEDURE Material.Quotation_GetList
    @DataPeriod  SMALLINT      = NULL,
    @SuppCode    NVARCHAR(6)   = NULL,
    @DateFrom    DATETIME      = NULL,
    @DateTill    DATETIME      = NULL,
    @IndNo       INT           = NULL,
    @EnqNo       INT           = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        q.q_dataperiod  AS DataPeriod,
        q.q_supp        AS SuppCode,
        sp.SP_NAME      AS SuppName,
        q.q_no          AS QuotNo,
        q.q_date        AS QuotDate,
        q.q_enqno       AS EnqNo,
        q.Q_NEGO        AS Nego,
        q.Q_INDNO       AS IndNo,
        ItemCount = COUNT(*) OVER (PARTITION BY q.q_dataperiod, q.q_supp, q.q_no)
    FROM Material.Quotation q
    JOIN Material.Supplier sp ON sp.SP_CODE = q.q_supp
    WHERE
        (@DataPeriod IS NULL OR q.q_dataperiod = @DataPeriod)
        AND (@SuppCode IS NULL OR q.q_supp = @SuppCode)
        AND (@DateFrom IS NULL OR q.q_date >= @DateFrom)
        AND (@DateTill IS NULL OR q.q_date <= @DateTill)
        AND (@IndNo IS NULL OR q.Q_INDNO = @IndNo)
        AND (@EnqNo IS NULL OR q.q_enqno = @EnqNo)
    GROUP BY q.q_dataperiod, q.q_supp, sp.SP_NAME, q.q_no, q.q_date, q.q_enqno, q.Q_NEGO, q.Q_INDNO
    ORDER BY q.q_date DESC, q.q_no;
END
