USE [DigisureERP_Dev]
GO
/****** Object:  StoredProcedure [Finance].[BillReco_VoucherTagReset]    Script Date: 14/10/2026 10:35:47 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[BillReco_VoucherTagReset]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[BillReco_VoucherTagReset]
GO
/****** Object:  StoredProcedure [Finance].[BillReco_VoucherLinkUpdate]    Script Date: 14/10/2026 10:35:47 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[BillReco_VoucherLinkUpdate]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[BillReco_VoucherLinkUpdate]
GO
/****** Object:  StoredProcedure [Finance].[BillReco_VoucherLinkGet]    Script Date: 14/10/2026 10:35:47 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[BillReco_VoucherLinkGet]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[BillReco_VoucherLinkGet]
GO
/****** Object:  StoredProcedure [Finance].[BillReco_VoucherBalanceGet]    Script Date: 14/10/2026 10:35:47 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[BillReco_VoucherBalanceGet]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[BillReco_VoucherBalanceGet]
GO
/****** Object:  StoredProcedure [Finance].[BillReco_VoucherAmountUpdate]    Script Date: 14/10/2026 10:35:47 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[BillReco_VoucherAmountUpdate]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[BillReco_VoucherAmountUpdate]
GO
/****** Object:  StoredProcedure [Finance].[BillReco_TaggingDataGet]    Script Date: 14/10/2026 10:35:47 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[BillReco_TaggingDataGet]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[BillReco_TaggingDataGet]
GO
/****** Object:  StoredProcedure [Finance].[BillReco_SearchAccounts]    Script Date: 14/10/2026 10:35:47 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[BillReco_SearchAccounts]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[BillReco_SearchAccounts]
GO
/****** Object:  StoredProcedure [Finance].[BillReco_PartyTagReset]    Script Date: 14/10/2026 10:35:47 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[BillReco_PartyTagReset]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[BillReco_PartyTagReset]
GO
/****** Object:  StoredProcedure [Finance].[BillReco_OpeningTagUpdate]    Script Date: 14/10/2026 10:35:47 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[BillReco_OpeningTagUpdate]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[BillReco_OpeningTagUpdate]
GO
/****** Object:  StoredProcedure [Finance].[BillReco_OpeningTagReduce]    Script Date: 14/10/2026 10:35:47 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[BillReco_OpeningTagReduce]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[BillReco_OpeningTagReduce]
GO
/****** Object:  StoredProcedure [Finance].[BillReco_OpeningTagClear]    Script Date: 14/10/2026 10:35:47 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[BillReco_OpeningTagClear]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[BillReco_OpeningTagClear]
GO
/****** Object:  StoredProcedure [Finance].[BillReco_OpeningGet]    Script Date: 14/10/2026 10:35:47 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[BillReco_OpeningGet]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[BillReco_OpeningGet]
GO
/****** Object:  StoredProcedure [Finance].[BillReco_FifoDataGet]    Script Date: 14/10/2026 10:35:47 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[BillReco_FifoDataGet]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[BillReco_FifoDataGet]
GO
/****** Object:  StoredProcedure [Finance].[BillReco_AccountInfoGet]    Script Date: 14/10/2026 10:35:47 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[BillReco_AccountInfoGet]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[BillReco_AccountInfoGet]
GO
/****** Object:  StoredProcedure [Finance].[BillReco_AccountInfoGet]    Script Date: 14/10/2026 10:35:47 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*==============================================================================
  2. GetTaggingDataAsync - accSql
==============================================================================*/
CREATE   PROCEDURE [Finance].[BillReco_AccountInfoGet]
    @AccountCode NVARCHAR(5)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT A_CODE AS AccountCode, A_NAME AS AccountName,
           ISNULL(A_OP_BAL, 0) AS OpeningBalance,
           CAST(ISNULL(A_DB_CR, 0) AS bit) AS IsCredit,
           ISNULL(A_TAG_OPENING, 0) AS TaggedOpening
    FROM Finance.Accounts
    WHERE A_CODE = @AccountCode;
END

GO
/****** Object:  StoredProcedure [Finance].[BillReco_FifoDataGet]    Script Date: 14/10/2026 10:35:47 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*==============================================================================
  14. AutoTagFifoAsync - baseQuery
      @IsDebit = 1 -> Debit entries, @IsDebit = 0 -> Credit entries
==============================================================================*/
CREATE   PROCEDURE [Finance].[BillReco_FifoDataGet]
    @AccountCode NVARCHAR(5),
    @FromDate    DATETIME,
    @ToDate      DATETIME,
    @IsDebit     BIT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT A.VD_DATAPERIOD AS VdDataPeriod, A.VD_TYPE AS VdType, A.VD_NUMBER AS VdNumber,
           A.VD_SR_NO AS VdSrNo, V.V_DATE AS VdDate, A.VD_AMOUNT AS VdAmount,
           ISNULL(A.VD_BILL_VCH_AMOUNT, 0) AS TagAmount,
           (ISNULL(A.VD_AMOUNT, 0) - ISNULL(A.VD_BILL_VCH_AMOUNT, 0)) AS BalanceAmount
    FROM Finance.VOUCHER_DETAIL A
    LEFT OUTER JOIN Finance.VOUCHER V ON V.V_TYPE = A.VD_TYPE AND V.V_NUMBER = A.VD_NUMBER AND V.V_DATAPERIOD = A.VD_DATAPERIOD
    WHERE A.VD_AC_CODE = @AccountCode AND ISNULL(A.VD_CONTRA, 0) = 0
      AND (ISNULL(A.VD_AMOUNT, 0) - ISNULL(A.VD_BILL_VCH_AMOUNT, 0)) > 0
      AND (V.V_DATE IS NULL OR V.V_DATE BETWEEN @FromDate AND @ToDate)
      AND ((@IsDebit = 1 AND ISNULL(A.VD_DB_CR, 0) = 0) OR (@IsDebit = 0 AND ISNULL(A.VD_DB_CR, 0) <> 0))
    ORDER BY V.V_DATE, A.VD_TYPE, A.VD_NUMBER, A.VD_SR_NO;
END

GO
/****** Object:  StoredProcedure [Finance].[BillReco_OpeningGet]    Script Date: 14/10/2026 10:35:47 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*==============================================================================
  6. TagOpeningAsync - accRow
==============================================================================*/
CREATE   PROCEDURE [Finance].[BillReco_OpeningGet]
    @AccountCode NVARCHAR(5)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ISNULL(A_OP_BAL, 0) AS OpeningBalance, CAST(ISNULL(A_DB_CR, 0) AS bit) AS IsCredit, ISNULL(A_TAG_OPENING, 0) AS TaggedOpening
    FROM Finance.Accounts WITH (UPDLOCK)
    WHERE A_CODE = @AccountCode;
END

GO
/****** Object:  StoredProcedure [Finance].[BillReco_OpeningTagClear]    Script Date: 14/10/2026 10:35:47 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*==============================================================================
  12. UntagAllPartyAsync - Accounts A_TAG_OPENING = 0
==============================================================================*/
CREATE   PROCEDURE [Finance].[BillReco_OpeningTagClear]
    @AccountCode NVARCHAR(5)
AS
BEGIN
    UPDATE Finance.Accounts SET A_TAG_OPENING = 0 WHERE A_CODE = @AccountCode;
END

GO
/****** Object:  StoredProcedure [Finance].[BillReco_OpeningTagReduce]    Script Date: 14/10/2026 10:35:47 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*==============================================================================
  11. UntagVoucherAsync - Accounts A_TAG_OPENING reduce
==============================================================================*/
CREATE   PROCEDURE [Finance].[BillReco_OpeningTagReduce]
    @TagAmount   NUMERIC(18,2),
    @AccountCode NVARCHAR(5)
AS
BEGIN
    UPDATE Finance.Accounts
    SET A_TAG_OPENING = CASE WHEN ISNULL(A_TAG_OPENING, 0) >= @TagAmount THEN A_TAG_OPENING - @TagAmount ELSE 0 END
    WHERE A_CODE = @AccountCode;
