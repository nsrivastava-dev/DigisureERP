USE [DigisureERP_Dev]
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_UpdateVoucher]    Script Date: 15/10/2026 11:51:13 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_UpdateVoucher]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[VoucherEntry_UpdateVoucher]
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_SaveVoucher]    Script Date: 15/10/2026 11:51:13 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_SaveVoucher]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[VoucherEntry_SaveVoucher]
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_SaveVoucher]    Script Date: 15/10/2026 11:51:13 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [Finance].[VoucherEntry_SaveVoucher]
(
    @DataPeriod       SMALLINT,
    @VoucherType      NVARCHAR(2),
    @VoucherNumber    INT,
    @VoucherDate      DATETIME,
    @TransactionType  INT,
    @UserInitials     NVARCHAR(3),
    @MasterNarration  NVARCHAR(3000),
    @LineItems        [Finance].[VoucherEntryLineItemType] READONLY,
    @IsEdit           BIT = 0
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @FinincalYear INT;
        SELECT @FinincalYear = Finance FROM FinancialYear WHERE FinancialYearId = @DataPeriod;

        DECLARE @EffDataPeriod INT = CASE WHEN @IsEdit = 1 THEN @DataPeriod ELSE @FinincalYear END;

        IF @IsEdit = 1
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM Finance.VOUCHER
                           WHERE V_DATAPERIOD = @DataPeriod AND V_TYPE = @VoucherType AND V_NUMBER = @VoucherNumber)
                THROW 50001, 'Voucher not found in the current data period, so it cannot be edited.', 1;

            UPDATE Finance.VOUCHER
            SET V_DATE = @VoucherDate, V_TRANSACTION = @TransactionType, V_NARRATION = @MasterNarration
            WHERE V_DATAPERIOD = @DataPeriod AND V_TYPE = @VoucherType AND V_NUMBER = @VoucherNumber;

            -- Changed: Old tagging  (aggregate)
            UPDATE B
            SET B.VD_BILL_VCH_AMOUNT = ISNULL(B.VD_BILL_VCH_AMOUNT, 0) - X.Amt
            FROM Finance.VOUCHER_DETAIL B
            INNER JOIN (
                SELECT VD_BILL_VCH_DATAPERIOD AS Dp, VD_BILL_VCH_TYPE AS Tp,
                       VD_BILL_VCH_NUMBER AS Nm, VD_BILL_VCH_SRNO AS Sr,
                       SUM(ISNULL(VD_BILL_VCH_AMOUNT, 0)) AS Amt
                FROM Finance.VOUCHER_DETAIL
                WHERE VD_DATAPERIOD = @DataPeriod AND VD_TYPE = @VoucherType
                  AND VD_NUMBER = @VoucherNumber AND VD_BILL_VCH_NUMBER IS NOT NULL
                GROUP BY VD_BILL_VCH_DATAPERIOD, VD_BILL_VCH_TYPE, VD_BILL_VCH_NUMBER, VD_BILL_VCH_SRNO
            ) X ON B.VD_DATAPERIOD = X.Dp AND B.VD_TYPE = X.Tp
               AND B.VD_NUMBER = X.Nm AND B.VD_SR_NO = X.Sr;

            DELETE FROM Finance.VOUCHER_DETAIL
            WHERE VD_DATAPERIOD = @DataPeriod AND VD_TYPE = @VoucherType AND VD_NUMBER = @VoucherNumber;
        END
        ELSE
        BEGIN
            INSERT INTO Finance.VOUCHER (V_DATAPERIOD, V_TYPE, V_NUMBER, V_DATE, V_TRANSACTION, V_ENTRY, V_NARRATION, V_P_TYPE, V_ENCLS)
            VALUES (@FinincalYear, @VoucherType, @VoucherNumber, @VoucherDate, @TransactionType, @UserInitials, @MasterNarration, 1, 0);
        END;

        INSERT INTO Finance.VOUCHER_DETAIL (
            VD_DATAPERIOD, VD_TYPE, VD_NUMBER, VD_SR_NO, VD_AC_CODE,
            VD_AMOUNT, VD_DB_CR, VD_NARR1, VD_NARR2, VD_NARR3,
            VD_CC_DETAIL, VD_CC_CODE, VD_CHQ_NO, VD_CHQ_DATE, VD_CHQ_NAME,
            VD_REF_NO, VD_REF_DATE, VD_RCPT_NO, VD_RCPT_DATE,
            VD_BILLNO, VD_BILLDATE, VD_DUEDATE, VD_PONO, VD_PODATE,
            VD_QTY, VD_TAG,
            VD_BILL_VCH_TYPE, VD_BILL_VCH_NUMBER, VD_BILL_VCH_SRNO, VD_BILL_VCH_DATAPERIOD,
            VD_BILL_VCH_AMOUNT
        )
        SELECT
            @EffDataPeriod, @VoucherType, @VoucherNumber,
            SerialNo, AccountCode, Amount, DbCrBit,
            Narration1, Narration2, Narration3,
            CostCentreDetail, CostCentreCode, ChequeNo, ChequeDate, ChequeName,
            RefNo, RefDate, ReceiptNo, ReceiptDate,
            BillNo, BillDate, DueDate, PONo, PODate,
            Quantity, Tag,
            BillVchType, BillVchNumber, BillVchSrNo, BillVchDataPeriod,
            CASE WHEN BillVchNumber IS NOT NULL THEN Amount END
        FROM @LineItems;

        -- Changed: New tagging (aggregate)
        UPDATE B
        SET B.VD_BILL_VCH_AMOUNT = ISNULL(B.VD_BILL_VCH_AMOUNT, 0) + X.Amt
        FROM Finance.VOUCHER_DETAIL B
        INNER JOIN (
            SELECT BillVchDataPeriod, BillVchType, BillVchNumber, BillVchSrNo, SUM(Amount) AS Amt
            FROM @LineItems
            WHERE BillVchNumber IS NOT NULL
            GROUP BY BillVchDataPeriod, BillVchType, BillVchNumber, BillVchSrNo
        ) X ON B.VD_DATAPERIOD = X.BillVchDataPeriod AND B.VD_TYPE = X.BillVchType
           AND B.VD_NUMBER = X.BillVchNumber AND B.VD_SR_NO = X.BillVchSrNo;

        UPDATE Finance.VOUCHER_TYPE
        SET VT_L_NUMBER = @VoucherNumber
        WHERE VT_CODE = @VoucherType AND (VT_L_NUMBER IS NULL OR VT_L_NUMBER < @VoucherNumber);

        DECLARE @MaxRcptNo INT;
        SELECT @MaxRcptNo = ISNULL(MAX(ReceiptNo), 0) FROM @LineItems;
        IF @MaxRcptNo > 0
            UPDATE Finance.CONTROL SET CN_L_RCPT_NO = @MaxRcptNo WHERE CN_L_RCPT_NO < @MaxRcptNo;

        COMMIT TRANSACTION;

        SELECT CAST(1 AS BIT) AS Success, @VoucherType AS VoucherType, @VoucherNumber AS VoucherNumber,
               CONCAT('Voucher ', @VoucherType, '-', @VoucherNumber,
                      CASE WHEN @IsEdit = 1 THEN ' updated successfully!' ELSE ' saved successfully!' END) AS Message;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_UpdateVoucher]    Script Date: 15/10/2026 11:51:13 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [Finance].[VoucherEntry_UpdateVoucher]
