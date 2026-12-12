USE [DigisureERP_Dev]
GO
-- ============================================================
-- Bank Reconciliation – All Scripts
-- TagType values:
--   0  = Unmatched
--   1  = By Cheque/Amount
--   2  = By Cheque/Amount With Multiple Voucher
--   3  = By Same Date Clubbed Voucher Amount
--   4  = By Same Date Amount (Where Cheque No. Is Null)
--   5  = By Same Date Amount
--   6  = By Cheque Date Amount (Where Cheque No. Is Null)
--   7  = By Cheque Date Amount
--   8  = By Clubbed Voucher Amount
--   9  = By Amount (Where Cheque No. Is Null)
--   10 = By Amount
--   11 = By Manual
-- ============================================================

-- ─────────────────────────────────────────────────────────────
-- 1. TVP for manual-tag voucher lines
-- ─────────────────────────────────────────────────────────────
IF EXISTS (SELECT 1 FROM sys.types WHERE name = 'BankRecoManualTagType' AND is_table_type = 1)
    DROP TYPE [Finance].[BankRecoManualTagType];
GO
CREATE TYPE [Finance].[BankRecoManualTagType] AS TABLE
(
    VD_TYPE       NVARCHAR(5)  NOT NULL,
    VD_NUMBER     BIGINT       NOT NULL,
    VD_SR_NO      INT          NOT NULL,
    VD_DATAPERIOD INT          NOT NULL
);
GO

-- ─────────────────────────────────────────────────────────────
-- 2. Auto Process
-- ─────────────────────────────────────────────────────────────
IF OBJECT_ID('[Finance].[BankReconciliation_AutoProcess]', 'P') IS NOT NULL
    DROP PROCEDURE [Finance].[BankReconciliation_AutoProcess];
