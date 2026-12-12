USE [DigisureERP]
GO

/****** Object:  StoredProcedure [Finance].[VoucherEntry_SaveVoucher]    Script Date: 14-10-2026 13:53:07 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- Step 6d: SaveVoucher WITH BillVch columns (authoritative version from 2.Migrate...)
CREATE OR ALTER   PROCEDURE [Finance].[VoucherEntry_SaveVoucher]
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
            SET V_DATE = @VoucherDate, V_TRANSACTION = @TransactionType, V_NARRATION = @MasterNarration
            WHERE V_DATAPERIOD = @DataPeriod AND V_TYPE = @VoucherType AND V_NUMBER = @VoucherNumber;

            DELETE FROM Finance.VOUCHER_DETAIL
            WHERE VD_DATAPERIOD = @DataPeriod AND VD_TYPE = @VoucherType AND VD_NUMBER = @VoucherNumber;
        END
        ELSE
        BEGIN
            INSERT INTO Finance.VOUCHER (V_DATAPERIOD, V_TYPE, V_NUMBER, V_DATE, V_TRANSACTION, V_ENTRY, V_NARRATION, V_P_TYPE, V_ENCLS)
            VALUES (@DataPeriod, @VoucherType, @VoucherNumber, @VoucherDate, @TransactionType, @UserInitials, @MasterNarration, 1, 0);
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

/****** Object:  StoredProcedure [Finance].[VoucherEntry_UpdateVoucher]    Script Date: 14-10-2026 13:53:33 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- Step 6e: UpdateVoucher (from script 3, without BillVch insert - OK since TVP columns default NULL)
CREATE OR ALTER PROCEDURE [Finance].[VoucherEntry_UpdateVoucher]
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

        DELETE FROM Finance.VOUCHER_DETAIL
        WHERE VD_DATAPERIOD = @DataPeriod AND VD_TYPE = @VoucherType AND VD_NUMBER = @VoucherNumber;

        INSERT INTO Finance.VOUCHER_DETAIL (
            VD_DATAPERIOD, VD_TYPE, VD_NUMBER, VD_SR_NO, VD_AC_CODE,
            VD_AMOUNT, VD_DB_CR, VD_NARR1, VD_NARR2, VD_NARR3,
            VD_CC_DETAIL, VD_CC_CODE, VD_CHQ_NO, VD_CHQ_DATE, VD_CHQ_NAME,
            VD_REF_NO, VD_REF_DATE, VD_RCPT_NO, VD_RCPT_DATE,
            VD_BILLNO, VD_BILLDATE, VD_DUEDATE, VD_PONO, VD_PODATE,
            VD_QTY, VD_TAG
        )
        SELECT @DataPeriod, @VoucherType, @VoucherNumber,
               SerialNo, AccountCode, Amount, DbCrBit,
               Narration1, Narration2, Narration3,
               CostCentreDetail, CostCentreCode, ChequeNo, ChequeDate, ChequeName,
               RefNo, RefDate, ReceiptNo, ReceiptDate,
               BillNo, BillDate, DueDate, PONo, PODate,
               Quantity, Tag
        FROM @LineItems;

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

/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetPartyTdsInfo]    Script Date: 14-10-2026 14:01:11 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- Step 6e-extra2: GetPartyTdsInfo
CREATE OR ALTER PROCEDURE [Finance].[VoucherEntry_GetPartyTdsInfo]
(
    @AccountCode NVARCHAR(5)
)
AS
BEGIN
    SET NOCOUNT ON;

    -- Returns TDS configuration for a party account.
    -- P_TDS_AC_CODE  : the TDS payable ledger account code
    -- P_TDS_RATE     : default TDS deduction percentage
    -- P_PAN          : party PAN number
    -- P_NAME / A_NAME: party name
    -- P_TYPE         : party type (vendor / contractor etc.)
    SELECT
        P.P_TDS_CODE  AS TdsAcCode,
        ISNULL(P.P_TDS_RATE, 0) AS TdsRate,
        P.P_PAN_NO          AS PanNumber,
        A.A_NAME         AS PartyName,
        P.P_TYPE         AS PartyType
    FROM Finance.PARTY P
    INNER JOIN Finance.ACCOUNTS A ON A.A_CODE = P.P_AC_CODE
    WHERE P.P_AC_CODE = @AccountCode
      AND ISNULL(P.P_TDS_CODE, '') <> '';
END;

GO

/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetOutstandingBills]    Script Date: 14-10-2026 14:01:43 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- Step 6e-extra: GetOutstandingBills
CREATE OR ALTER PROCEDURE [Finance].[VoucherEntry_GetOutstandingBills]
(
    @AccountCode         NVARCHAR(5),
    @CurrentVoucherType  NVARCHAR(2)  = NULL,
    @CurrentVoucherNumber INT          = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    -- Returns debit entries for the account that still have an outstanding balance
    -- (VD_AMOUNT > VD_BILL_VCH_AMOUNT or VD_BILL_VCH_AMOUNT IS NULL).
    -- Excludes the current voucher being edited so it doesn't tag itself.
    SELECT
        VD.VD_TYPE                              AS VoucherType,
        VD.VD_NUMBER                            AS VoucherNumber,
        VD.VD_SR_NO                             AS SerialNo,
        VD.VD_DATAPERIOD                        AS DataPeriod,
        VD.VD_AMOUNT                            AS BillAmount,
        ISNULL(VD.VD_BILL_VCH_AMOUNT, 0)        AS PaidAmount,
        (VD.VD_AMOUNT - ISNULL(VD.VD_BILL_VCH_AMOUNT, 0)) AS BalanceAmount,
        VD.VD_BILLNO                            AS BillNo,
        VD.VD_BILLDATE                          AS BillDate,
        V.V_DATE                                AS VoucherDate
    FROM Finance.VOUCHER_DETAIL VD
    LEFT JOIN Finance.VOUCHER V
           ON V.V_TYPE       = VD.VD_TYPE
          AND V.V_NUMBER     = VD.VD_NUMBER
          AND V.V_DATAPERIOD = VD.VD_DATAPERIOD
    WHERE VD.VD_AC_CODE                  = @AccountCode
      AND ISNULL(VD.VD_CONTRA, 0)        = 0
      AND ISNULL(VD.VD_DB_CR, 0)         = 0          -- debit rows only (bills receivable / payable)
      AND (VD.VD_AMOUNT - ISNULL(VD.VD_BILL_VCH_AMOUNT, 0)) > 0
      AND NOT (@CurrentVoucherType IS NOT NULL
               AND VD.VD_TYPE   = @CurrentVoucherType
               AND VD.VD_NUMBER = @CurrentVoucherNumber)
    ORDER BY V.V_DATE, VD.VD_TYPE, VD.VD_NUMBER, VD.VD_SR_NO;
END;

GO



/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetVoucherDetails]    Script Date: 14-10-2026 13:53:59 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- Step 6c: GetVoucherDetails WITH BillVch columns (authoritative version)
CREATE OR ALTER PROCEDURE [Finance].[VoucherEntry_GetVoucherDetails]
(
    @VoucherType   NVARCHAR(2),
    @VoucherNumber INT,
    @DataPeriod    SMALLINT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    IF @DataPeriod IS NULL
        SELECT @DataPeriod = MAX(V_DATAPERIOD)
        FROM Finance.VOUCHER
        WHERE V_TYPE = @VoucherType AND V_NUMBER = @VoucherNumber;

    DECLARE @Nature INT = (SELECT TOP 1 VT_NATURE FROM Finance.VOUCHER_TYPE WHERE VT_CODE = @VoucherType);
    DECLARE @CounterpartSr INT = -1;

    IF @Nature = 1
        SELECT TOP 1 @CounterpartSr = VD_SR_NO
        FROM Finance.VOUCHER_DETAIL
        WHERE VD_DATAPERIOD = @DataPeriod AND VD_TYPE = @VoucherType AND VD_NUMBER = @VoucherNumber
          AND VD_SR_NO IN (0, 1) AND VD_AC_CODE IN (SELECT B_AC_CODE FROM Finance.BANK)
        ORDER BY VD_SR_NO;
    ELSE IF @Nature = 0
        SELECT TOP 1 @CounterpartSr = VD_SR_NO
        FROM Finance.VOUCHER_DETAIL
        WHERE VD_DATAPERIOD = @DataPeriod AND VD_TYPE = @VoucherType AND VD_NUMBER = @VoucherNumber
          AND VD_SR_NO IN (0, 1)
          AND VD_AC_CODE IN (SELECT CN_CASH_CODE FROM Finance.CONTROL WHERE CN_CASH_CODE IS NOT NULL
                             UNION SELECT CN_OWN_AC_CODE FROM Finance.CONTROL WHERE ISNULL(CN_OWN_AC_CODE, '') <> ''
                             UNION SELECT 'B0016')
        ORDER BY VD_SR_NO;

    SELECT
        VD.VD_SR_NO       AS SerialNo,
        VD.VD_AC_CODE     AS AccountCode,
        A.A_NAME          AS AccountName,
        VD.VD_DB_CR       AS DbCrBit,
        VD.VD_AMOUNT      AS Amount,
        VD.VD_NARR1       AS Narration1,
        VD.VD_NARR2       AS Narration2,
        VD.VD_NARR3       AS Narration3,
        VD.VD_BILLNO      AS BillNo,
        VD.VD_BILLDATE    AS BillDate,
        VD.VD_DUEDATE     AS DueDate,
        VD.VD_PONO        AS PoNo,
        VD.VD_PODATE      AS PoDate,
        VD.VD_CC_CODE     AS CostCentreCode,
        CC.CC_NAME        AS CostCentreName,
        VD.VD_CC_DETAIL   AS CostCentreDetail,
        VD.VD_RCPT_NO     AS ReceiptNo,
        VD.VD_RCPT_DATE   AS ReceiptDate,
        VD.VD_REF_NO      AS RefNo,
        VD.VD_REF_DATE    AS RefDate,
        VD.VD_QTY         AS Quantity,
        VD.VD_TAG         AS Tag,
        VD.VD_BILL_VCH_TYPE                    AS BillVchType,
        VD.VD_BILL_VCH_NUMBER                  AS BillVchNumber,
        CAST(VD.VD_BILL_VCH_SRNO AS SMALLINT)  AS BillVchSrNo,
        CAST(VD.VD_BILL_VCH_DATAPERIOD AS SMALLINT) AS BillVchDataPeriod
    FROM Finance.VOUCHER_DETAIL VD
    LEFT JOIN Finance.ACCOUNTS A      ON A.A_CODE   = VD.VD_AC_CODE
    LEFT JOIN Finance.COST_CENTRE CC  ON CC.CC_CODE = VD.VD_CC_CODE
                                     AND CC.CC_DETAIL_HEAD = VD.VD_CC_DETAIL
    WHERE VD.VD_DATAPERIOD = @DataPeriod
      AND VD.VD_TYPE       = @VoucherType
      AND VD.VD_NUMBER     = @VoucherNumber
      AND VD.VD_SR_NO > 0
      AND VD.VD_SR_NO <> @CounterpartSr
    ORDER BY VD.VD_SR_NO;
END;

GO

