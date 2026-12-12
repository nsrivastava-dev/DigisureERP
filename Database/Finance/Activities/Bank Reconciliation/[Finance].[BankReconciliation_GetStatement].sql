USE [DigisureERP_Dev]
GO
-- ======================================================================
-- AUTHOR       : DigisureERP
-- CREATE DATE  : 27 Oct 2026
-- DESCRIPTION  : Bank Reconciliation Statement report.
--
-- Returns 7 result sets:
--   RS0-RS5 : Detail rows per SectionType (0-5)
--   RS6     : Summary balances (Book + Bank Opening/Closing)
--
-- SectionType:
--   0 = Matched   Cr-Bank / Dr-Book
--   1 = Matched   Dr-Bank / Cr-Book
--   2 = Unmatched Cr-Bank only
--   3 = Unmatched Dr-Bank only
--   4 = Unmatched Cr-Book only
--   5 = Unmatched Dr-Book only
-- ======================================================================
IF OBJECT_ID('[Finance].[BankReconciliation_GetStatement]', 'P') IS NOT NULL
    DROP PROCEDURE [Finance].[BankReconciliation_GetStatement];
GO
CREATE PROCEDURE [Finance].[BankReconciliation_GetStatement]
    @BsBank       INT,
    @AccountCode  NVARCHAR(20),
    @FromDate     DATE,
    @ToDate       DATE,
    @PostedOnly   BIT = 0,
    @ShowContra   BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    CREATE TABLE #VLines
    (
        VD_TYPE        NVARCHAR(5),
        VD_NUMBER      BIGINT,
        VD_SR_NO       INT,
        V_DATE         DATE,
        VD_AC_CODE     NVARCHAR(20),
        VD_AMOUNT      DECIMAL(18,2),
        VD_DB_CR       BIT,
        VD_CHQ_NO      NVARCHAR(20),
        VD_CHQ_NAME    NVARCHAR(100),
        VD_TAG         INT,
        VD_BANK_DATE   DATE,
        VD_BANK_SERIAL INT,
        VD_CONTRA      BIT,
        V_POSTED       BIT
    );

    INSERT INTO #VLines
    SELECT
        VD.VD_TYPE, VD.VD_NUMBER, VD.VD_SR_NO,
        V.V_DATE,   VD.VD_AC_CODE,
        VD.VD_AMOUNT, VD.VD_DB_CR,
        VD.VD_CHQ_NO, VD.VD_CHQ_NAME,
        VD.VD_TAG,
        VD.VD_BANK_DATE, VD.VD_BANK_SERIAL,
        VD.VD_CONTRA, V.V_POST
    FROM [Finance].[VOUCHER_DETAIL] VD
    INNER JOIN [Finance].[VOUCHER] V
           ON V.V_TYPE = VD.VD_TYPE AND V.V_NUMBER = VD.VD_NUMBER
    WHERE VD.VD_SR_NO > 1
      AND EXISTS (
            SELECT 1 FROM [Finance].[VOUCHER_DETAIL] VD2
             WHERE VD2.VD_TYPE   = VD.VD_TYPE
               AND VD2.VD_NUMBER = VD.VD_NUMBER
               AND VD2.VD_SR_NO  = 1
               AND VD2.VD_AC_CODE = @AccountCode
          )
      AND V.V_DATE BETWEEN @FromDate AND @ToDate
      AND (@PostedOnly = 0 OR V.V_POST = 1)
      AND (@ShowContra = 1 OR ISNULL(VD.VD_CONTRA, 0) = 0);

    -- RS0: Matched Cr-Bank / Dr-Book
    SELECT
        SectionType    = 0,
        BookDate       = VL.V_DATE,
        BookType       = VL.VD_TYPE,
        BookNumber     = VL.VD_NUMBER,
        BookSerial     = VL.VD_SR_NO,
        BookChequeNo   = VL.VD_CHQ_NO,
        BookChequeName = VL.VD_CHQ_NAME,
        BookDbCr       = VL.VD_DB_CR,
        BookAmount     = VL.VD_AMOUNT,
        Tag            = BS.BS_TAG,
        BankDate       = BS.BS_DATE,
        BankSerial     = BS.BS_SR_NO,
        BankChequeNo   = BS.BS_CHQ_NO,
        BankDbCr       = BS.BS_DB_CR,
        BankAmount     = BS.BS_AMOUNT,
        BankDesc       = BS.BS_DESCRIPTION
    FROM [Finance].[BANK_STATEMENT] BS
    FULL OUTER JOIN #VLines VL
           ON VL.VD_BANK_DATE = BS.BS_DATE AND VL.VD_BANK_SERIAL = BS.BS_SR_NO
    WHERE (BS.BS_BANK = @BsBank OR VL.VD_AC_CODE IS NULL)
      AND (BS.BS_DATE BETWEEN @FromDate AND @ToDate OR VL.V_DATE BETWEEN @FromDate AND @ToDate)
      AND (ISNULL(BS.BS_TAG, 0) <> 0 OR ISNULL(VL.VD_TAG, 0) <> 0)
      AND (ISNULL(BS.BS_CONTRA, 0) = 0 OR ISNULL(VL.VD_CONTRA, 0) = 0)
      AND (BS.BS_DB_CR = 1 OR BS.BS_DB_CR IS NULL)
    ORDER BY BS.BS_DATE, BS.BS_SR_NO, VL.V_DATE, VL.VD_TYPE, VL.VD_NUMBER, VL.VD_SR_NO;

    -- RS1: Matched Dr-Bank / Cr-Book
    SELECT
        SectionType    = 1,
        BookDate       = VL.V_DATE,
        BookType       = VL.VD_TYPE,
        BookNumber     = VL.VD_NUMBER,
        BookSerial     = VL.VD_SR_NO,
        BookChequeNo   = VL.VD_CHQ_NO,
        BookChequeName = VL.VD_CHQ_NAME,
        BookDbCr       = VL.VD_DB_CR,
        BookAmount     = VL.VD_AMOUNT,
        Tag            = BS.BS_TAG,
        BankDate       = BS.BS_DATE,
        BankSerial     = BS.BS_SR_NO,
        BankChequeNo   = BS.BS_CHQ_NO,
        BankDbCr       = BS.BS_DB_CR,
        BankAmount     = BS.BS_AMOUNT,
        BankDesc       = BS.BS_DESCRIPTION
    FROM [Finance].[BANK_STATEMENT] BS
    FULL OUTER JOIN #VLines VL
           ON VL.VD_BANK_DATE = BS.BS_DATE AND VL.VD_BANK_SERIAL = BS.BS_SR_NO
    WHERE BS.BS_BANK = @BsBank
      AND BS.BS_DATE BETWEEN @FromDate AND @ToDate
      AND BS.BS_TAG IS NOT NULL AND BS.BS_TAG <> 0
      AND (BS.BS_DB_CR IS NULL OR BS.BS_DB_CR = 0)
      AND ISNULL(BS.BS_CONTRA, 0) = 0
    ORDER BY BS.BS_DATE, BS.BS_SR_NO, VL.V_DATE, VL.VD_TYPE, VL.VD_NUMBER, VL.VD_SR_NO;

    -- RS2: Unmatched Cr-Bank only
    SELECT
        SectionType    = 2,
        BookDate       = CAST(NULL AS DATE),
        BookType       = CAST(NULL AS NVARCHAR(5)),
        BookNumber     = CAST(NULL AS BIGINT),
        BookSerial     = CAST(NULL AS INT),
        BookChequeNo   = CAST(NULL AS NVARCHAR(20)),
        BookChequeName = CAST(NULL AS NVARCHAR(100)),
        BookDbCr       = CAST(NULL AS BIT),
        BookAmount     = CAST(NULL AS DECIMAL(18,2)),
        Tag            = BS.BS_TAG,
        BankDate       = BS.BS_DATE,
        BankSerial     = BS.BS_SR_NO,
        BankChequeNo   = BS.BS_CHQ_NO,
        BankDbCr       = BS.BS_DB_CR,
        BankAmount     = BS.BS_AMOUNT,
        BankDesc       = BS.BS_DESCRIPTION
    FROM [Finance].[BANK_STATEMENT] BS
    WHERE BS.BS_BANK = @BsBank
      AND BS.BS_DATE <= @ToDate
      AND (BS.BS_TAG IS NULL OR BS.BS_TAG = 0)
      AND ISNULL(BS.BS_CONTRA, 0) = 0
      AND BS.BS_DB_CR = 1
    ORDER BY BS.BS_DATE, BS.BS_SR_NO;

    -- RS3: Unmatched Dr-Bank only
    SELECT
        SectionType    = 3,
        BookDate       = CAST(NULL AS DATE),
        BookType       = CAST(NULL AS NVARCHAR(5)),
        BookNumber     = CAST(NULL AS BIGINT),
        BookSerial     = CAST(NULL AS INT),
        BookChequeNo   = CAST(NULL AS NVARCHAR(20)),
        BookChequeName = CAST(NULL AS NVARCHAR(100)),
        BookDbCr       = CAST(NULL AS BIT),
        BookAmount     = CAST(NULL AS DECIMAL(18,2)),
        Tag            = BS.BS_TAG,
        BankDate       = BS.BS_DATE,
        BankSerial     = BS.BS_SR_NO,
        BankChequeNo   = BS.BS_CHQ_NO,
        BankDbCr       = BS.BS_DB_CR,
        BankAmount     = BS.BS_AMOUNT,
        BankDesc       = BS.BS_DESCRIPTION
    FROM [Finance].[BANK_STATEMENT] BS
    WHERE BS.BS_BANK = @BsBank
      AND BS.BS_DATE <= @ToDate
      AND (BS.BS_TAG IS NULL OR BS.BS_TAG = 0)
      AND ISNULL(BS.BS_CONTRA, 0) = 0
      AND (BS.BS_DB_CR IS NULL OR BS.BS_DB_CR = 0)
    ORDER BY BS.BS_DATE, BS.BS_SR_NO;

    -- RS4: Unmatched Cr-Book only
    SELECT
        SectionType    = 4,
        BookDate       = VL.V_DATE,
        BookType       = VL.VD_TYPE,
        BookNumber     = VL.VD_NUMBER,
        BookSerial     = VL.VD_SR_NO,
        BookChequeNo   = VL.VD_CHQ_NO,
        BookChequeName = VL.VD_CHQ_NAME,
        BookDbCr       = VL.VD_DB_CR,
        BookAmount     = VL.VD_AMOUNT,
        Tag            = VL.VD_TAG,
        BankDate       = CAST(NULL AS DATE),
        BankSerial     = CAST(NULL AS INT),
        BankChequeNo   = CAST(NULL AS NVARCHAR(20)),
        BankDbCr       = CAST(NULL AS BIT),
        BankAmount     = CAST(NULL AS DECIMAL(18,2)),
        BankDesc       = CAST(NULL AS NVARCHAR(200))
    FROM #VLines VL
    WHERE VL.V_DATE <= @ToDate
      AND (VL.VD_TAG IS NULL OR VL.VD_TAG = 0)
      AND (VL.VD_DB_CR IS NULL OR VL.VD_DB_CR = 0)
    ORDER BY VL.V_DATE, VL.VD_TYPE, VL.VD_NUMBER, VL.VD_SR_NO;

    -- RS5: Unmatched Dr-Book only
    SELECT
        SectionType    = 5,
        BookDate       = VL.V_DATE,
        BookType       = VL.VD_TYPE,
        BookNumber     = VL.VD_NUMBER,
        BookSerial     = VL.VD_SR_NO,
        BookChequeNo   = VL.VD_CHQ_NO,
        BookChequeName = VL.VD_CHQ_NAME,
        BookDbCr       = VL.VD_DB_CR,
        BookAmount     = VL.VD_AMOUNT,
        Tag            = VL.VD_TAG,
        BankDate       = CAST(NULL AS DATE),
        BankSerial     = CAST(NULL AS INT),
        BankChequeNo   = CAST(NULL AS NVARCHAR(20)),
        BankDbCr       = CAST(NULL AS BIT),
        BankAmount     = CAST(NULL AS DECIMAL(18,2)),
        BankDesc       = CAST(NULL AS NVARCHAR(200))
    FROM #VLines VL
    WHERE VL.V_DATE <= @ToDate
      AND (VL.VD_TAG IS NULL OR VL.VD_TAG = 0)
      AND VL.VD_DB_CR = 1
    ORDER BY VL.V_DATE, VL.VD_TYPE, VL.VD_NUMBER, VL.VD_SR_NO;

    -- RS6: Summary balances
    DECLARE @BookOpening DECIMAL(18,2), @BookClosing DECIMAL(18,2),
            @BankOpening DECIMAL(18,2), @BankClosing DECIMAL(18,2);

    SELECT @BookOpening = ISNULL(SUM(
                CASE WHEN VD.VD_DB_CR = 1 THEN VD.VD_AMOUNT ELSE -VD.VD_AMOUNT END), 0)
    FROM [Finance].[VOUCHER_DETAIL] VD
    INNER JOIN [Finance].[VOUCHER] V ON V.V_TYPE = VD.VD_TYPE AND V.V_NUMBER = VD.VD_NUMBER
    WHERE VD.VD_AC_CODE = @AccountCode AND VD.VD_SR_NO = 1
      AND V.V_DATE < @FromDate
      AND (@PostedOnly = 0 OR V.V_POST = 1)
      AND (@ShowContra = 1 OR ISNULL(VD.VD_CONTRA, 0) = 0);

    SELECT @BookClosing = ISNULL(SUM(
                CASE WHEN VD.VD_DB_CR = 1 THEN VD.VD_AMOUNT ELSE -VD.VD_AMOUNT END), 0)
    FROM [Finance].[VOUCHER_DETAIL] VD
    INNER JOIN [Finance].[VOUCHER] V ON V.V_TYPE = VD.VD_TYPE AND V.V_NUMBER = VD.VD_NUMBER
    WHERE VD.VD_AC_CODE = @AccountCode AND VD.VD_SR_NO = 1
      AND V.V_DATE <= @ToDate
      AND (@PostedOnly = 0 OR V.V_POST = 1)
      AND (@ShowContra = 1 OR ISNULL(VD.VD_CONTRA, 0) = 0);

    SELECT @BankOpening = ISNULL(SUM(
                CASE WHEN BS.BS_DB_CR = 0 THEN BS.BS_AMOUNT ELSE -BS.BS_AMOUNT END), 0)
    FROM [Finance].[BANK_STATEMENT] BS
    WHERE BS.BS_BANK = @BsBank AND BS.BS_DATE < @FromDate AND ISNULL(BS.BS_CONTRA, 0) = 0;

    SELECT @BankClosing = ISNULL(SUM(
                CASE WHEN BS.BS_DB_CR = 0 THEN BS.BS_AMOUNT ELSE -BS.BS_AMOUNT END), 0)
    FROM [Finance].[BANK_STATEMENT] BS
    WHERE BS.BS_BANK = @BsBank AND BS.BS_DATE <= @ToDate AND ISNULL(BS.BS_CONTRA, 0) = 0;

    SELECT BookOpeningBalance = @BookOpening,
           BookClosingBalance = @BookClosing,
           BankOpeningBalance = @BankOpening,
           BankClosingBalance = @BankClosing;

    DROP TABLE IF EXISTS #VLines;
END
GO