GO
-- ======================================================================
-- AUTHOR       : DigisureERP
-- CREATE DATE  : 27 Oct 2026
-- DESCRIPTION  : Auto-reconciles untagged bank statement entries against
--                voucher detail lines using up to 10 match strategies.
--                @MatchTypes is a bitmask (bit 0 = strategy 0, etc.)
-- ======================================================================
CREATE OR ALTER PROCEDURE [Finance].[BankReconciliation_AutoProcess]
    @BsBank      INT,
    @AccountCode NVARCHAR(20),
    @AsOnDate    DATE,
    @FromDate    DATE,
    @ToDate      DATE,
    @PostedOnly  BIT  = 0,
    @ShowContra  BIT  = 0,
    @MatchTypes  INT  = 1023
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;
    BEGIN TRY

        -- ── Temp table mirrors VB6 #1 (TempFileName = "1") ──────────────
        CREATE TABLE #VLines (
            V_TYPE         NVARCHAR(5)    NULL,
            V_NUMBER       BIGINT         NULL,
            VD_SR_NO       INT            NULL,
            V_DATAPERIOD   INT            NULL,
            V_DATE         DATE           NULL,
            VD_DB_CR       BIT            NULL,
            VD_AMOUNT      DECIMAL(18,4)  NULL,
            VD_CHQ_NO      NVARCHAR(30)   NULL,
            VD_CHQ_DATE    DATE           NULL,
            VD_TAG         INT            NULL,
            VD_BANK_CODE   INT            NULL,
            VD_BANK_DATE   DATE           NULL,
            VD_BANK_SERIAL INT            NULL
        );

        INSERT INTO #VLines (V_TYPE, V_NUMBER, VD_SR_NO, V_DATAPERIOD, V_DATE,
                             VD_DB_CR, VD_AMOUNT, VD_CHQ_NO, VD_CHQ_DATE,
                             VD_TAG, VD_BANK_CODE, VD_BANK_DATE, VD_BANK_SERIAL)
        SELECT
            VD.VD_TYPE, VD.VD_NUMBER, VD.VD_SR_NO, V.V_DATAPERIOD, V.V_DATE,
            ISNULL(VD.VD_DB_CR, 0), VD.VD_AMOUNT, VD.VD_CHQ_NO, VD.VD_CHQ_DATE,
            VD.VD_TAG, VD.VD_BANK_CODE, VD.VD_BANK_DATE, VD.VD_BANK_SERIAL
        FROM Finance.VOUCHER_DETAIL VD
        INNER JOIN Finance.VOUCHER V
            ON  V.V_TYPE       = VD.VD_TYPE
            AND V.V_NUMBER     = VD.VD_NUMBER
            AND V.V_DATAPERIOD = VD.VD_DATAPERIOD
        WHERE EXISTS (
            SELECT 1 FROM Finance.VOUCHER_DETAIL VDB
            WHERE VDB.VD_TYPE       = VD.VD_TYPE
              AND VDB.VD_NUMBER     = VD.VD_NUMBER
              AND VDB.VD_DATAPERIOD = VD.VD_DATAPERIOD
              AND VDB.VD_AC_CODE    = @AccountCode
              AND VDB.VD_SR_NO     <> VD.VD_SR_NO
        )
        AND ISNULL(VD.VD_CONTRA, 0) = CASE WHEN @ShowContra = 1 THEN ISNULL(VD.VD_CONTRA,0) ELSE 0 END
        AND (VD.VD_TAG IS NULL OR VD.VD_TAG = 0)
        AND VD.VD_BANK_CODE   IS NULL
        AND VD.VD_BANK_DATE   IS NULL
        AND VD.VD_BANK_SERIAL IS NULL
        AND V.V_DATE BETWEEN @FromDate AND @ToDate
        AND (@PostedOnly = 0 OR ISNULL(V.V_POST, 0) = 1);

        -- ── Cursor over untagged Bank Statement rows ─────────────────────
        DECLARE @TotalProcessed INT = 0, @TotalMatched INT = 0;
        DECLARE @BsDate   DATE, @BsSrNo INT, @BsDbCr BIT,
                @BsAmount DECIMAL(18,4), @BsChqNo NVARCHAR(30);
        DECLARE @MatchCode INT;
        DECLARE @VType NVARCHAR(5), @VNumber BIGINT, @VdSrNo INT, @VDataperiod INT;
        DECLARE @Matched BIT, @RowsAffected INT;
        DECLARE @ExpSum DECIMAL(18,4), @ActSum DECIMAL(18,4);

        DECLARE bsCur CURSOR LOCAL FAST_FORWARD FOR
        SELECT BS_DATE, BS_SR_NO, ISNULL(BS_DB_CR, 0), BS_AMOUNT, BS_CHQ_NO
        FROM Finance.BANK_STATEMENT
        WHERE BS_BANK = @BsBank
          AND BS_DATE <= @AsOnDate
          AND (BS_TAG IS NULL OR BS_TAG = 0)
          AND ISNULL(BS_CONTRA, 0) = 0
        ORDER BY BS_DATE, BS_SR_NO;

        OPEN bsCur;
        FETCH NEXT FROM bsCur INTO @BsDate, @BsSrNo, @BsDbCr, @BsAmount, @BsChqNo;

        WHILE @@FETCH_STATUS = 0
        BEGIN
            SET @TotalProcessed += 1;
            SET @Matched = 0;
            SET @MatchCode = NULL;
            SET @VType = NULL; SET @VNumber = NULL; SET @VdSrNo = NULL; SET @VDataperiod = NULL;

            BEGIN TRANSACTION;
            BEGIN TRY

            -- ── 0: By Cheque/Amount ─────────────────────────────────────
            IF @Matched = 0 AND (@MatchTypes & 1) > 0 AND @BsChqNo IS NOT NULL
            BEGIN
                SELECT TOP 1 @VType=V_TYPE, @VNumber=V_NUMBER, @VdSrNo=VD_SR_NO, @VDataperiod=V_DATAPERIOD
                FROM #VLines
                WHERE (VD_TAG IS NULL OR VD_TAG=0) AND VD_DB_CR=@BsDbCr
                  AND VD_CHQ_NO=@BsChqNo AND VD_AMOUNT=@BsAmount
                ORDER BY V_DATE, V_TYPE, V_DATAPERIOD, V_NUMBER, VD_SR_NO;
                IF @VType IS NOT NULL
                BEGIN
                    SET @MatchCode = 1;
                    UPDATE Finance.VOUCHER_DETAIL
                    SET VD_TAG=@MatchCode, VD_BANK_CODE=@BsBank, VD_BANK_DATE=@BsDate, VD_BANK_SERIAL=@BsSrNo
                    WHERE VD_TYPE=@VType AND VD_NUMBER=@VNumber AND VD_SR_NO=@VdSrNo
                      AND VD_DATAPERIOD=@VDataperiod AND VD_TAG IS NULL;
                    SET @RowsAffected = @@ROWCOUNT;
                    IF @RowsAffected > 0
                    BEGIN
                        UPDATE #VLines SET VD_TAG=@MatchCode, VD_BANK_CODE=@BsBank, VD_BANK_DATE=@BsDate, VD_BANK_SERIAL=@BsSrNo
                        WHERE V_TYPE=@VType AND V_NUMBER=@VNumber AND VD_SR_NO=@VdSrNo AND V_DATAPERIOD=@VDataperiod;
                        UPDATE Finance.BANK_STATEMENT SET BS_TAG=@MatchCode
                        WHERE BS_BANK=@BsBank AND BS_DATE=@BsDate AND BS_SR_NO=@BsSrNo;
                        SET @Matched = 1;
                    END
                END
            END

            -- ── 1: By Cheque/Amount With Multiple Voucher ───────────────
            IF @Matched = 0 AND (@MatchTypes & 2) > 0 AND @BsChqNo IS NOT NULL
            BEGIN
                SET @ExpSum = CASE WHEN @BsDbCr=0 THEN @BsAmount ELSE -@BsAmount END;
                SELECT @ActSum = SUM(CASE WHEN VD_DB_CR=0 THEN VD_AMOUNT ELSE -VD_AMOUNT END)
                FROM #VLines WHERE (VD_TAG IS NULL OR VD_TAG=0) AND VD_CHQ_NO=@BsChqNo;
                IF ISNULL(@ActSum,0) = @ExpSum AND @ActSum IS NOT NULL
                BEGIN
                    SET @MatchCode = 2;
                    DECLARE c1 CURSOR LOCAL FAST_FORWARD FOR
                        SELECT V_TYPE,V_NUMBER,VD_SR_NO,V_DATAPERIOD FROM #VLines
                        WHERE (VD_TAG IS NULL OR VD_TAG=0) AND VD_CHQ_NO=@BsChqNo
                        ORDER BY V_DATE,V_TYPE,V_DATAPERIOD,V_NUMBER,VD_SR_NO;
                    OPEN c1;
                    FETCH NEXT FROM c1 INTO @VType,@VNumber,@VdSrNo,@VDataperiod;
                    WHILE @@FETCH_STATUS=0
                    BEGIN
                        UPDATE Finance.VOUCHER_DETAIL
                        SET VD_TAG=@MatchCode,VD_BANK_CODE=@BsBank,VD_BANK_DATE=@BsDate,VD_BANK_SERIAL=@BsSrNo
                        WHERE VD_TYPE=@VType AND VD_NUMBER=@VNumber AND VD_SR_NO=@VdSrNo
                          AND VD_DATAPERIOD=@VDataperiod AND VD_TAG IS NULL;
                        IF @@ROWCOUNT>0
                            UPDATE #VLines SET VD_TAG=@MatchCode,VD_BANK_CODE=@BsBank,VD_BANK_DATE=@BsDate,VD_BANK_SERIAL=@BsSrNo
                            WHERE V_TYPE=@VType AND V_NUMBER=@VNumber AND VD_SR_NO=@VdSrNo AND V_DATAPERIOD=@VDataperiod;
                        FETCH NEXT FROM c1 INTO @VType,@VNumber,@VdSrNo,@VDataperiod;
                    END
                    CLOSE c1; DEALLOCATE c1;
                    UPDATE Finance.BANK_STATEMENT SET BS_TAG=@MatchCode
                    WHERE BS_BANK=@BsBank AND BS_DATE=@BsDate AND BS_SR_NO=@BsSrNo;
                    SET @Matched = 1;
                END
            END

            -- ── 2: By Same Date Clubbed Voucher Amount ──────────────────
            IF @Matched = 0 AND (@MatchTypes & 4) > 0
            BEGIN
                SET @ExpSum = CASE WHEN @BsDbCr=0 THEN @BsAmount ELSE -@BsAmount END;
                SET @VType=NULL; SET @VNumber=NULL;
                SELECT TOP 1 @VType=V_TYPE, @VNumber=V_NUMBER
                FROM #VLines
                WHERE (VD_TAG IS NULL OR VD_TAG=0) AND V_DATE=@BsDate
                GROUP BY V_TYPE, V_NUMBER
                HAVING SUM(CASE WHEN VD_DB_CR=0 THEN VD_AMOUNT ELSE -VD_AMOUNT END) = @ExpSum
                ORDER BY V_TYPE, V_NUMBER;
                IF @VType IS NOT NULL
                BEGIN
                    SET @MatchCode = 3;
                    DECLARE c2 CURSOR LOCAL FAST_FORWARD FOR
                        SELECT V_TYPE,V_NUMBER,VD_SR_NO,V_DATAPERIOD FROM #VLines
                        WHERE V_TYPE=@VType AND V_NUMBER=@VNumber AND (VD_TAG IS NULL OR VD_TAG=0)
                        ORDER BY VD_SR_NO;
                    OPEN c2;
                    FETCH NEXT FROM c2 INTO @VType,@VNumber,@VdSrNo,@VDataperiod;
                    WHILE @@FETCH_STATUS=0
                    BEGIN
                        UPDATE Finance.VOUCHER_DETAIL
                        SET VD_TAG=@MatchCode,VD_BANK_CODE=@BsBank,VD_BANK_DATE=@BsDate,VD_BANK_SERIAL=@BsSrNo
                        WHERE VD_TYPE=@VType AND VD_NUMBER=@VNumber AND VD_SR_NO=@VdSrNo
                          AND VD_DATAPERIOD=@VDataperiod AND VD_TAG IS NULL;
                        IF @@ROWCOUNT>0
                            UPDATE #VLines SET VD_TAG=@MatchCode,VD_BANK_CODE=@BsBank,VD_BANK_DATE=@BsDate,VD_BANK_SERIAL=@BsSrNo
                            WHERE V_TYPE=@VType AND V_NUMBER=@VNumber AND VD_SR_NO=@VdSrNo AND V_DATAPERIOD=@VDataperiod;
                        FETCH NEXT FROM c2 INTO @VType,@VNumber,@VdSrNo,@VDataperiod;
                    END
                    CLOSE c2; DEALLOCATE c2;
                    UPDATE Finance.BANK_STATEMENT SET BS_TAG=@MatchCode
                    WHERE BS_BANK=@BsBank AND BS_DATE=@BsDate AND BS_SR_NO=@BsSrNo;
                    SET @Matched = 1;
                END
            END

            -- ── 3: By Same Date Amount (Where Cheque No. Is Null) ───────
            IF @Matched = 0 AND (@MatchTypes & 8) > 0
            BEGIN
                SET @VType=NULL;
                SELECT TOP 1 @VType=V_TYPE,@VNumber=V_NUMBER,@VdSrNo=VD_SR_NO,@VDataperiod=V_DATAPERIOD
                FROM #VLines
                WHERE (VD_TAG IS NULL OR VD_TAG=0) AND VD_DB_CR=@BsDbCr
                  AND V_DATE=@BsDate AND VD_CHQ_NO IS NULL AND VD_AMOUNT=@BsAmount
                ORDER BY V_DATE,V_TYPE,V_DATAPERIOD,V_NUMBER,VD_SR_NO;
                IF @VType IS NOT NULL
                BEGIN
                    SET @MatchCode = 4;
                    UPDATE Finance.VOUCHER_DETAIL
                    SET VD_TAG=@MatchCode,VD_BANK_CODE=@BsBank,VD_BANK_DATE=@BsDate,VD_BANK_SERIAL=@BsSrNo
                    WHERE VD_TYPE=@VType AND VD_NUMBER=@VNumber AND VD_SR_NO=@VdSrNo
                      AND VD_DATAPERIOD=@VDataperiod AND VD_TAG IS NULL;
                    IF @@ROWCOUNT>0
                    BEGIN
                        UPDATE #VLines SET VD_TAG=@MatchCode,VD_BANK_CODE=@BsBank,VD_BANK_DATE=@BsDate,VD_BANK_SERIAL=@BsSrNo
                        WHERE V_TYPE=@VType AND V_NUMBER=@VNumber AND VD_SR_NO=@VdSrNo AND V_DATAPERIOD=@VDataperiod;
                        UPDATE Finance.BANK_STATEMENT SET BS_TAG=@MatchCode
                        WHERE BS_BANK=@BsBank AND BS_DATE=@BsDate AND BS_SR_NO=@BsSrNo;
                        SET @Matched = 1;
                    END
                END
            END

            -- ── 4: By Same Date Amount ───────────────────────────────────
            IF @Matched = 0 AND (@MatchTypes & 16) > 0
            BEGIN
                SET @VType=NULL;
                SELECT TOP 1 @VType=V_TYPE,@VNumber=V_NUMBER,@VdSrNo=VD_SR_NO,@VDataperiod=V_DATAPERIOD
                FROM #VLines
                WHERE (VD_TAG IS NULL OR VD_TAG=0) AND VD_DB_CR=@BsDbCr
                  AND V_DATE=@BsDate AND VD_AMOUNT=@BsAmount
                ORDER BY V_DATE,V_TYPE,V_DATAPERIOD,V_NUMBER,VD_SR_NO;
                IF @VType IS NOT NULL
                BEGIN
                    SET @MatchCode = 5;
                    UPDATE Finance.VOUCHER_DETAIL
                    SET VD_TAG=@MatchCode,VD_BANK_CODE=@BsBank,VD_BANK_DATE=@BsDate,VD_BANK_SERIAL=@BsSrNo
                    WHERE VD_TYPE=@VType AND VD_NUMBER=@VNumber AND VD_SR_NO=@VdSrNo
                      AND VD_DATAPERIOD=@VDataperiod AND VD_TAG IS NULL;
                    IF @@ROWCOUNT>0
                    BEGIN
                        UPDATE #VLines SET VD_TAG=@MatchCode,VD_BANK_CODE=@BsBank,VD_BANK_DATE=@BsDate,VD_BANK_SERIAL=@BsSrNo
                        WHERE V_TYPE=@VType AND V_NUMBER=@VNumber AND VD_SR_NO=@VdSrNo AND V_DATAPERIOD=@VDataperiod;
                        UPDATE Finance.BANK_STATEMENT SET BS_TAG=@MatchCode
                        WHERE BS_BANK=@BsBank AND BS_DATE=@BsDate AND BS_SR_NO=@BsSrNo;
                        SET @Matched = 1;
                    END
                END
            END

            -- ── 5: By Cheque Date Amount (Where Cheque No. Is Null) ─────
            IF @Matched = 0 AND (@MatchTypes & 32) > 0
            BEGIN
                SET @VType=NULL;
                SELECT TOP 1 @VType=V_TYPE,@VNumber=V_NUMBER,@VdSrNo=VD_SR_NO,@VDataperiod=V_DATAPERIOD
                FROM #VLines
                WHERE (VD_TAG IS NULL OR VD_TAG=0) AND VD_DB_CR=@BsDbCr
                  AND VD_CHQ_DATE=@BsDate AND VD_CHQ_NO IS NULL AND VD_AMOUNT=@BsAmount
                ORDER BY V_DATE,V_TYPE,V_DATAPERIOD,V_NUMBER,VD_SR_NO;
                IF @VType IS NOT NULL
                BEGIN
                    SET @MatchCode = 6;
                    UPDATE Finance.VOUCHER_DETAIL
                    SET VD_TAG=@MatchCode,VD_BANK_CODE=@BsBank,VD_BANK_DATE=@BsDate,VD_BANK_SERIAL=@BsSrNo
                    WHERE VD_TYPE=@VType AND VD_NUMBER=@VNumber AND VD_SR_NO=@VdSrNo
                      AND VD_DATAPERIOD=@VDataperiod AND VD_TAG IS NULL;
                    IF @@ROWCOUNT>0
                    BEGIN
                        UPDATE #VLines SET VD_TAG=@MatchCode,VD_BANK_CODE=@BsBank,VD_BANK_DATE=@BsDate,VD_BANK_SERIAL=@BsSrNo
                        WHERE V_TYPE=@VType AND V_NUMBER=@VNumber AND VD_SR_NO=@VdSrNo AND V_DATAPERIOD=@VDataperiod;
                        UPDATE Finance.BANK_STATEMENT SET BS_TAG=@MatchCode
                        WHERE BS_BANK=@BsBank AND BS_DATE=@BsDate AND BS_SR_NO=@BsSrNo;
                        SET @Matched = 1;
                    END
                END
            END

            -- ── 6: By Cheque Date Amount ─────────────────────────────────
            IF @Matched = 0 AND (@MatchTypes & 64) > 0
            BEGIN
                SET @VType=NULL;
                SELECT TOP 1 @VType=V_TYPE,@VNumber=V_NUMBER,@VdSrNo=VD_SR_NO,@VDataperiod=V_DATAPERIOD
                FROM #VLines
                WHERE (VD_TAG IS NULL OR VD_TAG=0) AND VD_DB_CR=@BsDbCr
                  AND VD_CHQ_DATE=@BsDate AND VD_AMOUNT=@BsAmount
                ORDER BY V_DATE,V_TYPE,V_DATAPERIOD,V_NUMBER,VD_SR_NO;
                IF @VType IS NOT NULL
                BEGIN
                    SET @MatchCode = 7;
                    UPDATE Finance.VOUCHER_DETAIL
                    SET VD_TAG=@MatchCode,VD_BANK_CODE=@BsBank,VD_BANK_DATE=@BsDate,VD_BANK_SERIAL=@BsSrNo
                    WHERE VD_TYPE=@VType AND VD_NUMBER=@VNumber AND VD_SR_NO=@VdSrNo
                      AND VD_DATAPERIOD=@VDataperiod AND VD_TAG IS NULL;
                    IF @@ROWCOUNT>0
                    BEGIN
                        UPDATE #VLines SET VD_TAG=@MatchCode,VD_BANK_CODE=@BsBank,VD_BANK_DATE=@BsDate,VD_BANK_SERIAL=@BsSrNo
                        WHERE V_TYPE=@VType AND V_NUMBER=@VNumber AND VD_SR_NO=@VdSrNo AND V_DATAPERIOD=@VDataperiod;
                        UPDATE Finance.BANK_STATEMENT SET BS_TAG=@MatchCode
                        WHERE BS_BANK=@BsBank AND BS_DATE=@BsDate AND BS_SR_NO=@BsSrNo;
                        SET @Matched = 1;
                    END
                END
            END

            -- ── 7: By Clubbed Voucher Amount (any date) ──────────────────
            IF @Matched = 0 AND (@MatchTypes & 128) > 0
            BEGIN
                SET @ExpSum = CASE WHEN @BsDbCr=0 THEN @BsAmount ELSE -@BsAmount END;
                SET @VType=NULL; SET @VNumber=NULL;
                SELECT TOP 1 @VType=V_TYPE, @VNumber=V_NUMBER
                FROM #VLines
                WHERE (VD_TAG IS NULL OR VD_TAG=0)
                GROUP BY V_TYPE, V_NUMBER
                HAVING SUM(CASE WHEN VD_DB_CR=0 THEN VD_AMOUNT ELSE -VD_AMOUNT END) = @ExpSum
                ORDER BY V_TYPE, V_NUMBER;
                IF @VType IS NOT NULL
                BEGIN
                    SET @MatchCode = 8;
                    DECLARE c3 CURSOR LOCAL FAST_FORWARD FOR
                        SELECT V_TYPE,V_NUMBER,VD_SR_NO,V_DATAPERIOD FROM #VLines
                        WHERE V_TYPE=@VType AND V_NUMBER=@VNumber AND (VD_TAG IS NULL OR VD_TAG=0)
                        ORDER BY VD_SR_NO;
                    OPEN c3;
                    DECLARE @VType3 NVARCHAR(5),@VNumber3 BIGINT,@VdSrNo3 INT,@VDataperiod3 INT;
                    FETCH NEXT FROM c3 INTO @VType3,@VNumber3,@VdSrNo3,@VDataperiod3;
                    WHILE @@FETCH_STATUS=0
                    BEGIN
                        UPDATE Finance.VOUCHER_DETAIL
                        SET VD_TAG=@MatchCode,VD_BANK_CODE=@BsBank,VD_BANK_DATE=@BsDate,VD_BANK_SERIAL=@BsSrNo
                        WHERE VD_TYPE=@VType3 AND VD_NUMBER=@VNumber3 AND VD_SR_NO=@VdSrNo3
                          AND VD_DATAPERIOD=@VDataperiod3 AND VD_TAG IS NULL;
                        IF @@ROWCOUNT>0
                            UPDATE #VLines SET VD_TAG=@MatchCode,VD_BANK_CODE=@BsBank,VD_BANK_DATE=@BsDate,VD_BANK_SERIAL=@BsSrNo
                            WHERE V_TYPE=@VType3 AND V_NUMBER=@VNumber3 AND VD_SR_NO=@VdSrNo3 AND V_DATAPERIOD=@VDataperiod3;
                        FETCH NEXT FROM c3 INTO @VType3,@VNumber3,@VdSrNo3,@VDataperiod3;
                    END
                    CLOSE c3; DEALLOCATE c3;
                    UPDATE Finance.BANK_STATEMENT SET BS_TAG=@MatchCode
                    WHERE BS_BANK=@BsBank AND BS_DATE=@BsDate AND BS_SR_NO=@BsSrNo;
                    SET @Matched = 1;
                END
            END

            -- ── 8: By Amount (Where Cheque No. Is Null) ──────────────────
            IF @Matched = 0 AND (@MatchTypes & 256) > 0
            BEGIN
                SET @VType=NULL;
                SELECT TOP 1 @VType=V_TYPE,@VNumber=V_NUMBER,@VdSrNo=VD_SR_NO,@VDataperiod=V_DATAPERIOD
                FROM #VLines
                WHERE (VD_TAG IS NULL OR VD_TAG=0) AND VD_DB_CR=@BsDbCr
                  AND VD_CHQ_NO IS NULL AND VD_AMOUNT=@BsAmount
                ORDER BY V_DATE,V_TYPE,V_DATAPERIOD,V_NUMBER,VD_SR_NO;
                IF @VType IS NOT NULL
                BEGIN
                    SET @MatchCode = 9;
                    UPDATE Finance.VOUCHER_DETAIL
                    SET VD_TAG=@MatchCode,VD_BANK_CODE=@BsBank,VD_BANK_DATE=@BsDate,VD_BANK_SERIAL=@BsSrNo
                    WHERE VD_TYPE=@VType AND VD_NUMBER=@VNumber AND VD_SR_NO=@VdSrNo
                      AND VD_DATAPERIOD=@VDataperiod AND VD_TAG IS NULL;
                    IF @@ROWCOUNT>0
                    BEGIN
                        UPDATE #VLines SET VD_TAG=@MatchCode,VD_BANK_CODE=@BsBank,VD_BANK_DATE=@BsDate,VD_BANK_SERIAL=@BsSrNo
                        WHERE V_TYPE=@VType AND V_NUMBER=@VNumber AND VD_SR_NO=@VdSrNo AND V_DATAPERIOD=@VDataperiod;
                        UPDATE Finance.BANK_STATEMENT SET BS_TAG=@MatchCode
                        WHERE BS_BANK=@BsBank AND BS_DATE=@BsDate AND BS_SR_NO=@BsSrNo;
                        SET @Matched = 1;
                    END
                END
            END

            -- ── 9: By Amount ─────────────────────────────────────────────
            IF @Matched = 0 AND (@MatchTypes & 512) > 0
            BEGIN
                SET @VType=NULL;
                SELECT TOP 1 @VType=V_TYPE,@VNumber=V_NUMBER,@VdSrNo=VD_SR_NO,@VDataperiod=V_DATAPERIOD
                FROM #VLines
                WHERE (VD_TAG IS NULL OR VD_TAG=0) AND VD_DB_CR=@BsDbCr
                  AND VD_AMOUNT=@BsAmount
                ORDER BY V_DATE,V_TYPE,V_DATAPERIOD,V_NUMBER,VD_SR_NO;
                IF @VType IS NOT NULL
                BEGIN
                    SET @MatchCode = 10;
                    UPDATE Finance.VOUCHER_DETAIL
                    SET VD_TAG=@MatchCode,VD_BANK_CODE=@BsBank,VD_BANK_DATE=@BsDate,VD_BANK_SERIAL=@BsSrNo
                    WHERE VD_TYPE=@VType AND VD_NUMBER=@VNumber AND VD_SR_NO=@VdSrNo
                      AND VD_DATAPERIOD=@VDataperiod AND VD_TAG IS NULL;
                    IF @@ROWCOUNT>0
                    BEGIN
                        UPDATE #VLines SET VD_TAG=@MatchCode,VD_BANK_CODE=@BsBank,VD_BANK_DATE=@BsDate,VD_BANK_SERIAL=@BsSrNo
                        WHERE V_TYPE=@VType AND V_NUMBER=@VNumber AND VD_SR_NO=@VdSrNo AND V_DATAPERIOD=@VDataperiod;
                        UPDATE Finance.BANK_STATEMENT SET BS_TAG=@MatchCode
                        WHERE BS_BANK=@BsBank AND BS_DATE=@BsDate AND BS_SR_NO=@BsSrNo;
                        SET @Matched = 1;
                    END
                END
            END

            COMMIT TRANSACTION;
            IF @Matched = 1 SET @TotalMatched += 1;

            END TRY
            BEGIN CATCH
                IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
            END CATCH

            FETCH NEXT FROM bsCur INTO @BsDate, @BsSrNo, @BsDbCr, @BsAmount, @BsChqNo;
        END

        CLOSE bsCur; DEALLOCATE bsCur;
        DROP TABLE IF EXISTS #VLines;

        SELECT
            Success = 'TRUE',
            Message = CAST(@TotalMatched AS NVARCHAR(20)) + N' entries matched out of '
                    + CAST(@TotalProcessed AS NVARCHAR(20)) + N' processed.',
            Code = '200';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        SELECT Success = 'FALSE', Message = ERROR_MESSAGE(), Code = '500';
    END CATCH
END
GO

-- ─────────────────────────────────────────────────────────────
-- 3. Get Untagged Vouchers (for manual grid)
-- ─────────────────────────────────────────────────────────────
IF OBJECT_ID('[Finance].[BankReconciliation_GetVouchers]', 'P') IS NOT NULL
    DROP PROCEDURE [Finance].[BankReconciliation_GetVouchers];
GO
CREATE PROCEDURE [Finance].[BankReconciliation_GetVouchers]
    @BsBank      INT,
    @AccountCode NVARCHAR(20),
    @FromDate    DATE,
    @ToDate      DATE,
    @PostedOnly  BIT          = 0,
    @TagFilter   INT          = 2,   -- 0=All 1=Tagged 2=Untagged
    @ChequeMode  INT          = 0,   -- 0=All 1=Single 2=Range
    @ChequeSingle NVARCHAR(30) = NULL,
    @ChequeFrom  NVARCHAR(30) = NULL,
    @ChequeTo    NVARCHAR(30) = NULL,
    @OrderBy     INT          = 0    -- 0=Amount 1=ChequeNo 2=Date
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;
    BEGIN TRY
        SELECT
            VdType       = VD.VD_TYPE,
            VdNumber     = VD.VD_NUMBER,
            VdSrNo       = VD.VD_SR_NO,
            VdAcCode     = VD.VD_AC_CODE,
            VdAmount     = VD.VD_AMOUNT,
            VdDbCr       = ISNULL(VD.VD_DB_CR, 0),
            VdChqNo      = VD.VD_CHQ_NO,
            VDate        = V.V_DATE,
            VdTag        = VD.VD_TAG,
            VDataperiod  = V.V_DATAPERIOD
        FROM Finance.VOUCHER_DETAIL VD
        INNER JOIN Finance.VOUCHER V
            ON  V.V_TYPE       = VD.VD_TYPE
            AND V.V_NUMBER     = VD.VD_NUMBER
            AND V.V_DATAPERIOD = VD.VD_DATAPERIOD
        WHERE EXISTS (
            SELECT 1 FROM Finance.VOUCHER_DETAIL VDB
            WHERE VDB.VD_TYPE       = VD.VD_TYPE
              AND VDB.VD_NUMBER     = VD.VD_NUMBER
              AND VDB.VD_DATAPERIOD = VD.VD_DATAPERIOD
              AND VDB.VD_AC_CODE    = @AccountCode
              AND VDB.VD_SR_NO     <> VD.VD_SR_NO
        )
        AND ISNULL(VD.VD_CONTRA, 0) = 0
        AND V.V_DATE BETWEEN @FromDate AND @ToDate
        AND (@PostedOnly = 0 OR ISNULL(V.V_POST, 0) = 1)
        AND (@TagFilter = 0
             OR (@TagFilter = 1 AND VD.VD_TAG IS NOT NULL)
             OR (@TagFilter = 2 AND (VD.VD_TAG IS NULL OR VD.VD_TAG = 0))
            )
        AND (@ChequeMode = 0
             OR (@ChequeMode = 1 AND VD.VD_CHQ_NO = @ChequeSingle)
             OR (@ChequeMode = 2 AND VD.VD_CHQ_NO BETWEEN @ChequeFrom AND @ChequeTo)
            )
        ORDER BY
					 CASE WHEN @OrderBy = 0 THEN VD.VD_AMOUNT END,
					 CASE WHEN @OrderBy = 1 THEN VD.VD_CHQ_NO END,
					 CASE WHEN @OrderBy = 2 THEN V.V_DATE END;
    END TRY
    BEGIN CATCH
        SELECT Success='FALSE', Message=ERROR_MESSAGE(), Code='500';
    END CATCH
END
GO

-- ─────────────────────────────────────────────────────────────
-- 4. Get Untagged Bank Statement Entries (for manual grid)
-- ─────────────────────────────────────────────────────────────
IF OBJECT_ID('[Finance].[BankReconciliation_GetBankStatements]', 'P') IS NOT NULL
    DROP PROCEDURE [Finance].[BankReconciliation_GetBankStatements];
GO
CREATE PROCEDURE [Finance].[BankReconciliation_GetBankStatements]
    @BsBank      INT,
    @FromDate    DATE,
    @ToDate      DATE,
    @ChequeMode  INT          = 0,
    @ChequeSingle NVARCHAR(30) = NULL,
    @ChequeFrom  NVARCHAR(30) = NULL,
    @ChequeTo    NVARCHAR(30) = NULL,
    @OrderBy     INT          = 0    -- 0=Amount 1=ChequeNo 2=Date
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;
    BEGIN TRY
        SELECT
            BsDate  = CONVERT(NVARCHAR(12), BS_DATE, 103),
            BsSrNo  = BS_SR_NO,
            BsAmount= BS_AMOUNT,
            BsDbCr  = ISNULL(BS_DB_CR, 0),
            BsChqNo = BS_CHQ_NO,
            BsTag   = BS_TAG,
            BsDateRaw = BS_DATE
        FROM Finance.BANK_STATEMENT
        WHERE BS_BANK = @BsBank
          AND ISNULL(BS_CONTRA, 0) = 0
          AND BS_DATE BETWEEN @FromDate AND @ToDate
          AND (@ChequeMode = 0
               OR (@ChequeMode = 1 AND BS_CHQ_NO = @ChequeSingle)
               OR (@ChequeMode = 2 AND BS_CHQ_NO BETWEEN @ChequeFrom AND @ChequeTo)
              )
        ORDER BY
            CASE WHEN @OrderBy=0 THEN BS_AMOUNT END,
            CASE WHEN @OrderBy=1 THEN BS_CHQ_NO END,
            CASE WHEN @OrderBy=2THEN CONVERT(NVARCHAR(10),BS_DATE,120) END;
    END TRY
    BEGIN CATCH
        SELECT Success='FALSE', Message=ERROR_MESSAGE(), Code='500';
    END CATCH