END

GO
/****** Object:  StoredProcedure [Finance].[BillReco_OpeningTagUpdate]    Script Date: 14/10/2026 10:35:47 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*==============================================================================
  7. TagOpeningAsync - Accounts A_TAG_OPENING add
==============================================================================*/
CREATE   PROCEDURE [Finance].[BillReco_OpeningTagUpdate]
    @TagAmount   NUMERIC(18,2),
    @AccountCode NVARCHAR(5)
AS
BEGIN
    UPDATE Finance.Accounts
    SET A_TAG_OPENING = ISNULL(A_TAG_OPENING, 0) + @TagAmount
    WHERE A_CODE = @AccountCode;
END

GO
/****** Object:  StoredProcedure [Finance].[BillReco_PartyTagReset]    Script Date: 14/10/2026 10:35:47 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*==============================================================================
  13. UntagAllPartyAsync - party voucher details reset
==============================================================================*/
CREATE   PROCEDURE [Finance].[BillReco_PartyTagReset]
    @AccountCode NVARCHAR(5)
AS
BEGIN
    UPDATE Finance.VOUCHER_DETAIL
    SET VD_BILL_VCH_TYPE = NULL, VD_BILL_VCH_NUMBER = NULL, VD_BILL_VCH_SRNO = NULL,
        VD_BILL_VCH_DATAPERIOD = NULL, VD_BILL_VCH_AMOUNT = 0
    WHERE VD_AC_CODE = @AccountCode;
END

GO
/****** Object:  StoredProcedure [Finance].[BillReco_SearchAccounts]    Script Date: 14/10/2026 10:35:47 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*==============================Finance@StoredProcedures=======================
== AUTHOR NAME : Raja
== CREATE DATE : 30 Sep 2026
== Finance Bill Reconciliation (Tag Debtors / Creditors)
  1. SearchAccountsAsync
==============================================================================*/
CREATE   PROCEDURE [Finance].[BillReco_SearchAccounts]
    @Term NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 50 A_CODE AS AccountCode, A_NAME AS AccountName
    FROM Finance.Accounts
    WHERE (@Term IS NULL OR @Term = '' OR A_CODE LIKE '%' + @Term + '%' OR A_NAME LIKE '%' + @Term + '%')
    ORDER BY A_NAME;
END

GO
/****** Object:  StoredProcedure [Finance].[BillReco_TaggingDataGet]    Script Date: 14/10/2026 10:35:47 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*==============================================================================
  3. GetTaggingDataAsync - debitSql / creditSql
     @IsDebit = 1 -> Debit entries, @IsDebit = 0 -> Credit entries
==============================================================================*/
CREATE   PROCEDURE [Finance].[BillReco_TaggingDataGet]
    @AccountCode NVARCHAR(5),
    @FromDate    DATETIME,
    @ToDate      DATETIME,
    @IsDebit     BIT,
    @OnlyBalance BIT,
    @RefFilter   NVARCHAR(50)  = NULL,
    @AmtFilter   NUMERIC(18,2) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
          A.VD_DATAPERIOD AS VdDataPeriod
        , A.VD_TYPE AS VdType
        , A.VD_NUMBER AS VdNumber
        , A.VD_SR_NO AS VdSrNo
        , V.V_DATE AS VdDate
        , A.VD_AMOUNT AS VdAmount
        , ISNULL(A.VD_BILL_VCH_AMOUNT, 0) AS TagAmount
        , (ISNULL(A.VD_AMOUNT, 0) - ISNULL(A.VD_BILL_VCH_AMOUNT, 0)) AS BalanceAmount
        , CAST(A.VD_REF_NO AS varchar(50)) AS VdRefNo
        , A.VD_REF_DATE AS VdRefDate
        , ISNULL(A.VD_CHQ_NO, PrSub.PrNo) AS VdChqNo
        , ISNULL(A.VD_CHQ_DATE, PrSub.PrDate) AS VdChqDate
        , PrSub.PrNo AS PrNo
        , PrSub.PrDate AS PrDate
        , A.VD_PONO AS PoNo
        , A.VD_PODATE AS PoDate
        , A.VD_BILL_VCH_TYPE AS BillVchType
        , A.VD_BILL_VCH_NUMBER AS BillVchNumber
        , A.VD_BILL_VCH_SRNO AS BillVchSrNo
        , A.VD_BILL_VCH_DATAPERIOD AS BillVchDataPeriod
    FROM Finance.VOUCHER_DETAIL A
    LEFT OUTER JOIN Finance.VOUCHER V ON V.V_TYPE = A.VD_TYPE
                                     AND V.V_NUMBER = A.VD_NUMBER
                                     AND V.V_DATAPERIOD = A.VD_DATAPERIOD
    OUTER APPLY (
        SELECT TOP 1 CAST(PR.PR_NUMBER AS varchar(50)) AS PrNo, PR.PR_Date AS PrDate
        FROM Sales.INVOICE INV
        INNER JOIN Sales.PAYMENT_RECEIPT PR ON PR.PR_DATAPERIOD = INV.I_PR_DATAPERIOD AND PR.PR_NUMBER = INV.I_PR_NUMBER
        WHERE INV.I_NUMBER = A.VD_REF_NO AND INV.I_DATE = A.VD_REF_DATE
    ) PrSub
    WHERE A.VD_AC_CODE = @AccountCode
      AND ISNULL(A.VD_CONTRA, 0) = 0
      AND (V.V_DATE IS NULL OR V.V_DATE BETWEEN @FromDate AND @ToDate)
      AND ((@IsDebit = 1 AND ISNULL(A.VD_DB_CR, 0) = 0) OR (@IsDebit = 0 AND ISNULL(A.VD_DB_CR, 0) <> 0))
      AND (@OnlyBalance = 0 OR (ISNULL(A.VD_AMOUNT, 0) - ISNULL(A.VD_BILL_VCH_AMOUNT, 0)) > 0)
      AND (@RefFilter IS NULL OR @RefFilter = ''
           OR (CAST(A.VD_REF_NO AS varchar(50)) LIKE '%' + @RefFilter + '%' OR A.VD_CHQ_NO LIKE '%' + @RefFilter + '%' OR PrSub.PrNo LIKE '%' + @RefFilter + '%'))
      AND (@AmtFilter IS NULL OR @AmtFilter <= 0
           OR (A.VD_AMOUNT = @AmtFilter OR (ISNULL(A.VD_AMOUNT, 0) - ISNULL(A.VD_BILL_VCH_AMOUNT, 0)) = @AmtFilter))
    ORDER BY V.V_DATE, A.VD_TYPE, A.VD_NUMBER, A.VD_SR_NO;
END

GO
/****** Object:  StoredProcedure [Finance].[BillReco_VoucherAmountUpdate]    Script Date: 14/10/2026 10:35:47 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*==============================================================================
  8. TagOpeningAsync - voucher detail amount add
==============================================================================*/
CREATE   PROCEDURE [Finance].[BillReco_VoucherAmountUpdate]
    @TagAmount  NUMERIC(18,2),
    @DataPeriod SMALLINT,
    @Type       NVARCHAR(2),
    @Number     INT,
    @SrNo       INT
AS
BEGIN
    UPDATE Finance.VOUCHER_DETAIL
    SET VD_BILL_VCH_AMOUNT = ISNULL(VD_BILL_VCH_AMOUNT, 0) + @TagAmount
    WHERE VD_DATAPERIOD = @DataPeriod AND VD_TYPE = @Type AND VD_NUMBER = @Number AND VD_SR_NO = @SrNo;
END

GO
/****** Object:  StoredProcedure [Finance].[BillReco_VoucherBalanceGet]    Script Date: 14/10/2026 10:35:47 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*==============================================================================
  4. TagVouchersAsync / TagOpeningAsync - getBalSql
==============================================================================*/
CREATE   PROCEDURE [Finance].[BillReco_VoucherBalanceGet]
    @DataPeriod SMALLINT,
    @Type       NVARCHAR(2),
    @Number     INT,
    @SrNo       INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT VD_AMOUNT, ISNULL(VD_BILL_VCH_AMOUNT, 0) AS TagAmount
    FROM Finance.VOUCHER_DETAIL WITH (UPDLOCK)
    WHERE VD_DATAPERIOD = @DataPeriod AND VD_TYPE = @Type AND VD_NUMBER = @Number AND VD_SR_NO = @SrNo;
END

GO
/****** Object:  StoredProcedure [Finance].[BillReco_VoucherLinkGet]    Script Date: 14/10/2026 10:35:47 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*==============================================================================
  9. UntagVoucherAsync - vch (linked row)
==============================================================================*/
CREATE   PROCEDURE [Finance].[BillReco_VoucherLinkGet]
    @DataPeriod SMALLINT,
    @Type       NVARCHAR(2),
    @Number     INT,
    @SrNo       INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT VD_AC_CODE AS AccountCode, VD_BILL_VCH_TYPE AS LinkedType, VD_BILL_VCH_NUMBER AS LinkedNumber,
           VD_BILL_VCH_SRNO AS LinkedSrNo, VD_BILL_VCH_DATAPERIOD AS LinkedDataPeriod,
           ISNULL(VD_BILL_VCH_AMOUNT, 0) AS TagAmount
    FROM Finance.VOUCHER_DETAIL WITH (UPDLOCK)
    WHERE VD_DATAPERIOD = @DataPeriod AND VD_TYPE = @Type AND VD_NUMBER = @Number AND VD_SR_NO = @SrNo;
END

GO
/****** Object:  StoredProcedure [Finance].[BillReco_VoucherLinkUpdate]    Script Date: 14/10/2026 10:35:47 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*==============================================================================
  5. TagVouchersAsync / AutoTagFifoAsync - link update
     @DataPeriod/@Type/@Number/@SrNo = 
==============================================================================*/
CREATE   PROCEDURE [Finance].[BillReco_VoucherLinkUpdate]
    @LinkType       NVARCHAR(2),
    @LinkNumber     INT,
    @LinkSrNo       SMALLINT,
    @LinkDataPeriod SMALLINT,
    @TagAmount      NUMERIC(18,2),
    @DataPeriod     SMALLINT,
    @Type           NVARCHAR(2),
    @Number         INT,
    @SrNo           INT
AS
BEGIN
    UPDATE Finance.VOUCHER_DETAIL
    SET VD_BILL_VCH_TYPE = @LinkType, VD_BILL_VCH_NUMBER = @LinkNumber, VD_BILL_VCH_SRNO = @LinkSrNo,
        VD_BILL_VCH_DATAPERIOD = @LinkDataPeriod, VD_BILL_VCH_AMOUNT = ISNULL(VD_BILL_VCH_AMOUNT, 0) + @TagAmount
    WHERE VD_DATAPERIOD = @DataPeriod AND VD_TYPE = @Type AND VD_NUMBER = @Number AND VD_SR_NO = @SrNo;
END

GO
/****** Object:  StoredProcedure [Finance].[BillReco_VoucherTagReset]    Script Date: 14/10/2026 10:35:47 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*==============================================================================
  10. UntagVoucherAsync - voucher tag reset (linked voucher + selected voucher)
==============================================================================*/
CREATE   PROCEDURE [Finance].[BillReco_VoucherTagReset]
    @DataPeriod SMALLINT,
    @Type       NVARCHAR(2),
    @Number     INT,
    @SrNo       INT
AS
BEGIN
    UPDATE Finance.VOUCHER_DETAIL
    SET VD_BILL_VCH_TYPE = NULL, VD_BILL_VCH_NUMBER = NULL, VD_BILL_VCH_SRNO = NULL,
        VD_BILL_VCH_DATAPERIOD = NULL, VD_BILL_VCH_AMOUNT = 0
    WHERE VD_DATAPERIOD = @DataPeriod AND VD_TYPE = @Type AND VD_NUMBER = @Number AND VD_SR_NO = @SrNo;
END

GO
