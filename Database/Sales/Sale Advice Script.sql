USE [DigisureERP]
GO
/****** Object:  StoredProcedure [Sales].[Sale_Advice_Update]    Script Date: 07-Oct-26 6:05:41 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Sales].[Sale_Advice_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Sales].[Sale_Advice_Update]
GO
/****** Object:  StoredProcedure [Sales].[Sale_Advice_Insert]    Script Date: 07-Oct-26 6:05:41 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Sales].[Sale_Advice_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Sales].[Sale_Advice_Insert]
GO
/****** Object:  StoredProcedure [Sales].[Sale_Advice_GetAll]    Script Date: 07-Oct-26 6:05:41 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Sales].[Sale_Advice_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Sales].[Sale_Advice_GetAll]
GO
/****** Object:  StoredProcedure [Sales].[Sale_Advice_Get]    Script Date: 07-Oct-26 6:05:41 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Sales].[Sale_Advice_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Sales].[Sale_Advice_Get]
GO
/****** Object:  StoredProcedure [Sales].[Sale_Advice_Detail_Get]    Script Date: 07-Oct-26 6:05:41 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Sales].[Sale_Advice_Detail_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Sales].[Sale_Advice_Detail_Get]
GO
/****** Object:  StoredProcedure [Sales].[Sale_Advice_Delete]    Script Date: 07-Oct-26 6:05:41 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Sales].[Sale_Advice_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Sales].[Sale_Advice_Delete]
GO
/****** Object:  StoredProcedure [Sales].[Sale_Advice_Delete]    Script Date: 07-Oct-26 6:05:41 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- Sale Advice: Delete, Get, Detail_Get, GetAll, Update
-- (Insert alag file mein: Sale_Advice_Insert.sql)
-- Data Period request se nahi aata -> sab SP mein @DataPeriod = 501 default.
-- ======================================================================


-- ======================================================================
-- DELETE
-- Fix: @DataPeriod ko default diya (repository sirf SaleAdviceNumber bhejta hai).
-- Safety: lifting ho chuki ho to delete nahi hota.
-- ======================================================================
CREATE   PROCEDURE [Sales].[Sale_Advice_Delete]
(
    @SaleAdviceNumber       INT,
    @DataPeriod             SMALLINT = 501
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
          AND [SA_NO] = @SaleAdviceNumber
    )
    BEGIN
        SELECT Message = 'SALE ADVICE not found.'
             , Success = 'FALSE'
             , Code    = '404';
        RETURN;
    END

    IF EXISTS
    (
        SELECT 1
        FROM [Sales].[SA_QUOTA]
        WHERE [Sq_Dataperiod] = @DataPeriod
          AND [SQ_NO] = @SaleAdviceNumber
          AND ISNULL([SQ_LIFT_QTY], 0) > 0
    )
    BEGIN
        SELECT Message = 'Lifting already done against this SALE ADVICE. It cannot be deleted.'
             , Success = 'FALSE'
             , Code    = '409';
        RETURN;
    END

    -- VALIDATION -------- END


    DECLARE @own BIT = CASE WHEN @@TRANCOUNT = 0 THEN 1 ELSE 0 END;

    -- DELETE STATEMENTS FOR PROCEDURE HERE
    BEGIN TRY

        IF @own = 1 BEGIN TRAN; ELSE SAVE TRAN SaleAdviceDelete;

        -- DELETE DETAIL (FK_Sales_Advice ki wajah se pehle)
        DELETE FROM [Sales].[SA_QUOTA]
        WHERE [Sq_Dataperiod] = @DataPeriod
          AND [SQ_NO] = @SaleAdviceNumber;

        -- DELETE MASTER
        DELETE FROM [Sales].[SALE_ADVICE]
        WHERE [SA_Dataperiod] = @DataPeriod
          AND [SA_NO] = @SaleAdviceNumber;

        IF @own = 1 COMMIT TRAN;

        SELECT Message = 'SALE ADVICE deleted successfully.'
             , Success = 'TRUE'
             , Code    = '203';

    END TRY

    BEGIN CATCH

        IF XACT_STATE() = -1 ROLLBACK TRAN;
        ELSE IF @own = 1 AND @@TRANCOUNT > 0 ROLLBACK TRAN;
        ELSE IF @own = 0 ROLLBACK TRAN SaleAdviceDelete;

        SELECT Message = ERROR_MESSAGE()
             , Success = 'FALSE'
             , Code    = '403';

    END CATCH

END
GO
/****** Object:  StoredProcedure [Sales].[Sale_Advice_Detail_Get]    Script Date: 07-Oct-26 6:05:41 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


-- ======================================================================
-- DETAIL GET  (repository GetByIdAsync isko call karta hai)
-- NOTE: agar ye SP pehle se hai to CREATE OR ALTER usse overwrite karega.
-- ======================================================================
CREATE   PROCEDURE [Sales].[Sale_Advice_Detail_Get]
(
    @SaleAdviceNumber       INT,
    @DataPeriod             SMALLINT = 501
)
AS
BEGIN

    SET NOCOUNT ON;

    SELECT
          [Sq_Dataperiod]   AS [DataPeriod]
        , [SQ_NO]           AS [SaleAdviceNumber]
        , [SQ_SR_NO]        AS [SerialNumber]
        , [SQ_PRODUCT]      AS [ProductCode]
        , [SQ_GRADE]        AS [ProductGradeCode]
        , [SQ_QTY]          AS [Quantity]
        , [SQ_RATE]         AS [Rate]
        , [Sq_Season]       AS [Season]
    FROM [Sales].[SA_QUOTA]
    WHERE [Sq_Dataperiod] = @DataPeriod
      AND [SQ_NO] = @SaleAdviceNumber
    ORDER BY [SQ_SR_NO];

END
GO
/****** Object:  StoredProcedure [Sales].[Sale_Advice_Get]    Script Date: 07-Oct-26 6:05:41 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


-- ======================================================================
-- GET (header)
-- Fix: @DataPeriod default.
-- ======================================================================
CREATE   PROCEDURE [Sales].[Sale_Advice_Get]
(
    @SaleAdviceNumber       INT,
    @DataPeriod             SMALLINT = 501
)
AS
BEGIN

    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;

    BEGIN TRY

        SELECT
              [SA_Dataperiod]     AS [DataPeriod]
            , [SA_NO]             AS [SaleAdviceNumber]
            , [SA_AGENT]          AS [AgentCode]
            , [SA_DT_FR]          AS [ValidFromDate]
            , [SA_DT_TL]          AS [ValidTillDate]
            , [SA_TOTAL_QTY]      AS [TotalQuantity]
            , [SA_Reference_No]   AS [ReferenceNumber]
            , [SA_Approved_By]    AS [ApprovedBy]
            , [SA_Approved_Date]  AS [ApprovedDate]
        FROM [Sales].[SALE_ADVICE]
        WHERE [SA_Dataperiod] = @DataPeriod
          AND [SA_NO] = @SaleAdviceNumber;

    END TRY

    BEGIN CATCH

        SELECT Message = ERROR_MESSAGE()
             , Success = 'FALSE'
             , Code    = '403';

    END CATCH

END
GO
/****** Object:  StoredProcedure [Sales].[Sale_Advice_GetAll]    Script Date: 07-Oct-26 6:05:41 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


-- ======================================================================
-- GET ALL
-- Fix: sirf current period (501). Join waisa hi (master x detail).
-- ======================================================================
CREATE   PROCEDURE [Sales].[Sale_Advice_GetAll]
(
    @DataPeriod             SMALLINT = 501
)
AS
BEGIN

    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;

    BEGIN TRY

        SELECT
              SA.[SA_Dataperiod]      AS [DataPeriod]
            , SA.[SA_NO]              AS [SaleAdviceNumber]
            , SA.[SA_AGENT]           AS [AgentCode]
            , SA.[SA_DT_FR]           AS [ValidFromDate]
            , SA.[SA_DT_TL]           AS [ValidTillDate]
            , SA.[SA_TOTAL_QTY]       AS [TotalQuantity]
            , SA.[SA_Reference_No]    AS [ReferenceNumber]
            , SA.[SA_Approved_By]     AS [ApprovedBy]
            , SA.[SA_Approved_Date]   AS [ApprovedDate]

            , SQ.[SQ_SR_NO]           AS [SerialNumber]
            , SQ.[SQ_PRODUCT]         AS [ProductCode]
            , SQ.[SQ_GRADE]           AS [ProductGradeCode]
            , SQ.[SQ_QTY]             AS [Quantity]
            , SQ.[SQ_RATE]            AS [Rate]
            , SQ.[Sq_Season]          AS [Season]

        FROM [Sales].[SALE_ADVICE] SA

        LEFT JOIN [Sales].[SA_QUOTA] SQ
            ON SQ.[Sq_Dataperiod] = SA.[SA_Dataperiod]
           AND SQ.[SQ_NO]         = SA.[SA_NO]

        WHERE SA.[SA_Dataperiod] = @DataPeriod

        ORDER BY
              SA.[SA_NO] DESC
            , SQ.[SQ_SR_NO];

    END TRY

    BEGIN CATCH

        SELECT Message = ERROR_MESSAGE()
             , Success = 'FALSE'
             , Code    = '403';

    END CATCH

END
GO
/****** Object:  StoredProcedure [Sales].[Sale_Advice_Insert]    Script Date: 07-Oct-26 6:05:41 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Gaurav Shukla
-- CREATE DATE  : 06 Oct 2026
-- DESCRIPTION  : IT WILL INSERT SALE ADVICE DATA (HEADER + DETAILS)
--                Sirf wahi values jo form mein hain. Data Period request
--                mein nahi aata, SP andar se nikalta hai.
--
-- @DetailsJson : [{"ProductCode":1,"ProductGradeCode":2,"Quantity":10.5,
--                  "Rate":3200,"Season":"2026-27"}]
--                SQ_SR_NO (PK) array position se bante hain: 1, 2, 3...
-- ======================================================================

CREATE   PROCEDURE [Sales].[Sale_Advice_Insert]
(
    @SaleAdviceNumber       INT,

    -- SALE ADVICE
    @ValidFromDate          DATETIME,
    @ValidTillDate          DATETIME,
    @AgentCode              INT = NULL,
    @ReferenceNumber        NVARCHAR(30) = NULL,
    @ApprovedBy             NVARCHAR(3) = NULL,
    @ApprovedDate           DATETIME = NULL,
    @TotalQuantity          NUMERIC(18,1) = NULL,

    -- SALE ADVICE DETAIL (Product, Grade, Rate, Qty, Season)
    @DetailsJson            NVARCHAR(MAX),

    -- Form/request se nahi aata. Current period code, naye saal mein sirf yahan badalna hai.
    @DataPeriod             SMALLINT = 501
)
AS
BEGIN

    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;

    -- VALIDATION -------- START

    IF EXISTS (SELECT 1 FROM [Sales].[SALE_ADVICE]
               WHERE [SA_Dataperiod] = @DataPeriod AND [SA_NO] = @SaleAdviceNumber)
    BEGIN
        SELECT Message = 'Sale Advice No already exists for this period.'
             , Success = 'FALSE'
             , Code    = '409';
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

    -- VALIDATION -------- END


    DECLARE @own BIT = CASE WHEN @@TRANCOUNT = 0 THEN 1 ELSE 0 END;

    -- INSERT STATEMENTS FOR PROCEDURE HERE
    BEGIN TRY

        IF @own = 1 BEGIN TRAN; ELSE SAVE TRAN SaleAdviceInsert;

        INSERT INTO [Sales].[SALE_ADVICE]
        (
            [SA_Dataperiod],
            [SA_NO],
            [SA_AGENT],
            [SA_DT_FR],
            [SA_DT_TL],
            [SA_TOTAL_QTY],
            [SA_Reference_No],
            [SA_Approved_By],
            [SA_Approved_Date]
        )
        VALUES
        (
            @DataPeriod,
            @SaleAdviceNumber,
            @AgentCode,
            @ValidFromDate,
            @ValidTillDate,
            @TotalQuantity,
            @ReferenceNumber,
            @ApprovedBy,
            @ApprovedDate
        );


        -- DETAILS (header ke baad, FK_Sales_Advice ki wajah se)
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
            @SaleAdviceNumber,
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
            Quantity          NUMERIC(18,2) '$.Quantity',
            Rate              NUMERIC(18,5) '$.Rate',
            Season            NVARCHAR(10)  '$.Season'
        ) d;

        IF @own = 1 COMMIT TRAN;

        SELECT
              Message = 'SALE ADVICE saved successfully.'
            , Success = 'TRUE'
            , Code    = '201';

    END TRY

    BEGIN CATCH

        IF XACT_STATE() = -1 ROLLBACK TRAN;
        ELSE IF @own = 1 AND @@TRANCOUNT > 0 ROLLBACK TRAN;
        ELSE IF @own = 0 ROLLBACK TRAN SaleAdviceInsert;

        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '403';

    END CATCH

END
GO
/****** Object:  StoredProcedure [Sales].[Sale_Advice_Update]    Script Date: 07-Oct-26 6:05:41 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


-- ======================================================================
-- UPDATE (header + saari details, ek call)
-- Fix 1: single-detail params ki jagah @DetailsJson (repository details nahi bhejta tha)
-- Fix 2: SQ_LIFT_QTY / SQ_LIFT_RATE delete-reinsert mein mit jaate the.
--        Ab line (Product + Grade) ke hisaab se wapas lag jaate hain.
--        Jis line par lifting ho chuki ho, use hata ya badal nahi sakte.
-- ======================================================================
CREATE   PROCEDURE [Sales].[Sale_Advice_Update]
(
    @SaleAdviceNumber       INT,

    -- SALE ADVICE
    @ValidFromDate          DATETIME,
    @ValidTillDate          DATETIME,
    @AgentCode              INT = NULL,
    @ReferenceNumber        NVARCHAR(30) = NULL,
    @ApprovedBy             NVARCHAR(3) = NULL,
    @ApprovedDate           DATETIME = NULL,
    @TotalQuantity          NUMERIC(18,1) = NULL,

    -- SALE ADVICE DETAIL (Product, Grade, Rate, Qty, Season) JSON mein
    @DetailsJson            NVARCHAR(MAX),

    @DataPeriod             SMALLINT = 501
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
          AND [SA_NO] = @SaleAdviceNumber
    )
    BEGIN
        SELECT Message = 'SALE ADVICE not found.'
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

    -- Nayi detail rows (SQ_SR_NO = array position + 1)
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

    -- Purani rows (lifting data ke saath)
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
          AND [SQ_NO] = @SaleAdviceNumber;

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

    -- UPDATE STATEMENTS FOR PROCEDURE HERE
    BEGIN TRY

        IF @own = 1 BEGIN TRAN; ELSE SAVE TRAN SaleAdviceUpdate;

        -- UPDATE MASTER
        UPDATE [Sales].[SALE_ADVICE]
        SET
              [SA_AGENT]          = @AgentCode
            , [SA_DT_FR]          = @ValidFromDate
            , [SA_DT_TL]          = @ValidTillDate
            , [SA_TOTAL_QTY]      = @TotalQuantity
            , [SA_Reference_No]   = @ReferenceNumber
            , [SA_Approved_By]    = @ApprovedBy
            , [SA_Approved_Date]  = @ApprovedDate
        WHERE [SA_Dataperiod] = @DataPeriod
          AND [SA_NO] = @SaleAdviceNumber;

        -- DELETE EXISTING DETAIL
        DELETE FROM [Sales].[SA_QUOTA]
        WHERE [Sq_Dataperiod] = @DataPeriod
          AND [SQ_NO] = @SaleAdviceNumber;

        -- INSERT UPDATED DETAIL (purani lifting qty/rate wapas)
        INSERT INTO [Sales].[SA_QUOTA]
        (
              [Sq_Dataperiod]
            , [SQ_NO]
            , [SQ_SR_NO]
            , [SQ_PRODUCT]
            , [SQ_GRADE]
            , [SQ_QTY]
            , [SQ_RATE]
            , [SQ_LIFT_QTY]
            , [SQ_LIFT_RATE]
            , [Sq_Season]
        )
        SELECT
              @DataPeriod
            , @SaleAdviceNumber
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

        SELECT Message = 'SALE ADVICE updated successfully.'
             , Success = 'TRUE'
             , Code    = '202';

    END TRY

    BEGIN CATCH

        IF XACT_STATE() = -1 ROLLBACK TRAN;
        ELSE IF @own = 1 AND @@TRANCOUNT > 0 ROLLBACK TRAN;
        ELSE IF @own = 0 ROLLBACK TRAN SaleAdviceUpdate;

        SELECT Message = ERROR_MESSAGE()
             , Success = 'FALSE'
             , Code    = '403';

    END CATCH

END
GO