(
    @DataPeriod      INT,
    @VoucherType     NVARCHAR(2),
    @VoucherNumber   INT,
    @VoucherDate     DATETIME,
    @TransactionType INT,
    @UserInitials    NVARCHAR(3),
    @MasterNarration NVARCHAR(3000),
    @LineItems       [Finance].[VoucherEntryLineItemType] READONLY
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM Finance.VOUCHER
                       WHERE V_DATAPERIOD = @DataPeriod AND V_TYPE = @VoucherType AND V_NUMBER = @VoucherNumber)
            THROW 50001, 'Voucher not found for the given data period.', 1;

        UPDATE Finance.VOUCHER
        SET V_DATE = @VoucherDate, V_TRANSACTION = @TransactionType, V_NARRATION = @MasterNarration
        WHERE V_DATAPERIOD = @DataPeriod AND V_TYPE = @VoucherType AND V_NUMBER = @VoucherNumber;

        -- Changed: Old tagging  (aggregate)
        UPDATE B
        SET B.VD_BILL_VCH_AMOUNT = ISNULL(B.VD_BILL_VCH_AMOUNT, 0) - X.Amt
        FROM Finance.VOUCHER_DETAIL B
        INNER JOIN (
            SELECT VD_BILL_VCH_DATAPERIOD AS Dp, VD_BILL_VCH_TYPE AS Tp,
                   VD_BILL_VCH_NUMBER AS Nm, VD_BILL_VCH_SRNO AS Sr,
                   SUM(ISNULL(VD_BILL_VCH_AMOUNT, 0)) AS Amt
            FROM Finance.VOUCHER_DETAIL
            WHERE VD_DATAPERIOD = @DataPeriod AND VD_TYPE = @VoucherType
              AND VD_NUMBER = @VoucherNumber AND VD_BILL_VCH_NUMBER IS NOT NULL
            GROUP BY VD_BILL_VCH_DATAPERIOD, VD_BILL_VCH_TYPE, VD_BILL_VCH_NUMBER, VD_BILL_VCH_SRNO
        ) X ON B.VD_DATAPERIOD = X.Dp AND B.VD_TYPE = X.Tp
           AND B.VD_NUMBER = X.Nm AND B.VD_SR_NO = X.Sr;

        DELETE FROM Finance.VOUCHER_DETAIL
        WHERE VD_DATAPERIOD = @DataPeriod AND VD_TYPE = @VoucherType AND VD_NUMBER = @VoucherNumber;

        INSERT INTO Finance.VOUCHER_DETAIL (
            VD_DATAPERIOD, VD_TYPE, VD_NUMBER, VD_SR_NO, VD_AC_CODE,
            VD_AMOUNT, VD_DB_CR, VD_NARR1, VD_NARR2, VD_NARR3,
            VD_CC_DETAIL, VD_CC_CODE, VD_CHQ_NO, VD_CHQ_DATE, VD_CHQ_NAME,
            VD_REF_NO, VD_REF_DATE, VD_RCPT_NO, VD_RCPT_DATE,
            VD_BILLNO, VD_BILLDATE, VD_DUEDATE, VD_PONO, VD_PODATE,
            VD_QTY, VD_TAG,
            VD_BILL_VCH_TYPE, VD_BILL_VCH_NUMBER, VD_BILL_VCH_SRNO, VD_BILL_VCH_DATAPERIOD,
            VD_BILL_VCH_AMOUNT
        )
        SELECT @DataPeriod, @VoucherType, @VoucherNumber,
               SerialNo, AccountCode, Amount, DbCrBit,
               Narration1, Narration2, Narration3,
               CostCentreDetail, CostCentreCode, ChequeNo, ChequeDate, ChequeName,
               RefNo, RefDate, ReceiptNo, ReceiptDate,
               BillNo, BillDate, DueDate, PONo, PODate,
               Quantity, Tag,
               BillVchType, BillVchNumber, BillVchSrNo, BillVchDataPeriod,
               CASE WHEN BillVchNumber IS NOT NULL THEN Amount END
        FROM @LineItems;

        -- Changed: new tagging (aggregate)
        UPDATE B
        SET B.VD_BILL_VCH_AMOUNT = ISNULL(B.VD_BILL_VCH_AMOUNT, 0) + X.Amt
        FROM Finance.VOUCHER_DETAIL B
        INNER JOIN (
            SELECT BillVchDataPeriod, BillVchType, BillVchNumber, BillVchSrNo, SUM(Amount) AS Amt
            FROM @LineItems
            WHERE BillVchNumber IS NOT NULL
            GROUP BY BillVchDataPeriod, BillVchType, BillVchNumber, BillVchSrNo
        ) X ON B.VD_DATAPERIOD = X.BillVchDataPeriod AND B.VD_TYPE = X.BillVchType
           AND B.VD_NUMBER = X.BillVchNumber AND B.VD_SR_NO = X.BillVchSrNo;

        DECLARE @MaxRcptNo INT;
        SELECT @MaxRcptNo = ISNULL(MAX(ReceiptNo), 0) FROM @LineItems;
        IF @MaxRcptNo > 0
            UPDATE Finance.CONTROL SET CN_L_RCPT_NO = @MaxRcptNo WHERE CN_L_RCPT_NO < @MaxRcptNo;

        COMMIT TRANSACTION;

        SELECT CAST(1 AS BIT) AS Success, @VoucherType AS VoucherType, @VoucherNumber AS VoucherNumber,
               CONCAT('Voucher ', @VoucherType, '-', @VoucherNumber, ' updated successfully!') AS Message;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO
