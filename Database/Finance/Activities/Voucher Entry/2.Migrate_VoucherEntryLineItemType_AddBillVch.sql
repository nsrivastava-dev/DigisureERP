-- ============================================================
-- Migration: Add BillVch reference columns to VoucherEntryLineItemType
-- Drop and recreate the table type (SQL Server does not support ALTER TYPE).
-- The SPs that use it (VoucherEntry_SaveVoucher, VoucherEntry_UpdateVoucher)
-- are recreated below with the new columns in the INSERT.
-- Run this script once on the database.
-- ============================================================
USE [DigisureERP];
GO

-- Drop SPs that depend on the type BEFORE dropping the type
IF OBJECT_ID('[Finance].[VoucherEntry_SaveVoucher]', 'P') IS NOT NULL
    DROP PROCEDURE [Finance].[VoucherEntry_SaveVoucher];
GO

IF OBJECT_ID('[Finance].[VoucherEntry_UpdateVoucher]', 'P') IS NOT NULL
    DROP PROCEDURE [Finance].[VoucherEntry_UpdateVoucher];
GO

-- Drop and recreate the type
IF EXISTS (SELECT 1 FROM sys.types WHERE name = 'VoucherEntryLineItemType' AND schema_id = SCHEMA_ID('Finance'))
    DROP TYPE [Finance].[VoucherEntryLineItemType];
GO

CREATE TYPE [Finance].[VoucherEntryLineItemType] AS TABLE
(
    SerialNo        INT              NOT NULL,
    AccountCode     NVARCHAR(5)      NOT NULL,
    Amount          NUMERIC(18,2)    NOT NULL,
    DbCrBit         BIT              NULL,
    Narration1      NVARCHAR(50)     NULL,
    Narration2      NVARCHAR(50)     NULL,
    Narration3      NVARCHAR(50)     NULL,
    CostCentreDetail NVARCHAR(3)     NULL,
    CostCentreCode  SMALLINT         NULL,
    ChequeNo        NVARCHAR(30)     NULL,
    ChequeDate      DATETIME         NULL,
    ChequeName      NVARCHAR(50)     NULL,
    RefNo           INT              NULL,
    RefDate         DATETIME         NULL,
    ReceiptNo       INT              NULL,
    ReceiptDate     DATETIME         NULL,
    BillNo          NVARCHAR(30)     NULL,
    BillDate        DATETIME         NULL,
    DueDate         DATETIME         NULL,
    PONo            NVARCHAR(10)     NULL,
    PODate          DATETIME         NULL,
    Quantity        NUMERIC(18,2)    NULL,
    Tag             TINYINT          NULL,
    -- Bill voucher reference (populated when tagging a payment to a prior bill)
    BillVchType     NVARCHAR(2)      NULL,
    BillVchNumber   INT              NULL,
    BillVchSrNo     SMALLINT         NULL,
    BillVchDataPeriod SMALLINT       NULL
);
GO

-- Recreate SaveVoucher SP with the new columns
CREATE OR ALTER PROCEDURE [Finance].[VoucherEntry_SaveVoucher]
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

        IF @IsEdit = 1
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM Finance.VOUCHER
                           WHERE V_DATAPERIOD = @DataPeriod AND V_TYPE = @VoucherType AND V_NUMBER = @VoucherNumber)
                THROW 50001, 'Voucher not found in the current data period, so it cannot be edited.', 1;

            UPDATE Finance.VOUCHER
            SET V_DATE = @VoucherDate,
                V_TRANSACTION = @TransactionType,
                V_NARRATION = @MasterNarration
            WHERE V_DATAPERIOD = @DataPeriod AND V_TYPE = @VoucherType AND V_NUMBER = @VoucherNumber;

            DELETE FROM Finance.VOUCHER_DETAIL
            WHERE VD_DATAPERIOD = @DataPeriod AND VD_TYPE = @VoucherType AND VD_NUMBER = @VoucherNumber;
        END
        ELSE
        BEGIN
            INSERT INTO Finance.VOUCHER (
                V_DATAPERIOD, V_TYPE, V_NUMBER, V_DATE, V_TRANSACTION,
                V_ENTRY, V_NARRATION, V_P_TYPE, V_ENCLS
            ) VALUES (
                @DataPeriod, @VoucherType, @VoucherNumber, @VoucherDate, @TransactionType,
                @UserInitials, @MasterNarration, 1, 0
            );
        END;

        INSERT INTO Finance.VOUCHER_DETAIL (
            VD_DATAPERIOD, VD_TYPE, VD_NUMBER, VD_SR_NO, VD_AC_CODE,
            VD_AMOUNT, VD_DB_CR, VD_NARR1, VD_NARR2, VD_NARR3,
            VD_CC_DETAIL, VD_CC_CODE, VD_CHQ_NO, VD_CHQ_DATE, VD_CHQ_NAME,
            VD_REF_NO, VD_REF_DATE, VD_RCPT_NO, VD_RCPT_DATE,
            VD_BILLNO, VD_BILLDATE, VD_DUEDATE, VD_PONO, VD_PODATE,
            VD_QTY, VD_TAG,
            VD_BILL_VCH_TYPE, VD_BILL_VCH_NUMBER, VD_BILL_VCH_SRNO, VD_BILL_VCH_DATAPERIOD
        )
        SELECT
            @DataPeriod, @VoucherType, @VoucherNumber,
            SerialNo, AccountCode, Amount, DbCrBit,
            Narration1, Narration2, Narration3,
            CostCentreDetail, CostCentreCode, ChequeNo, ChequeDate, ChequeName,
            RefNo, RefDate, ReceiptNo, ReceiptDate,
            BillNo, BillDate, DueDate, PONo, PODate,
            Quantity, Tag,
            BillVchType, BillVchNumber, BillVchSrNo, BillVchDataPeriod
        FROM @LineItems;

        UPDATE Finance.VOUCHER_TYPE
        SET VT_L_NUMBER = @VoucherNumber
        WHERE VT_CODE = @VoucherType
          AND (VT_L_NUMBER IS NULL OR VT_L_NUMBER < @VoucherNumber);

        DECLARE @MaxRcptNo INT;
        SELECT @MaxRcptNo = ISNULL(MAX(ReceiptNo), 0) FROM @LineItems;

        IF @MaxRcptNo > 0
        BEGIN
            UPDATE Finance.CONTROL
            SET CN_L_RCPT_NO = @MaxRcptNo
            WHERE CN_L_RCPT_NO < @MaxRcptNo;
        END;

        COMMIT TRANSACTION;

        SELECT
            CAST(1 AS BIT) AS Success,
            @VoucherType AS VoucherType,
            @VoucherNumber AS VoucherNumber,
            CONCAT('Voucher ', @VoucherType, '-', @VoucherNumber,
                   CASE WHEN @IsEdit = 1 THEN ' updated successfully!' ELSE ' saved successfully!' END) AS Message;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO
