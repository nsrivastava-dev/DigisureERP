USE [DigisureERP_Dev]
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_UpdateVoucher]    Script Date: 14/10/2026 1:27:16 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_UpdateVoucher]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[VoucherEntry_UpdateVoucher]
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_SearchAccounts]    Script Date: 14/10/2026 1:27:16 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_SearchAccounts]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[VoucherEntry_SearchAccounts]
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_SaveVoucher]    Script Date: 14/10/2026 1:27:16 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_SaveVoucher]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[VoucherEntry_SaveVoucher]
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetVoucherTypes]    Script Date: 14/10/2026 1:27:16 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetVoucherTypes]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[VoucherEntry_GetVoucherTypes]
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetVoucherMaster]    Script Date: 14/10/2026 1:27:16 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetVoucherMaster]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[VoucherEntry_GetVoucherMaster]
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetVoucherDetails]    Script Date: 14/10/2026 1:27:16 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetVoucherDetails]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[VoucherEntry_GetVoucherDetails]
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetTransactionTypes]    Script Date: 14/10/2026 1:27:16 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetTransactionTypes]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[VoucherEntry_GetTransactionTypes]
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetPartyChequeName]    Script Date: 14/10/2026 1:27:16 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetPartyChequeName]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[VoucherEntry_GetPartyChequeName]
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetOutstandingBills]    Script Date: 14/10/2026 1:27:16 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetOutstandingBills]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[VoucherEntry_GetOutstandingBills]
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetNextReceiptNumber]    Script Date: 14/10/2026 1:27:16 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetNextReceiptNumber]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[VoucherEntry_GetNextReceiptNumber]
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetMaxVoucherNumber]    Script Date: 14/10/2026 1:27:16 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetMaxVoucherNumber]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[VoucherEntry_GetMaxVoucherNumber]
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetLastVoucherTypeNumber]    Script Date: 14/10/2026 1:27:16 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetLastVoucherTypeNumber]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[VoucherEntry_GetLastVoucherTypeNumber]
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetCostCentres]    Script Date: 14/10/2026 1:27:16 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetCostCentres]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[VoucherEntry_GetCostCentres]
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetControlSettings]    Script Date: 14/10/2026 1:27:16 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetControlSettings]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[VoucherEntry_GetControlSettings]
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetCashAccounts]    Script Date: 14/10/2026 1:27:16 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetCashAccounts]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[VoucherEntry_GetCashAccounts]
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetBankAccounts]    Script Date: 14/10/2026 1:27:16 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetBankAccounts]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[VoucherEntry_GetBankAccounts]
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetAccountBalance]    Script Date: 14/10/2026 1:27:16 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherEntry_GetAccountBalance]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[VoucherEntry_GetAccountBalance]
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetAccountBalance]    Script Date: 14/10/2026 1:27:16 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Raja 
-- CREATE DATE  : 28 Sep 2026
-- DESCRIPTION  : VoucherEntry_GetAccountBalance
-- ======================================================================
CREATE   PROCEDURE [Finance].[VoucherEntry_GetAccountBalance]
(
    @AccountCode NVARCHAR(5)
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT (ISNULL(A.A_OP_BAL, 0) * CASE WHEN ISNULL(A.A_DB_CR, 0) = 0 THEN 1.0 ELSE -1.0 END)
         + ISNULL(SUM(CASE WHEN VD.VD_DB_CR = 0 OR VD.VD_DB_CR IS NULL THEN VD.VD_AMOUNT ELSE -VD.VD_AMOUNT END), 0.0)
    FROM Finance.ACCOUNTS A
    LEFT JOIN Finance.VOUCHER_DETAIL VD ON A.A_CODE = VD.VD_AC_CODE
    WHERE A.A_CODE = @AccountCode
    GROUP BY A.A_OP_BAL, A.A_DB_CR;
END;
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetBankAccounts]    Script Date: 14/10/2026 1:27:16 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Raja 
-- CREATE DATE  : 28 Sep 2026
-- DESCRIPTION  : VoucherEntry_GetBankAccounts
-- ======================================================================
CREATE   PROCEDURE [Finance].[VoucherEntry_GetBankAccounts]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        B.B_CODE AS BankCode,
        B.B_NAME AS BankName,
        B.B_AC_CODE AS AccountCode,
        B.b_Acnumber AS AccountNumber,
        ISNULL(B.B_CC_ACCOUNT, 0) AS IsCCAccount,
        B.B_CC_LIMIT AS CCLimit,
        CAST(0 AS DECIMAL(18,2)) AS CurrentBalance
    FROM Finance.BANK B
    WHERE ISNULL(B.B_LOCK, 0) = 0
    ORDER BY B.B_NAME;
END;
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetCashAccounts]    Script Date: 14/10/2026 1:27:16 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Raja 
-- CREATE DATE  : 28 Sep 2026
-- DESCRIPTION  : VoucherEntry_GetCashAccounts
--                Cash account is taken from system parameter
--                (Finance.CONTROL -> CN_OWN_AC_CODE)
-- ======================================================================
CREATE   PROCEDURE [Finance].[VoucherEntry_GetCashAccounts]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        A.A_CODE AS AccountCode,
        A.A_NAME AS AccountName,
        CAST(0 AS DECIMAL(18,2)) AS CurrentBalance
    FROM Finance.ACCOUNTS A
    WHERE ISNULL(A.A_LOCK, 0) = 0
      AND A.A_CODE = (SELECT TOP 1 ISNULL(NULLIF(CN_OWN_AC_CODE, ''), 'B0016')
                      FROM Finance.CONTROL);
END;

GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetControlSettings]    Script Date: 14/10/2026 1:27:16 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Raja 
-- CREATE DATE  : 28 Sep 2026
-- DESCRIPTION  : VoucherEntry_GetControlSettings
--                CONTROL has one row per data period.
--                The latest data period (highest Cn_DataPeriod) is used.
-- ======================================================================
CREATE   PROCEDURE [Finance].[VoucherEntry_GetControlSettings]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 1
           ISNULL(cn_MaxCashPayment, 2000000) AS MaxCashPayment,
           ISNULL(cn_donotallownegativecashbalance, 1) AS DoNotAllowNegativeCashBalance,
           ISNULL(cn_restrict_cash_bank_in_JV, 0) AS RestrictCashBankInJV,
           ISNULL(Cn_DataPeriod, 101) AS DataPeriod,
           ISNULL(CN_L_RCPT_NO, 0) AS LastReceiptNo,
           ISNULL(NULLIF(CN_OWN_AC_CODE, ''), 'B0016') AS CashAccountCode,
           ISNULL(Cn_Rounding_Off_AC, '') AS RoundingOffAccountCode
    FROM Finance.CONTROL
    ORDER BY Cn_DataPeriod DESC;
END;

GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetCostCentres]    Script Date: 14/10/2026 1:27:16 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Raja 
-- CREATE DATE  : 28 Sep 2026
-- DESCRIPTION  : VoucherEntry_GetCostCentres
-- ======================================================================
CREATE   PROCEDURE [Finance].[VoucherEntry_GetCostCentres]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        MC.MC_CODE AS MainHeadCode,
        MC.MC_NAME AS MainHeadName,
        DC.DC_CODE AS DetailHeadCode,
        DC.DC_NAME AS DetailHeadName,
        CC.CC_CODE AS CostCentreCode,
        CC.CC_NAME AS CostCentreName
    FROM Finance.COST_CENTRE CC
    INNER JOIN Finance.DETAIL_COST_HEAD DC
        ON CC.CC_DETAIL_HEAD = DC.DC_CODE
    INNER JOIN Finance.MAIN_COST_HEAD MC
        ON DC.DC_MAIN_HEAD = MC.MC_CODE
    ORDER BY
        MC.MC_CODE,
        DC.DC_CODE,
        CC.CC_CODE;
END;
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetLastVoucherTypeNumber]    Script Date: 14/10/2026 1:27:16 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Raja 
-- CREATE DATE  : 28 Sep 2026
-- DESCRIPTION  : VoucherEntry_GetLastVoucherTypeNumber
-- ======================================================================
CREATE   PROCEDURE [Finance].[VoucherEntry_GetLastVoucherTypeNumber]
(
    @VoucherType NVARCHAR(2)
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ISNULL(VT_L_NUMBER, 0)
    FROM Finance.VOUCHER_TYPE
    WHERE VT_CODE = @VoucherType;
END;
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetMaxVoucherNumber]    Script Date: 14/10/2026 1:27:16 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Raja 
-- CREATE DATE  : 28 Sep 2026
-- DESCRIPTION  : VoucherEntry_GetMaxVoucherNumber
-- ======================================================================
CREATE   PROCEDURE [Finance].[VoucherEntry_GetMaxVoucherNumber]
(
    @VoucherType NVARCHAR(2),
    @DataPeriod SMALLINT
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ISNULL(MAX(V_NUMBER), 0)
    FROM Finance.VOUCHER
    WHERE V_TYPE = @VoucherType
      AND V_DATAPERIOD = @DataPeriod;
END;
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetNextReceiptNumber]    Script Date: 14/10/2026 1:27:16 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Raja 
-- CREATE DATE  : 28 Sep 2026
-- DESCRIPTION  : VoucherEntry_GetNextReceiptNumber
-- ======================================================================
CREATE   PROCEDURE [Finance].[VoucherEntry_GetNextReceiptNumber]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ISNULL(CN_L_RCPT_NO, 0) + 1
    FROM Finance.CONTROL;
END;
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetOutstandingBills]    Script Date: 14/10/2026 1:27:16 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- exec Finance.VoucherEntry_GetOutstandingBills 'D0505',null,null
CREATE   PROCEDURE [Finance].[VoucherEntry_GetOutstandingBills]
    @AccountCode          NVARCHAR(5),
    @CurrentVoucherType   NVARCHAR(2) = NULL,
    @CurrentVoucherNumber INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT A.VD_DATAPERIOD AS DataPeriod, A.VD_TYPE AS VoucherType,
           A.VD_NUMBER AS VoucherNumber, A.VD_SR_NO AS SerialNo,
           V.V_DATE AS VoucherDate, A.VD_BILLNO AS BillNo,
           A.VD_BILLDATE AS BillDate, A.VD_DUEDATE AS DueDate,
           A.VD_AMOUNT AS BillAmount,
           ISNULL(A.VD_BILL_VCH_AMOUNT, 0) AS PaidAmount,
           A.VD_AMOUNT - ISNULL(A.VD_BILL_VCH_AMOUNT, 0) AS BalanceAmount
    FROM Finance.VOUCHER_DETAIL A
    JOIN Finance.VOUCHER V ON V.V_DATAPERIOD = A.VD_DATAPERIOD
                          AND V.V_TYPE = A.VD_TYPE AND V.V_NUMBER = A.VD_NUMBER
    WHERE A.VD_AC_CODE = @AccountCode
      AND ISNULL(A.VD_CONTRA, 0) = 0
      AND ISNULL(A.VD_DB_CR, 0) <> 0
      AND A.VD_AMOUNT - ISNULL(A.VD_BILL_VCH_AMOUNT, 0) > 0
      AND NOT (A.VD_TYPE = @CurrentVoucherType AND A.VD_NUMBER = @CurrentVoucherNumber)
    ORDER BY V.V_DATE, A.VD_TYPE, A.VD_NUMBER, A.VD_SR_NO;