END
GO

-- ─────────────────────────────────────────────────────────────
-- 5. Manual Tag
-- ─────────────────────────────────────────────────────────────
IF OBJECT_ID('[Finance].[BankReconciliation_ManualTag]', 'P') IS NOT NULL
    DROP PROCEDURE [Finance].[BankReconciliation_ManualTag];
GO
CREATE PROCEDURE [Finance].[BankReconciliation_ManualTag]
    @BsBank  INT,
    @BsDate  DATE,
    @BsSrNo  INT,
    @Lines   [Finance].[BankRecoManualTagType] READONLY
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;
    BEGIN TRY
        BEGIN TRANSACTION;

        -- Validate: at least one voucher line supplied
        IF NOT EXISTS (SELECT 1 FROM @Lines)
        BEGIN
            SELECT Success='FALSE', Message=N'No voucher lines selected.', Code='400';
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Validate: BS entry exists and is untagged
        IF NOT EXISTS (SELECT 1 FROM Finance.BANK_STATEMENT
                       WHERE BS_BANK=@BsBank AND BS_DATE=@BsDate AND BS_SR_NO=@BsSrNo
                         AND (BS_TAG IS NULL OR BS_TAG=0))
        BEGIN
            SELECT Success='FALSE', Message=N'Bank statement entry not found or already tagged.', Code='400';
            ROLLBACK TRANSACTION;
            RETURN;
        END

        DECLARE @BsDbCr  BIT, @BsAmount DECIMAL(18,4);
        SELECT @BsDbCr=ISNULL(BS_DB_CR,0), @BsAmount=BS_AMOUNT
        FROM Finance.BANK_STATEMENT
        WHERE BS_BANK=@BsBank AND BS_DATE=@BsDate AND BS_SR_NO=@BsSrNo;

        -- Validate: sum of voucher lines = BS amount (sign-aware)
        DECLARE @VchSum DECIMAL(18,4);
        SELECT @VchSum = SUM(CASE WHEN ISNULL(VD.VD_DB_CR,0)=0 THEN VD.VD_AMOUNT ELSE -VD.VD_AMOUNT END)
        FROM Finance.VOUCHER_DETAIL VD
        INNER JOIN @Lines L ON L.VD_TYPE=VD.VD_TYPE AND L.VD_NUMBER=VD.VD_NUMBER
                            AND L.VD_SR_NO=VD.VD_SR_NO AND L.VD_DATAPERIOD=VD.VD_DATAPERIOD;

        DECLARE @ExpSum DECIMAL(18,4) = CASE WHEN @BsDbCr=0 THEN @BsAmount ELSE -@BsAmount END;

        IF ABS(ISNULL(@VchSum,0)) <> ABS(@ExpSum)
        BEGIN
            SELECT Success='FALSE',
                   Message=N'Amount mismatch: voucher total ' + CAST(ISNULL(@VchSum,0) AS NVARCHAR(30))
                           + N' ≠ bank statement ' + CAST(@ExpSum AS NVARCHAR(30)) + N'.',
                   Code='400';
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Tag voucher lines
        UPDATE VD
        SET VD.VD_TAG          = 11,    -- ttMatchedByManually
            VD.VD_BANK_CODE    = @BsBank,
            VD.VD_BANK_DATE    = @BsDate,
            VD.VD_BANK_SERIAL  = @BsSrNo
        FROM Finance.VOUCHER_DETAIL VD
        INNER JOIN @Lines L ON L.VD_TYPE=VD.VD_TYPE AND L.VD_NUMBER=VD.VD_NUMBER
                            AND L.VD_SR_NO=VD.VD_SR_NO AND L.VD_DATAPERIOD=VD.VD_DATAPERIOD
        WHERE VD.VD_TAG IS NULL;

        -- Tag bank statement
        UPDATE Finance.BANK_STATEMENT
        SET BS_TAG = 11
        WHERE BS_BANK=@BsBank AND BS_DATE=@BsDate AND BS_SR_NO=@BsSrNo;

        COMMIT TRANSACTION;
        SELECT Success='TRUE', Message=N'Entries tagged successfully.', Code='200';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        SELECT Success='FALSE', Message=ERROR_MESSAGE(), Code='500';
    END CATCH
END
GO
