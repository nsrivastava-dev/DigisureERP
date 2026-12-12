USE [DigisureERP_Dev]
GO
/****** Object:  StoredProcedure [Sales].[Sale_Order_Update]    Script Date: 13-Oct-26 1:03:41 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Sales].[Sale_Order_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Sales].[Sale_Order_Update]
GO
/****** Object:  StoredProcedure [Sales].[Sale_Order_Insert]    Script Date: 13-Oct-26 1:03:41 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Sales].[Sale_Order_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Sales].[Sale_Order_Insert]
GO
/****** Object:  StoredProcedure [Sales].[Sale_Order_GetAll]    Script Date: 13-Oct-26 1:03:41 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Sales].[Sale_Order_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Sales].[Sale_Order_GetAll]
GO
/****** Object:  StoredProcedure [Sales].[Sale_Order_Get]    Script Date: 13-Oct-26 1:03:41 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Sales].[Sale_Order_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Sales].[Sale_Order_Get]
GO
/****** Object:  StoredProcedure [Sales].[Sale_Order_Detail_Get]    Script Date: 13-Oct-26 1:03:41 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Sales].[Sale_Order_Detail_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Sales].[Sale_Order_Detail_Get]
GO
/****** Object:  StoredProcedure [Sales].[Sale_Order_Delete]    Script Date: 13-Oct-26 1:03:41 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Sales].[Sale_Order_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Sales].[Sale_Order_Delete]
GO
/****** Object:  StoredProcedure [Sales].[Sale_Order_Delete]    Script Date: 13-Oct-26 1:03:41 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [Sales].[Sale_Order_Delete]
(
    @SaleOrderNumber INT,
    @DataPeriod      SMALLINT = 501
)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM [Sales].[SALE_ADVICE]
                   WHERE SA_Dataperiod = @DataPeriod AND SA_NO = @SaleOrderNumber
                     AND SA_PARTY IS NOT NULL)
    BEGIN
        SELECT Message = 'SALE ORDER not found.', Success = 'FALSE', Code = '404';
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM [Sales].[SA_QUOTA]
               WHERE Sq_Dataperiod = @DataPeriod AND SQ_NO = @SaleOrderNumber
                 AND ISNULL(SQ_LIFT_QTY, 0) > 0)
    BEGIN
        SELECT Message = 'Lifting already done, Sale Order cannot be deleted.',
               Success = 'FALSE', Code = '409';
        RETURN;
    END

    DECLARE @own BIT = CASE WHEN @@TRANCOUNT = 0 THEN 1 ELSE 0 END;

    BEGIN TRY
        IF @own = 1 BEGIN TRAN; ELSE SAVE TRAN SaleOrderDelete;

        DELETE FROM [Sales].[SA_QUOTA]
        WHERE Sq_Dataperiod = @DataPeriod AND SQ_NO = @SaleOrderNumber;

        DELETE FROM [Sales].[SALE_ADVICE]
        WHERE SA_Dataperiod = @DataPeriod AND SA_NO = @SaleOrderNumber
          AND SA_PARTY IS NOT NULL;

        IF @own = 1 COMMIT TRAN;

        SELECT Message = 'SALE ORDER deleted successfully.', Success = 'TRUE', Code = '200';
    END TRY
    BEGIN CATCH
        IF XACT_STATE() = -1 ROLLBACK TRAN;
        ELSE IF @own = 1 AND @@TRANCOUNT > 0 ROLLBACK TRAN;
        ELSE IF @own = 0 ROLLBACK TRAN SaleOrderDelete;

        SELECT Message = ERROR_MESSAGE(), Success = 'FALSE', Code = '403';
    END CATCH
END
GO
/****** Object:  StoredProcedure [Sales].[Sale_Order_Detail_Get]    Script Date: 13-Oct-26 1:03:41 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [Sales].[Sale_Order_Detail_Get]
(
    @SaleOrderNumber INT,
    @DataPeriod SMALLINT = 501
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
          Sq_Dataperiod AS DataPeriod
        , SQ_NO         AS SaleOrderNumber
        , SQ_SR_NO      AS SerialNumber
        , SQ_PRODUCT    AS ProductCode
        , SQ_GRADE      AS ProductGradeCode
        , SQ_QTY        AS Quantity
        , SQ_RATE       AS Rate
        , Sq_Season     AS Season
    FROM [Sales].[SA_QUOTA]
    WHERE Sq_Dataperiod = @DataPeriod
      AND SQ_NO = @SaleOrderNumber
    ORDER BY SQ_SR_NO;
END
GO
/****** Object:  StoredProcedure [Sales].[Sale_Order_Get]    Script Date: 13-Oct-26 1:03:41 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [Sales].[Sale_Order_Get]
(
    @SaleOrderNumber INT,
    @DataPeriod SMALLINT = 501
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
          SA.SA_Dataperiod      AS DataPeriod
        , SA.SA_NO              AS SaleOrderNumber
        , SA.SA_PARTY           AS PartyCode
        , SA.SA_DT_FR           AS ValidFromDate
        , SA.SA_DT_TL           AS ValidTillDate
        , SA.SA_TOTAL_QTY       AS TotalQuantity
        , SA.SA_Reference_No    AS ReferenceNumber
        , SA.SA_PARTY_ORDER_NO  AS PartyOrderNumber
        , SA.SA_ORDER_DATE      AS OrderDate
        , SA.SA_Closed          AS IsClosed
        , SA.SA_Closed_Reason   AS ClosedReason
        , SA.SA_Approved_By     AS ApprovedBy
        , SA.SA_Approved_Date   AS ApprovedDate
    FROM [Sales].[SALE_ADVICE] SA
    WHERE SA.SA_Dataperiod = @DataPeriod
      AND SA.SA_NO = @SaleOrderNumber
      AND SA.SA_PARTY IS NOT NULL;
END
GO
/****** Object:  StoredProcedure [Sales].[Sale_Order_GetAll]    Script Date: 13-Oct-26 1:03:41 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [Sales].[Sale_Order_GetAll]
(
    @DataPeriod SMALLINT = 501,
    @PartyCode INT = NULL,
    @SaleOrderNumber INT = NULL,
    @DateFrom DATETIME = NULL,
    @DateTill DATETIME = NULL,
    @IsClosed BIT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
          SA.SA_Dataperiod      AS DataPeriod
        , SA.SA_NO              AS SaleOrderNumber
        , SA.SA_PARTY           AS PartyCode
        , SA.SA_DT_FR           AS ValidFromDate
        , SA.SA_DT_TL           AS ValidTillDate
        , SA.SA_TOTAL_QTY       AS TotalQuantity
        , SA.SA_Reference_No    AS ReferenceNumber
        , SA.SA_PARTY_ORDER_NO  AS PartyOrderNumber
        , SA.SA_ORDER_DATE      AS OrderDate
        , SA.SA_Closed          AS IsClosed
        , SA.SA_Closed_Reason   AS ClosedReason
        , SA.SA_Approved_By     AS ApprovedBy
        , SA.SA_Approved_Date   AS ApprovedDate
    FROM [Sales].[SALE_ADVICE] SA
    WHERE SA.SA_Dataperiod = @DataPeriod
      AND SA.SA_PARTY IS NOT NULL          -- sirf Sale Order
      AND (@PartyCode IS NULL OR SA.SA_PARTY = @PartyCode)
      AND (@SaleOrderNumber IS NULL OR SA.SA_NO = @SaleOrderNumber)
      AND (@DateFrom IS NULL OR SA.SA_DT_FR >= @DateFrom)
      AND (@DateTill IS NULL OR SA.SA_DT_FR < DATEADD(DAY, 1, @DateTill))
      AND (@IsClosed IS NULL OR SA.SA_Closed = @IsClosed)
    ORDER BY SA.SA_NO DESC;
END
GO
/****** Object:  StoredProcedure [Sales].[Sale_Order_Insert]    Script Date: 13-Oct-26 1:03:41 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Gaurav Shukla>
-- Create date: <13.10.2026>
-- Description:	<Sale Order Insert>
-- =============================================
CREATE   PROCEDURE [Sales].[Sale_Order_Insert]
(
    @SaleOrderNumber       INT,

    -- SALE ADVICE
    @PartyCode              INT,
    @ValidFromDate          DATETIME,
    @ValidTillDate          DATETIME,
    @ReferenceNumber        NVARCHAR(500) = NULL,
    @PartyOrderNumber       NVARCHAR(25) = NULL,
    @OrderDate              DATETIME = NULL,
    @IsClosed               BIT = NULL,
    @ClosedReason           NVARCHAR(500) = NULL,
    @ApprovedBy             NVARCHAR(3) = NULL,
    @ApprovedDate           DATETIME = NULL,
    @TotalQuantity          NUMERIC(18,1) = NULL,

    -- SALE ADVICE DETAIL
    @DetailsJson            NVARCHAR(MAX),

    -- Current period code
    @DataPeriod             SMALLINT = 501
)
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;
        -- VALIDATION -------- START

    IF EXISTS
    (
        SELECT 1
        FROM [Sales].[SALE_ADVICE]
        WHERE [SA_Dataperiod] = @DataPeriod
          AND [SA_NO] = @SaleOrderNumber
    )
    BEGIN
        SELECT Message = 'Sale Order No already exists for this period.',
               Success = 'FALSE',
               Code = '409';
        RETURN;
    END

    IF @ValidTillDate < @ValidFromDate
    BEGIN
        SELECT Message = 'Valid Till cannot be before Valid From.',
               Success = 'FALSE',
               Code = '400';
        RETURN;
    END

    IF ISJSON(@DetailsJson) = 0
       OR NOT EXISTS (SELECT 1 FROM OPENJSON(@DetailsJson))
    BEGIN
        SELECT Message = 'At least one valid detail is required.',
               Success = 'FALSE',
               Code = '400';
        RETURN;
    END

    -- VALIDATION -------- END

    DECLARE @own BIT = CASE WHEN @@TRANCOUNT = 0 THEN 1 ELSE 0 END;

    BEGIN TRY

        IF @own = 1
            BEGIN TRAN;
        ELSE
            SAVE TRAN SaleAdviceInsert;

        INSERT INTO [Sales].[SALE_ADVICE]
        (
            [SA_Dataperiod],
            [SA_NO],
            [SA_AGENT],
            [SA_PARTY],
            [SA_DT_FR],
            [SA_DT_TL],
            [SA_TOTAL_QTY],
            [SA_Reference_No],
            [SA_PARTY_ORDER_NO],
            [SA_ORDER_DATE],
            [SA_Closed],
            [SA_Closed_Reason],
            [SA_Approved_By],
            [SA_Approved_Date]
        )
        VALUES
        (
            @DataPeriod,
            @SaleOrderNumber,
            0,
            @PartyCode,
            @ValidFromDate,
            @ValidTillDate,
            @TotalQuantity,
            @ReferenceNumber,
            @PartyOrderNumber,
            @OrderDate,
            @IsClosed,
            @ClosedReason,
            @ApprovedBy,
            @ApprovedDate
        );

        -- DETAILS
        INSERT INTO [Sales].[SA_QUOTA]
        (
            [Sq_Dataperiod],
            [SQ_NO],
            [SQ_SR_NO],
            [SQ_PRODUCT],
            [SQ_GRADE],
            [SQ_QTY],
            [SQ_RATE],
            [Sq_Season]
        )
        SELECT
            @DataPeriod,
            @SaleOrderNumber,
            CAST(j.[key] AS TINYINT) + 1,
            d.ProductCode,
            d.ProductGradeCode,
            d.Quantity,
            d.Rate,
            d.Season
        FROM OPENJSON(@DetailsJson) j
        CROSS APPLY OPENJSON(j.[value])
        WITH
        (
            ProductCode       TINYINT       '$.ProductCode',
            ProductGradeCode  TINYINT       '$.ProductGradeCode',
            Quantity          NUMERIC(18,2)  '$.Quantity',
            Rate              NUMERIC(18,5)  '$.Rate',
            Season            NVARCHAR(10)   '$.Season'
        ) d;

        IF @own = 1
            COMMIT TRAN;

        SELECT Message = 'SALE ORDER saved successfully.',
               Success = 'TRUE',
               Code = '201';

    END TRY
    BEGIN CATCH

        IF XACT_STATE() = -1
            ROLLBACK TRAN;
        ELSE IF @own = 1 AND @@TRANCOUNT > 0
            ROLLBACK TRAN;
        ELSE IF @own = 0
            ROLLBACK TRAN SaleAdviceInsert;

        SELECT Message = ERROR_MESSAGE(),
               Success = 'FALSE',
               Code = '403';

    END CATCH
END
GO
/****** Object:  StoredProcedure [Sales].[Sale_Order_Update]    Script Date: 13-Oct-26 1:03:41 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [Sales].[Sale_Order_Update]
(
    @SaleOrderNumber    INT,

    -- SALE ORDER
    @PartyCode          INT,
    @ValidFromDate      DATETIME,
    @ValidTillDate      DATETIME,
    @ReferenceNumber    NVARCHAR(500) = NULL,
    @PartyOrderNumber   NVARCHAR(25)  = NULL,
    @OrderDate          DATETIME      = NULL,
    @IsClosed           BIT           = NULL,
    @ClosedReason       NVARCHAR(500) = NULL,
    @ApprovedBy         NVARCHAR(3)   = NULL,
    @ApprovedDate       DATETIME      = NULL,
    @TotalQuantity      NUMERIC(18,1) = NULL,

    -- DETAILS
    @DetailsJson        NVARCHAR(MAX),

    @DataPeriod         SMALLINT = 501
)
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;

    -- VALIDATION -------- START

    IF NOT EXISTS
    (
        SELECT 1
        FROM [Sales].[SALE_ADVICE]
        WHERE [SA_Dataperiod] = @DataPeriod
          AND [SA_NO] = @SaleOrderNumber
          AND [SA_PARTY] IS NOT NULL
    )
    BEGIN
        SELECT Message = 'SALE ORDER not found.'
             , Success = 'FALSE'
             , Code    = '404';
        RETURN;
    END

    IF @ValidTillDate < @ValidFromDate
    BEGIN
        SELECT Message = 'Valid Till cannot be before Valid From.'
             , Success = 'FALSE'
             , Code    = '400';
        RETURN;
    END

    IF ISJSON(@DetailsJson) = 0 OR NOT EXISTS (SELECT 1 FROM OPENJSON(@DetailsJson))
    BEGIN
        SELECT Message = 'At least one valid detail is required.'
             , Success = 'FALSE'
             , Code    = '400';
        RETURN;
    END

    DECLARE @New TABLE
    (
        SerialNumber      TINYINT,
        ProductCode       TINYINT,
        ProductGradeCode  TINYINT,
        Quantity          NUMERIC(18,2),
        Rate              NUMERIC(18,5),
        Season            NVARCHAR(10),
        Rn                INT
    );

    DECLARE @Old TABLE
    (
        ProductCode       TINYINT,
        ProductGradeCode  TINYINT,
        LiftQty           NUMERIC(18,2),
        LiftRate          NUMERIC(18,5),
        Rn                INT
    );

    BEGIN TRY

        INSERT INTO @New
        SELECT
              CAST(j.[key] AS TINYINT) + 1
            , d.ProductCode
            , d.ProductGradeCode
            , d.Quantity
            , d.Rate
            , d.Season
            , ROW_NUMBER() OVER (PARTITION BY d.ProductCode, d.ProductGradeCode
                                 ORDER BY CAST(j.[key] AS INT))
        FROM OPENJSON(@DetailsJson) j
        CROSS APPLY OPENJSON(j.[value])
        WITH
        (
            ProductCode       TINYINT       '$.ProductCode',
            ProductGradeCode  TINYINT       '$.ProductGradeCode',
            Quantity          NUMERIC(18,2) '$.Quantity',
            Rate              NUMERIC(18,5) '$.Rate',
            Season            NVARCHAR(10)  '$.Season'
        ) d;

        INSERT INTO @Old
        SELECT
              [SQ_PRODUCT]
            , [SQ_GRADE]
            , [SQ_LIFT_QTY]
            , [SQ_LIFT_RATE]
            , ROW_NUMBER() OVER (PARTITION BY [SQ_PRODUCT], [SQ_GRADE] ORDER BY [SQ_SR_NO])
        FROM [Sales].[SA_QUOTA]
        WHERE [Sq_Dataperiod] = @DataPeriod
          AND [SQ_NO] = @SaleOrderNumber;

    END TRY
    BEGIN CATCH
        SELECT Message = ERROR_MESSAGE(), Success = 'FALSE', Code = '400';
        RETURN;
    END CATCH

    -- Lifting wali line hata/badal nahi sakte
    IF EXISTS
    (
        SELECT 1
        FROM @Old o
        WHERE ISNULL(o.LiftQty, 0) > 0
          AND NOT EXISTS
          (
              SELECT 1
              FROM @New n
              WHERE n.ProductCode      = o.ProductCode
                AND n.ProductGradeCode = o.ProductGradeCode
                AND n.Rn               = o.Rn
          )
    )
    BEGIN
        SELECT Message = 'A line with lifting already done cannot be removed or changed.'
             , Success = 'FALSE'
             , Code    = '409';
        RETURN;
    END

    -- VALIDATION -------- END

    DECLARE @own BIT = CASE WHEN @@TRANCOUNT = 0 THEN 1 ELSE 0 END;

    BEGIN TRY

        IF @own = 1 BEGIN TRAN; ELSE SAVE TRAN SaleOrderUpdate;

        -- MASTER (SA_AGENT ko touch nahi kar rahe)
        UPDATE [Sales].[SALE_ADVICE]
        SET
              [SA_PARTY]           = @PartyCode
            , [SA_DT_FR]           = @ValidFromDate
            , [SA_DT_TL]           = @ValidTillDate
            , [SA_TOTAL_QTY]       = @TotalQuantity
            , [SA_Reference_No]    = @ReferenceNumber
            , [SA_PARTY_ORDER_NO]  = @PartyOrderNumber
            , [SA_ORDER_DATE]      = @OrderDate
            , [SA_Closed]          = @IsClosed
            , [SA_Closed_Reason]   = @ClosedReason
            , [SA_Approved_By]     = @ApprovedBy
            , [SA_Approved_Date]   = @ApprovedDate
        WHERE [SA_Dataperiod] = @DataPeriod
          AND [SA_NO] = @SaleOrderNumber
          AND [SA_PARTY] IS NOT NULL;

        -- DETAILS: delete + reinsert (purani lifting wapas)
        DELETE FROM [Sales].[SA_QUOTA]
        WHERE [Sq_Dataperiod] = @DataPeriod
          AND [SQ_NO] = @SaleOrderNumber;

        INSERT INTO [Sales].[SA_QUOTA]
        (
              [Sq_Dataperiod], [SQ_NO], [SQ_SR_NO], [SQ_PRODUCT], [SQ_GRADE]
            , [SQ_QTY], [SQ_RATE], [SQ_LIFT_QTY], [SQ_LIFT_RATE], [Sq_Season]
        )
        SELECT
              @DataPeriod
            , @SaleOrderNumber
            , n.SerialNumber
            , n.ProductCode
            , n.ProductGradeCode
            , n.Quantity
            , n.Rate
            , o.LiftQty
            , o.LiftRate
            , n.Season
        FROM @New n
        LEFT JOIN @Old o
               ON o.ProductCode      = n.ProductCode
              AND o.ProductGradeCode = n.ProductGradeCode
              AND o.Rn               = n.Rn;

        IF @own = 1 COMMIT TRAN;

        SELECT Message = 'SALE ORDER updated successfully.'
             , Success = 'TRUE'
             , Code    = '202';

    END TRY
    BEGIN CATCH

        IF XACT_STATE() = -1 ROLLBACK TRAN;
        ELSE IF @own = 1 AND @@TRANCOUNT > 0 ROLLBACK TRAN;
        ELSE IF @own = 0 ROLLBACK TRAN SaleOrderUpdate;

        SELECT Message = ERROR_MESSAGE()
             , Success = 'FALSE'
             , Code    = '403';

    END CATCH
END
GO
