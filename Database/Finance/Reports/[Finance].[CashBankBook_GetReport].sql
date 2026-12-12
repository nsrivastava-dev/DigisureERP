-- =====================================================
-- [Finance].[CashBankBook_GetReport]
-- RS0: Summary (opening balances for Cash + Bank1/2/3)
-- RS1: Detail rows with BookType column
-- =====================================================
CREATE OR ALTER PROCEDURE [Finance].[CashBankBook_GetReport]
    @CashAccountCode    NVARCHAR(20),
    @FromDate           DATE,
    @ToDate             DATE,
    @PostedOnly         BIT = 0,
    @ShowContra         BIT = 1,
    @AllBanks           BIT = 0,
    @BankCode1          INT = NULL,
    @BankCode2          INT = NULL,
    @BankCode3          INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @AcCodeBank1 NVARCHAR(20) = NULL,
            @AcCodeBank2 NVARCHAR(20) = NULL,
            @AcCodeBank3 NVARCHAR(20) = NULL;

    IF @AllBanks = 0
    BEGIN
        IF @BankCode1 IS NOT NULL
            SELECT @AcCodeBank1 = B.B_AC_CODE FROM Finance.BANK B WHERE B.B_CODE = @BankCode1;
        IF @BankCode2 IS NOT NULL
            SELECT @AcCodeBank2 = B.B_AC_CODE FROM Finance.BANK B WHERE B.B_CODE = @BankCode2;
        IF @BankCode3 IS NOT NULL
            SELECT @AcCodeBank3 = B.B_AC_CODE FROM Finance.BANK B WHERE B.B_CODE = @BankCode3;
    END

    -- RS0: Opening balances
    SELECT
        CashOpeningBalance  = ISNULL((
            SELECT SUM(CASE WHEN VD.VD_DB_CR = 1 THEN VD.VD_AMOUNT ELSE -VD.VD_AMOUNT END)
            FROM   Finance.VOUCHER_DETAIL VD
            INNER  JOIN Finance.VOUCHER V
                   ON  V.V_DATAPERIOD = VD.VD_DATAPERIOD
                   -- AND V.V_COMPANY_CODE = VD.VD_COMPANY_CODE
                   AND V.V_TYPE       = VD.VD_TYPE
                   AND V.V_NUMBER     = VD.VD_NUMBER
            WHERE  VD.VD_AC_CODE = @CashAccountCode
              AND  V.V_DATE < @FromDate
              AND  (@PostedOnly = 0 OR V.V_POST IS NOT NULL AND V.V_POST <> N'')
        ), 0),
        Bank1OpeningBalance = CASE WHEN @AllBanks = 0 AND @AcCodeBank1 IS NULL THEN NULL ELSE
            ISNULL((
                SELECT SUM(CASE WHEN VD.VD_DB_CR = 1 THEN VD.VD_AMOUNT ELSE -VD.VD_AMOUNT END)
                FROM   Finance.VOUCHER_DETAIL VD
                INNER  JOIN Finance.VOUCHER V
                       ON  V.V_DATAPERIOD = VD.VD_DATAPERIOD
                       -- AND V.V_COMPANY_CODE = VD.VD_COMPANY_CODE
                       AND V.V_TYPE       = VD.VD_TYPE
                       AND V.V_NUMBER     = VD.VD_NUMBER
                INNER  JOIN Finance.BANK BK ON BK.B_AC_CODE = VD.VD_AC_CODE
                WHERE  (@AllBanks = 1 OR VD.VD_AC_CODE = @AcCodeBank1)
                  AND  (@AllBanks = 0 OR BK.B_CODE = (SELECT MIN(B2.B_CODE) FROM Finance.BANK B2))
                  AND  V.V_DATE < @FromDate
                  AND  (@PostedOnly = 0 OR V.V_POST IS NOT NULL AND V.V_POST <> N'')
            ), 0)
        END,
        Bank2OpeningBalance = CASE WHEN @AllBanks = 0 AND @AcCodeBank2 IS NULL THEN NULL ELSE
            ISNULL((
                SELECT SUM(CASE WHEN VD.VD_DB_CR = 1 THEN VD.VD_AMOUNT ELSE -VD.VD_AMOUNT END)
                FROM   Finance.VOUCHER_DETAIL VD
                INNER  JOIN Finance.VOUCHER V
                       ON  V.V_DATAPERIOD = VD.VD_DATAPERIOD
                       -- AND V.V_COMPANY_CODE = VD.VD_COMPANY_CODE
                       AND V.V_TYPE       = VD.VD_TYPE
                       AND V.V_NUMBER     = VD.VD_NUMBER
                WHERE  VD.VD_AC_CODE = @AcCodeBank2
                  AND  V.V_DATE < @FromDate
                  AND  (@PostedOnly = 0 OR V.V_POST IS NOT NULL AND V.V_POST <> N'')
            ), 0)
        END,
        Bank3OpeningBalance = CASE WHEN @AllBanks = 0 AND @AcCodeBank3 IS NULL THEN NULL ELSE
            ISNULL((
                SELECT SUM(CASE WHEN VD.VD_DB_CR = 1 THEN VD.VD_AMOUNT ELSE -VD.VD_AMOUNT END)
                FROM   Finance.VOUCHER_DETAIL VD
                INNER  JOIN Finance.VOUCHER V
                       ON  V.V_DATAPERIOD = VD.VD_DATAPERIOD
                       -- AND V.V_COMPANY_CODE = VD.VD_COMPANY_CODE
                       AND V.V_TYPE       = VD.VD_TYPE
                       AND V.V_NUMBER     = VD.VD_NUMBER
                WHERE  VD.VD_AC_CODE = @AcCodeBank3
                  AND  V.V_DATE < @FromDate
                  AND  (@PostedOnly = 0 OR V.V_POST IS NOT NULL AND V.V_POST <> N'')
            ), 0)
        END;

    -- RS1: Detail rows
    ;WITH CashBankVouchers AS (
        SELECT DISTINCT
            VD.VD_DATAPERIOD,
            -- VD.VD_COMPANY_CODE,
            VD.VD_TYPE,
            VD.VD_NUMBER,
            CASE
                WHEN VD.VD_AC_CODE = @CashAccountCode                             THEN 'Cash'
                WHEN @AllBanks = 0 AND VD.VD_AC_CODE = @AcCodeBank1               THEN 'Bank1'
                WHEN @AllBanks = 0 AND VD.VD_AC_CODE = @AcCodeBank2               THEN 'Bank2'
                WHEN @AllBanks = 0 AND VD.VD_AC_CODE = @AcCodeBank3               THEN 'Bank3'
                WHEN @AllBanks = 1 AND EXISTS (
                    SELECT 1 FROM Finance.BANK BK WHERE BK.B_AC_CODE = VD.VD_AC_CODE
                ) THEN 'Bank1'
                ELSE NULL
            END AS BookType
        FROM Finance.VOUCHER_DETAIL VD
        WHERE VD.VD_SR_NO = 1
          AND (
                VD.VD_AC_CODE = @CashAccountCode
            OR  (@AllBanks = 0 AND (VD.VD_AC_CODE = @AcCodeBank1 OR VD.VD_AC_CODE = @AcCodeBank2 OR VD.VD_AC_CODE = @AcCodeBank3))
            OR  (@AllBanks = 1 AND EXISTS (SELECT 1 FROM Finance.BANK BK WHERE BK.B_AC_CODE = VD.VD_AC_CODE))
          )
    )
    SELECT
        CBV.BookType,
        VD.VD_TYPE          AS VType,
        VD.VD_NUMBER        AS VNumber,
        V.V_DATE            AS VDate,
        VD.VD_AC_CODE       AS AcCode,
        A.A_NAME            AS AcName,
        COALESCE(NULLIF(VD.VD_NARR1, N''), V.V_NARRATION) AS Narration,
        CAST(CASE WHEN VD.VD_DB_CR = 1 THEN 0 ELSE 1 END AS BIT) AS DbCr,
        VD.VD_AMOUNT        AS Amount
    FROM   Finance.VOUCHER_DETAIL VD
    INNER  JOIN Finance.VOUCHER V
           ON  V.V_DATAPERIOD = VD.VD_DATAPERIOD
           -- AND V.V_COMPANY_CODE = VD.VD_COMPANY_CODE
           AND V.V_TYPE       = VD.VD_TYPE
           AND V.V_NUMBER     = VD.VD_NUMBER
    INNER  JOIN CashBankVouchers CBV
           ON  CBV.VD_DATAPERIOD = VD.VD_DATAPERIOD
           -- AND CBV.VD_COMPANY_CODE = VD.VD_COMPANY_CODE
           AND CBV.VD_TYPE       = VD.VD_TYPE
           AND CBV.VD_NUMBER     = VD.VD_NUMBER
    LEFT   JOIN Finance.ACCOUNTS A ON A.A_CODE = VD.VD_AC_CODE
    WHERE  V.V_DATE BETWEEN @FromDate AND @ToDate
      AND  (@PostedOnly = 0 OR V.V_POST IS NOT NULL AND V.V_POST <> N'')
      AND  VD.VD_SR_NO <> 1
      AND  CBV.BookType IS NOT NULL
      AND  (@ShowContra = 1 OR VD.VD_AC_CODE <> @CashAccountCode)
    ORDER  BY V.V_DATE, CBV.BookType, VD.VD_TYPE, VD.VD_NUMBER, VD.VD_SR_NO;
END
GO