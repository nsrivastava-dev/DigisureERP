-- =====================================================
-- [Finance].[CashBook_GetReport]
-- RS0: Summary (OpeningBalance)
-- RS1: Detail rows (counterpart lines of cash vouchers)
-- =====================================================
CREATE OR ALTER PROCEDURE [Finance].[CashBook_GetReport]
    @CashAccountCode    NVARCHAR(20),
    @FromDate           DATE,
    @ToDate             DATE,
    @PostedOnly         BIT = 0,
    @ShowContra         BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    -- RS0: Opening Balance
    -- Sum of the cash account line in vouchers before @FromDate
    SELECT OpeningBalance = ISNULL(SUM(
        CASE WHEN VD.VD_DB_CR = 1 THEN VD.VD_AMOUNT ELSE -VD.VD_AMOUNT END
    ), 0)
    FROM   Finance.VOUCHER_DETAIL VD
    INNER  JOIN Finance.VOUCHER V
           ON  V.V_DATAPERIOD = VD.VD_DATAPERIOD
           -- AND V.V_COMPANY_CODE = VD.VD_COMPANY_CODE
           AND V.V_TYPE       = VD.VD_TYPE
           AND V.V_NUMBER     = VD.VD_NUMBER
    WHERE  VD.VD_AC_CODE      = @CashAccountCode
      AND  V.V_DATE            < @FromDate
      AND  (@PostedOnly = 0 OR (V.V_POST IS NOT NULL AND V.V_POST <> N''));

    -- RS1: Detail rows - counterpart lines of vouchers where the cash A/c appears
    SELECT
        VD.VD_TYPE          AS VType,
        VD.VD_NUMBER        AS VNumber,
        V.V_DATE            AS VDate,
        VD.VD_AC_CODE       AS AcCode,
        A.A_NAME            AS AcName,
        VD.VD_NARR1         AS Narration,
        VD.VD_REF_NO        AS RefNo,
        VD.VD_REF_DATE      AS RefDate,
        VD.VD_RCPT_NO       AS RcptNo,
        VD.VD_RCPT_DATE     AS RcptDate,
        VD.VD_CHQ_NO        AS ChequeNo,
        VD.VD_CHQ_DATE      AS ChequeDate,
        -- Flip DbCr: cash is on SR_NO=1. If cash line is Dr, the counterpart is Cr (Payment).
        -- We want DbCr=TRUE to mean Receipt (cash Dr), so we invert the counterpart's DbCr.
        CAST(CASE WHEN VD.VD_DB_CR = 1 THEN 0 ELSE 1 END AS BIT) AS DbCr,
        VD.VD_AMOUNT        AS Amount
    FROM   Finance.VOUCHER_DETAIL VD
    INNER  JOIN Finance.VOUCHER V
           ON  V.V_DATAPERIOD = VD.VD_DATAPERIOD
           -- AND V.V_COMPANY_CODE = VD.VD_COMPANY_CODE
           AND V.V_TYPE       = VD.VD_TYPE
           AND V.V_NUMBER     = VD.VD_NUMBER
    LEFT   JOIN Finance.ACCOUNTS A ON A.A_CODE = VD.VD_AC_CODE
    WHERE  V.V_DATE BETWEEN @FromDate AND @ToDate
      AND  (@PostedOnly = 0 OR (V.V_POST IS NOT NULL AND V.V_POST <> N''))
      AND  VD.VD_SR_NO <> 1   -- counterpart lines only
      AND  EXISTS (
            SELECT 1
            FROM  Finance.VOUCHER_DETAIL VDC
            WHERE VDC.VD_DATAPERIOD = VD.VD_DATAPERIOD
              -- AND VDC.VD_COMPANY_CODE = VD.VD_COMPANY_CODE
              AND VDC.VD_TYPE         = VD.VD_TYPE
              AND VDC.VD_NUMBER       = VD.VD_NUMBER
              AND VDC.VD_SR_NO        = 1
              AND VDC.VD_AC_CODE      = @CashAccountCode
           )
      AND  (@ShowContra = 1 OR VD.VD_AC_CODE <> @CashAccountCode)
    ORDER  BY V.V_DATE, VD.VD_TYPE, VD.VD_NUMBER, VD.VD_SR_NO;
END
GO