END
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetPartyChequeName]    Script Date: 14/10/2026 1:27:16 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Raja 
-- CREATE DATE  : 28 Sep 2026
-- DESCRIPTION  : VoucherEntry_GetPartyChequeName
-- ======================================================================
CREATE   PROCEDURE [Finance].[VoucherEntry_GetPartyChequeName]
(
    @AccountCode NVARCHAR(5)
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        P_CHEQUE_NAME
    FROM Finance.PARTY
    WHERE P_AC_CODE = @AccountCode;
END;
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetTransactionTypes]    Script Date: 14/10/2026 1:27:16 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Raja 
-- CREATE DATE  : 28 Sep 2026
-- DESCRIPTION  : VoucherEntry_GetTransactionTypes
-- ======================================================================
CREATE   PROCEDURE [Finance].[VoucherEntry_GetTransactionTypes]
(
    @VoucherType NVARCHAR(2) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        TT_CODE AS Code,
        TT_NAME AS Name,
        TT_VCH_TYPE AS VoucherType,
        ISNULL(TT_PYMT_RECPT, 0) AS IsReceipt
    FROM Finance.TRANSACTION_TYPE
    WHERE (@VoucherType IS NULL OR TT_VCH_TYPE = @VoucherType)
    ORDER BY TT_CODE;
END;
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetVoucherDetails]    Script Date: 14/10/2026 1:27:16 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Raja
-- CREATE DATE  : 28 Sep 2026
-- DESCRIPTION  : VoucherEntry_GetVoucherDetails
-- ======================================================================
CREATE   PROCEDURE [Finance].[VoucherEntry_GetVoucherDetails]
(
    @VoucherType NVARCHAR(2),
    @VoucherNumber INT,
    @DataPeriod SMALLINT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    IF @DataPeriod IS NULL
        SELECT @DataPeriod = MAX(V_DATAPERIOD)
        FROM Finance.VOUCHER
        WHERE V_TYPE = @VoucherType
          AND V_NUMBER = @VoucherNumber;

    DECLARE @Nature INT =
        (SELECT TOP 1 VT_NATURE FROM Finance.VOUCHER_TYPE WHERE VT_CODE = @VoucherType);

    -- Cash/Bank counterpart row = the row at SerialNo 0 or 1 whose account is the
    -- bank account (Bank voucher) or the cash account (Cash voucher).
    -- -1 = no counterpart (Journal, or a voucher that was saved without a cash/bank row)
    DECLARE @CounterpartSr INT = -1;

    IF @Nature = 1
        SELECT TOP 1 @CounterpartSr = VD_SR_NO
        FROM Finance.VOUCHER_DETAIL
        WHERE VD_DATAPERIOD = @DataPeriod
          AND VD_TYPE = @VoucherType
          AND VD_NUMBER = @VoucherNumber
          AND VD_SR_NO IN (0, 1)
          AND VD_AC_CODE IN (SELECT B_AC_CODE FROM Finance.BANK)
        ORDER BY VD_SR_NO;
    ELSE IF @Nature = 0
        SELECT TOP 1 @CounterpartSr = VD_SR_NO
        FROM Finance.VOUCHER_DETAIL
        WHERE VD_DATAPERIOD = @DataPeriod
          AND VD_TYPE = @VoucherType
          AND VD_NUMBER = @VoucherNumber
          AND VD_SR_NO IN (0, 1)
          AND VD_AC_CODE IN (SELECT CN_CASH_CODE FROM Finance.CONTROL WHERE CN_CASH_CODE IS NOT NULL
                             UNION
                             SELECT CN_OWN_AC_CODE FROM Finance.CONTROL WHERE ISNULL(CN_OWN_AC_CODE, '') <> ''
                             UNION
                             SELECT 'B0016')
        ORDER BY VD_SR_NO;

    SELECT
        VD.VD_SR_NO AS SerialNo,
        VD.VD_AC_CODE AS AccountCode,
        A.A_NAME AS AccountName,
        VD.VD_DB_CR AS DbCrBit,
        VD.VD_AMOUNT AS Amount,
        VD.VD_NARR1 AS Narration1,
        VD.VD_NARR2 AS Narration2,
        VD.VD_NARR3 AS Narration3,
        VD.VD_BILLNO AS BillNo,
        VD.VD_BILLDATE AS BillDate,
        VD.VD_DUEDATE AS DueDate,
        VD.VD_PONO AS PoNo,
        VD.VD_PODATE AS PoDate,
        VD.VD_CC_CODE AS CostCentreCode,
        CC.CC_NAME AS CostCentreName,
        VD.VD_CC_DETAIL AS CostCentreDetail,
        VD.VD_RCPT_NO AS ReceiptNo,
        VD.VD_RCPT_DATE AS ReceiptDate,
        VD.VD_REF_NO AS RefNo,
        VD.VD_REF_DATE AS RefDate,
        VD.VD_QTY AS Quantity,
        VD.VD_TAG AS Tag
    FROM Finance.VOUCHER_DETAIL VD
    LEFT JOIN Finance.ACCOUNTS A
        ON A.A_CODE = VD.VD_AC_CODE
    LEFT JOIN Finance.COST_CENTRE CC
        ON CC.CC_CODE = VD.VD_CC_CODE
       AND CC.CC_DETAIL_HEAD = VD.VD_CC_DETAIL
    WHERE VD.VD_DATAPERIOD = @DataPeriod
      AND VD.VD_TYPE = @VoucherType
      AND VD.VD_NUMBER = @VoucherNumber
      AND VD.VD_SR_NO > 0
      AND VD.VD_SR_NO <> @CounterpartSr
    ORDER BY VD.VD_SR_NO;
END;
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetVoucherMaster]    Script Date: 14/10/2026 1:27:16 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Raja
-- CREATE DATE  : 28 Sep 2026
-- DESCRIPTION  : VoucherEntry_GetVoucherMaster
-- CHANGE       : Added DataPeriodName (built from Finance.CONTROL: CN_BEGDT/CN_ENDDT)
--EXEC [Finance].[VoucherEntry_GetVoucherMaster] 'C',18,101
-- ======================================================================
CREATE   PROCEDURE [Finance].[VoucherEntry_GetVoucherMaster]
(
    @VoucherType NVARCHAR(2),
    @VoucherNumber INT,
    @DataPeriod SMALLINT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    IF @DataPeriod IS NULL
        SELECT @DataPeriod = MAX(V_DATAPERIOD)
        FROM Finance.VOUCHER
        WHERE V_TYPE = @VoucherType
          AND V_NUMBER = @VoucherNumber;

    DECLARE @Nature INT =
        (SELECT TOP 1 VT_NATURE FROM Finance.VOUCHER_TYPE WHERE VT_CODE = @VoucherType);

    -- Journal has no cash/bank counterpart (-1 = none)
    -- Cash/Bank counterpart row = the row at SerialNo 0 or 1 whose account is the
    -- bank account (Bank voucher) or the cash account (Cash voucher).
    -- -1 = no counterpart (Journal, or a voucher that was saved without a cash/bank row)
    DECLARE @CounterpartSr INT = -1;

    IF @Nature = 1
        SELECT TOP 1 @CounterpartSr = VD_SR_NO
        FROM Finance.VOUCHER_DETAIL
        WHERE VD_DATAPERIOD = @DataPeriod
          AND VD_TYPE = @VoucherType
          AND VD_NUMBER = @VoucherNumber
          AND VD_SR_NO IN (0, 1)
          AND VD_AC_CODE IN (SELECT B_AC_CODE FROM Finance.BANK)
        ORDER BY VD_SR_NO;
    ELSE IF @Nature = 0
        SELECT TOP 1 @CounterpartSr = VD_SR_NO
        FROM Finance.VOUCHER_DETAIL
        WHERE VD_DATAPERIOD = @DataPeriod
          AND VD_TYPE = @VoucherType
          AND VD_NUMBER = @VoucherNumber
          AND VD_SR_NO IN (0, 1)
          AND VD_AC_CODE IN (SELECT CN_CASH_CODE FROM Finance.CONTROL WHERE CN_CASH_CODE IS NOT NULL
                             UNION
                             SELECT CN_OWN_AC_CODE FROM Finance.CONTROL WHERE ISNULL(CN_OWN_AC_CODE, '') <> ''
                             UNION
                             SELECT 'B0016')
        ORDER BY VD_SR_NO;

    SELECT
        V.V_TYPE AS VoucherType,
        V.V_NUMBER AS VoucherNumber,
        V.V_DATAPERIOD AS DataPeriod,
        (SELECT TOP 1 CONCAT('Finance ', FinancialYearName)
           FROM FinancialYear C
          WHERE C.Finance = V.V_DATAPERIOD) AS DataPeriodName,
        V.V_DATE AS VoucherDate,
        V.V_TRANSACTION AS TransactionType,
        TT.TT_NAME AS TransactionTypeName,
        V.V_NARRATION AS MasterNarration,
        CP.VD_AC_CODE AS CashBankCode,
        CP.VD_CHQ_NO AS ChequeNo,
        CP.VD_CHQ_DATE AS ChequeDate,
        CP.VD_CHQ_NAME AS ChequeName
    FROM Finance.VOUCHER V
    LEFT JOIN Finance.TRANSACTION_TYPE TT
        ON V.V_TRANSACTION = TT.TT_CODE
    LEFT JOIN Finance.VOUCHER_DETAIL CP
        ON CP.VD_TYPE = V.V_TYPE
       AND CP.VD_NUMBER = V.V_NUMBER
       AND CP.VD_DATAPERIOD = V.V_DATAPERIOD
       AND CP.VD_SR_NO = @CounterpartSr
    WHERE V.V_TYPE = @VoucherType
      AND V.V_NUMBER = @VoucherNumber
      AND V.V_DATAPERIOD = @DataPeriod;
END;

GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_GetVoucherTypes]    Script Date: 14/10/2026 1:27:16 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  PROCEDURE [Finance].[VoucherEntry_GetVoucherTypes]
(
    @Nature TINYINT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        VT_CODE AS Code,
        VT_NAME AS Name,
        VT_NATURE AS Nature,
        ISNULL(VT_L_NUMBER, 0) AS LastNumber,
        ISNULL(VT_MONTHLY_NUMBER, 0) AS MonthlyNumber,
        ISNULL(VT_DATEWISE_NUMBER, 0) AS DateWiseNumber
    FROM Finance.VOUCHER_TYPE
    WHERE (@Nature IS NULL OR VT_NATURE = @Nature)
    ORDER BY VT_NATURE, VT_CODE;
END;
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_SaveVoucher]    Script Date: 14/10/2026 1:27:16 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Raja 
-- CREATE DATE  : 28 Sep 2026
-- DESCRIPTION  : VoucherEntry_SaveVoucher
-- ======================================================================
CREATE   PROCEDURE [Finance].[VoucherEntry_SaveVoucher]
(
    @DataPeriod INT,
    @VoucherType NVARCHAR(2),
    @VoucherNumber INT,
    @VoucherDate DATETIME,
    @TransactionType INT,
    @UserInitials NVARCHAR(3),
    @MasterNarration NVARCHAR(3000),
    @LineItems [Finance].[VoucherEntryLineItemType] READONLY
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

				Declare @FinincalYear int

				Select @FinincalYear = Finance from FinancialYear 
				Where FinancialYearId = @DataPeriod


        INSERT INTO Finance.VOUCHER (
            V_DATAPERIOD, V_TYPE, V_NUMBER, V_DATE, V_TRANSACTION,
            V_ENTRY, V_NARRATION, V_P_TYPE, V_ENCLS
        ) VALUES (
            @FinincalYear, @VoucherType, @VoucherNumber, @VoucherDate, @TransactionType,
            @UserInitials, @MasterNarration, 1, 0
        );

        INSERT INTO Finance.VOUCHER_DETAIL (
            VD_DATAPERIOD, VD_TYPE, VD_NUMBER, VD_SR_NO, VD_AC_CODE,
            VD_AMOUNT, VD_DB_CR, VD_NARR1, VD_NARR2, VD_NARR3,
            VD_CC_DETAIL, VD_CC_CODE, VD_CHQ_NO, VD_CHQ_DATE, VD_CHQ_NAME,
            VD_REF_NO, VD_REF_DATE, VD_RCPT_NO, VD_RCPT_DATE,
            VD_BILLNO, VD_BILLDATE, VD_DUEDATE, VD_PONO, VD_PODATE,
            VD_QTY, VD_TAG
        )
        SELECT
            @FinincalYear,
            @VoucherType,
            @VoucherNumber,
            SerialNo,
            AccountCode,
            Amount,
            DbCrBit,
            Narration1,
            Narration2,
            Narration3,
            CostCentreDetail,
            CostCentreCode,
            ChequeNo,
            ChequeDate,
            ChequeName,
            RefNo,
            RefDate,
            ReceiptNo,
            ReceiptDate,
            BillNo,
            BillDate,
            DueDate,
            PONo,
            PODate,
            Quantity,
            Tag
        FROM @LineItems;

        UPDATE Finance.VOUCHER_TYPE
        SET VT_L_NUMBER = @VoucherNumber
        WHERE VT_CODE = @VoucherType
          AND (VT_L_NUMBER IS NULL OR VT_L_NUMBER < @VoucherNumber);

        DECLARE @MaxRcptNo INT;

        SELECT @MaxRcptNo = ISNULL(MAX(ReceiptNo), 0)
        FROM @LineItems;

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
            CONCAT(
                'Voucher ',
                @VoucherType,
                '-',
                @VoucherNumber,
                ' saved successfully!'
            ) AS Message;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_SearchAccounts]    Script Date: 14/10/2026 1:27:16 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Raja
-- CREATE DATE  : 28 Sep 2026
-- DESCRIPTION  : VoucherEntry_SearchAccounts
-- ======================================================================

CREATE   PROCEDURE [Finance].[VoucherEntry_SearchAccounts]
(
    @Pattern NVARCHAR(4000),
    @MaxResults INT = 30
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (@MaxResults)
        A.A_CODE AS AccountCode,
        A.A_NAME AS AccountName,
        A.A_LEDGER AS Ledger,
        CASE
            WHEN L.L_AC_CODE IS NOT NULL THEN 1
            ELSE 0
        END AS IsControlAccount,
        CASE
            WHEN ISNULL(A.A_CC_MANDATORY, 0) = 1 THEN 1
            ELSE 0
        END AS RequiresCostCentre
    FROM Finance.ACCOUNTS A
    LEFT JOIN
    (
        SELECT DISTINCT L_AC_CODE
        FROM Finance.LEDGER
    ) L
        ON A.A_CODE = L.L_AC_CODE
    WHERE ISNULL(A.A_LOCK, 0) = 0
      AND (A.A_CODE LIKE @Pattern OR A.A_NAME LIKE @Pattern)
    ORDER BY A.A_NAME;
END;
GO
/****** Object:  StoredProcedure [Finance].[VoucherEntry_UpdateVoucher]    Script Date: 14/10/2026 1:27:16 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Raja
-- CREATE DATE  : 28 Sep 2026
-- DESCRIPTION  : VoucherEntry_UpdateVoucher
--                @DataPeriod =    V_DATAPERIOD 
-- ======================================================================
CREATE PROCEDURE [Finance].[VoucherEntry_UpdateVoucher]
(
    @DataPeriod INT,
    @VoucherType NVARCHAR(2),
    @VoucherNumber INT,
    @VoucherDate DATETIME,
    @TransactionType INT,
    @UserInitials NVARCHAR(3),
    @MasterNarration NVARCHAR(3000),
    @LineItems [Finance].[VoucherEntryLineItemType] READONLY
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM Finance.VOUCHER
                       WHERE V_DATAPERIOD = @DataPeriod
                         AND V_TYPE = @VoucherType
                         AND V_NUMBER = @VoucherNumber)
            THROW 50001, 'Voucher not found for the given data period.', 1;

        UPDATE Finance.VOUCHER
        SET V_DATE = @VoucherDate,
            V_TRANSACTION = @TransactionType,
            V_NARRATION = @MasterNarration
        WHERE V_DATAPERIOD = @DataPeriod
          AND V_TYPE = @VoucherType
          AND V_NUMBER = @VoucherNumber;

        DELETE FROM Finance.VOUCHER_DETAIL
        WHERE VD_DATAPERIOD = @DataPeriod
          AND VD_TYPE = @VoucherType
          AND VD_NUMBER = @VoucherNumber;

        INSERT INTO Finance.VOUCHER_DETAIL (
            VD_DATAPERIOD, VD_TYPE, VD_NUMBER, VD_SR_NO, VD_AC_CODE,
            VD_AMOUNT, VD_DB_CR, VD_NARR1, VD_NARR2, VD_NARR3,
            VD_CC_DETAIL, VD_CC_CODE, VD_CHQ_NO, VD_CHQ_DATE, VD_CHQ_NAME,
            VD_REF_NO, VD_REF_DATE, VD_RCPT_NO, VD_RCPT_DATE,
            VD_BILLNO, VD_BILLDATE, VD_DUEDATE, VD_PONO, VD_PODATE,
            VD_QTY, VD_TAG
        )
        SELECT
            @DataPeriod,
            @VoucherType,
            @VoucherNumber,
            SerialNo,
            AccountCode,
            Amount,
            DbCrBit,
            Narration1,
            Narration2,
            Narration3,
            CostCentreDetail,
            CostCentreCode,
            ChequeNo,
            ChequeDate,
            ChequeName,
            RefNo,
            RefDate,
            ReceiptNo,
            ReceiptDate,
            BillNo,
            BillDate,
            DueDate,
            PONo,
            PODate,
            Quantity,
            Tag
        FROM @LineItems;

        DECLARE @MaxRcptNo INT;

        SELECT @MaxRcptNo = ISNULL(MAX(ReceiptNo), 0)
        FROM @LineItems;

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
            CONCAT(
                'Voucher ',
                @VoucherType,
                '-',
                @VoucherNumber,
                ' updated successfully!'
            ) AS Message;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH;
END;
GO
