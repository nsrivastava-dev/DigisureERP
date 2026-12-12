USE [DigisureERP]
GO
/****** Object:  StoredProcedure [Gate].[Truck_Slip_Update]    Script Date: 27-Aug-26 5:02:46 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Gate].[Truck_Slip_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Gate].[Truck_Slip_Update]
GO
/****** Object:  StoredProcedure [Gate].[Truck_Slip_Insert]    Script Date: 27-Aug-26 5:02:46 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Gate].[Truck_Slip_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Gate].[Truck_Slip_Insert]
GO
/****** Object:  StoredProcedure [Gate].[Truck_Slip_GetAll]    Script Date: 27-Aug-26 5:02:46 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Gate].[Truck_Slip_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Gate].[Truck_Slip_GetAll]
GO
/****** Object:  StoredProcedure [Gate].[Truck_Slip_Get]    Script Date: 27-Aug-26 5:02:46 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Gate].[Truck_Slip_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Gate].[Truck_Slip_Get]
GO
/****** Object:  StoredProcedure [Gate].[Truck_Slip_Delete]    Script Date: 27-Aug-26 5:02:46 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Gate].[Truck_Slip_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Gate].[Truck_Slip_Delete]
GO
/****** Object:  StoredProcedure [Gate].[Truck_Slip_Delete]    Script Date: 27-Aug-26 5:02:46 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:      Gaurav Shukla
-- Create date: 27.08.2026
-- Description: Deletes Truck Slip on the basis of Slip No
-- =============================================

CREATE   PROCEDURE [Gate].[Truck_Slip_Delete]
(
    @SlipNo INT
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        -- VALIDATION -------- START

        IF @SlipNo IS NULL OR @SlipNo <= 0
        BEGIN
            SELECT
                  Message = 'Valid Truck Slip No is required.'
                , Success = 'FALSE'
                , Code    = '400';
            RETURN;
        END

        IF NOT EXISTS
        (
            SELECT 1
            FROM [Gate].[Truck_Slip]
            WHERE [TS_SLIP_NO] = @SlipNo
        )
        BEGIN
            SELECT
                  Message = 'Truck Slip not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        -- VALIDATION -------- END

        DELETE FROM [Gate].[Truck_Slip]
        WHERE [TS_SLIP_NO] = @SlipNo;

        SELECT
              Message = 'Truck Slip deleted successfully.'
            , Success = 'TRUE'
            , Code    = '203';

    END TRY
    BEGIN CATCH

        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '403';

    END CATCH
END
GO
/****** Object:  StoredProcedure [Gate].[Truck_Slip_Get]    Script Date: 27-Aug-26 5:02:46 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:      Gaurav Shukla
-- Create date: 27.08.2026
-- Description: Gets Truck Slip on the basis of Slip No
-- =============================================

CREATE   PROCEDURE [Gate].[Truck_Slip_Get]
(
    @SlipNo INT
)
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;

    -- VALIDATION -------- START

    IF @SlipNo IS NULL OR @SlipNo <= 0
    BEGIN
        SELECT
              Message = 'Valid Truck Slip No is required.'
            , Success = 'FALSE'
            , Code    = '400';
        RETURN;
    END

    IF NOT EXISTS
    (
        SELECT 1
        FROM [Gate].[Truck_Slip]
        WHERE [TS_SLIP_NO] = @SlipNo
    )
    BEGIN
        SELECT
              Message = 'Truck Slip not found.'
            , Success = 'FALSE'
            , Code    = '404';
        RETURN;
    END

    -- VALIDATION -------- END

    SELECT
          SlipNo          = [TS_SLIP_NO]
        , SlipDate        = [TS_DATE]
        , Vehicle         = [TS_VEHICLE]
        , Driver          = [TS_DRIVER]
        , SaleCode        = [TS_SALE_CODE]
        , ReturnDate      = [TS_RETURN_DATE]
        , UCode           = [TS_UCODE]
        , DriverLicenseNo = [TS_Driver_LicenseNo]
        , GrossWeight     = [TS_GROSS_WEIGHT]
        , TareWeight      = [TS_TARE_WEIGHT]
        , GrossDate       = [TS_Gross_DATE]
        , TareDate        = [TS_Tare_Date]
        , Dataperiod      = [TS_Dataperiod]
    FROM [Gate].[Truck_Slip]
    WHERE [TS_SLIP_NO] = @SlipNo;
END
GO
/****** Object:  StoredProcedure [Gate].[Truck_Slip_GetAll]    Script Date: 27-Aug-26 5:02:46 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:      Gaurav Shukla
-- Create date: 27.08.2026
-- Description: Gets all records from Truck Slip
-- =============================================

CREATE   PROCEDURE [Gate].[Truck_Slip_GetAll]
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;

    -- VALIDATION -------- START

    IF NOT EXISTS
    (
        SELECT 1
        FROM [Gate].[Truck_Slip]
    )
    BEGIN
        SELECT
              Message = 'No Truck Slip records found.'
            , Success = 'FALSE'
            , Code    = '404';
        RETURN;
    END

    -- VALIDATION -------- END

    SELECT
          SlipNo          = [TS_SLIP_NO]
        , SlipDate        = [TS_DATE]
        , Vehicle         = [TS_VEHICLE]
        , Driver          = [TS_DRIVER]
        , SaleCode        = [TS_SALE_CODE]
        , ReturnDate      = [TS_RETURN_DATE]
        , UCode           = [TS_UCODE]
        , DriverLicenseNo = [TS_Driver_LicenseNo]
        , GrossWeight     = [TS_GROSS_WEIGHT]
        , TareWeight      = [TS_TARE_WEIGHT]
        , GrossDate       = [TS_Gross_DATE]
        , TareDate        = [TS_Tare_Date]
        , Dataperiod      = [TS_Dataperiod]
    FROM [Gate].[Truck_Slip]
    ORDER BY [TS_SLIP_NO] DESC;
END
GO
/****** Object:  StoredProcedure [Gate].[Truck_Slip_Insert]    Script Date: 27-Aug-26 5:02:46 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:      Gaurav Shukla
-- Create date: 27.08.2026
-- Description: Creates Truck Slip
-- =============================================

CREATE   PROCEDURE [Gate].[Truck_Slip_Insert]
(
      @SlipNo           INT
    , @SlipDate         DATETIME
    , @Vehicle          NVARCHAR(15) = NULL
    , @Driver           NVARCHAR(40) = NULL
    , @SaleCode         TINYINT
    , @ReturnDate       DATETIME = NULL
    , @UCode            NVARCHAR(3) = NULL
    , @DriverLicenseNo  NVARCHAR(30) = NULL
    , @GrossWeight      NUMERIC(7,2) = NULL
    , @TareWeight       NUMERIC(7,2) = NULL
    , @GrossDate        DATETIME = NULL
    , @TareDate         DATETIME = NULL
    , @Dataperiod       INT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;

    BEGIN TRY

        -- VALIDATION -------- START

        IF @SlipNo IS NULL OR @SlipNo <= 0
        BEGIN
            SELECT
                  Message = 'Valid Truck Slip No is required.'
                , Success = 'FALSE'
                , Code    = '400';
            RETURN;
        END

        IF @SlipDate IS NULL
        BEGIN
            SELECT
                  Message = 'Slip Date is required.'
                , Success = 'FALSE'
                , Code    = '400';
            RETURN;
        END

        IF @SaleCode IS NULL
        BEGIN
            SELECT
                  Message = 'Sale Code is required.'
                , Success = 'FALSE'
                , Code    = '400';
            RETURN;
        END

        IF @Vehicle IS NOT NULL AND LTRIM(RTRIM(@Vehicle)) = ''
        BEGIN
            SELECT
                  Message = 'Vehicle cannot be blank.'
                , Success = 'FALSE'
                , Code    = '400';
            RETURN;
        END

        IF @Driver IS NOT NULL AND LTRIM(RTRIM(@Driver)) = ''
        BEGIN
            SELECT
                  Message = 'Driver cannot be blank.'
                , Success = 'FALSE'
                , Code    = '400';
            RETURN;
        END

        IF @DriverLicenseNo IS NOT NULL
           AND LTRIM(RTRIM(@DriverLicenseNo)) = ''
        BEGIN
            SELECT
                  Message = 'Driver License No cannot be blank.'
                , Success = 'FALSE'
                , Code    = '400';
            RETURN;
        END

        IF @GrossWeight IS NOT NULL AND @GrossWeight < 0
        BEGIN
            SELECT
                  Message = 'Gross Weight cannot be negative.'
                , Success = 'FALSE'
                , Code    = '400';
            RETURN;
        END

        IF @TareWeight IS NOT NULL AND @TareWeight < 0
        BEGIN
            SELECT
                  Message = 'Tare Weight cannot be negative.'
                , Success = 'FALSE'
                , Code    = '400';
            RETURN;
        END

        IF @GrossWeight IS NOT NULL
           AND @TareWeight IS NOT NULL
           AND @TareWeight > @GrossWeight
        BEGIN
            SELECT
                  Message = 'Tare Weight cannot be greater than Gross Weight.'
                , Success = 'FALSE'
                , Code    = '400';
            RETURN;
        END

        IF @GrossDate IS NOT NULL
           AND @GrossDate < @SlipDate
        BEGIN
            SELECT
                  Message = 'Gross Date cannot be earlier than Slip Date.'
                , Success = 'FALSE'
                , Code    = '400';
            RETURN;
        END

        IF @TareDate IS NOT NULL
           AND @TareDate < @SlipDate
        BEGIN
            SELECT
                  Message = 'Tare Date cannot be earlier than Slip Date.'
                , Success = 'FALSE'
                , Code    = '400';
            RETURN;
        END

        IF @TareDate IS NOT NULL
           AND @GrossDate IS NOT NULL
           AND @TareDate < @GrossDate
        BEGIN
            SELECT
                  Message = 'Tare Date cannot be earlier than Gross Date.'
                , Success = 'FALSE'
                , Code    = '400';
            RETURN;
        END

        IF @Dataperiod IS NOT NULL AND @Dataperiod <= 0
        BEGIN
            SELECT
                  Message = 'Dataperiod must be greater than zero.'
                , Success = 'FALSE'
                , Code    = '400';
            RETURN;
        END

        IF EXISTS
        (
            SELECT 1
            FROM [Gate].[Truck_Slip]
            WHERE [TS_SLIP_NO] = @SlipNo
        )
        BEGIN
            SELECT
                  Message = 'Truck Slip already exists.'
                , Success = 'FALSE'
                , Code    = '409';
            RETURN;
        END

        -- VALIDATION -------- END

        INSERT INTO [Gate].[Truck_Slip]
        (
              [TS_SLIP_NO]
            , [TS_DATE]
            , [TS_VEHICLE]
            , [TS_DRIVER]
            , [TS_SALE_CODE]
            , [TS_RETURN_DATE]
            , [TS_UCODE]
            , [TS_Driver_LicenseNo]
            , [TS_GROSS_WEIGHT]
            , [TS_TARE_WEIGHT]
            , [TS_Gross_DATE]
            , [TS_Tare_Date]
            , [TS_Dataperiod]
        )
        VALUES
        (
              @SlipNo
            , @SlipDate
            , @Vehicle
            , @Driver
            , @SaleCode
            , @ReturnDate
            , @UCode
            , @DriverLicenseNo
            , @GrossWeight
            , @TareWeight
            , @GrossDate
            , @TareDate
            , @Dataperiod
        );

        SELECT
              Message = 'Truck Slip created successfully.'
            , Success = 'TRUE'
            , Code    = '201';

    END TRY
    BEGIN CATCH

        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '401';

    END CATCH
END
GO
/****** Object:  StoredProcedure [Gate].[Truck_Slip_Update]    Script Date: 27-Aug-26 5:02:46 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:      Gaurav Shukla
-- Create date: 27.08.2026
-- Description: Updates Truck Slip
-- =============================================

CREATE   PROCEDURE [Gate].[Truck_Slip_Update]
(
      @SlipNo           INT
    , @SlipDate         DATETIME
    , @Vehicle          NVARCHAR(15) = NULL
    , @Driver           NVARCHAR(40) = NULL
    , @SaleCode         TINYINT
    , @ReturnDate       DATETIME = NULL
    , @UCode            NVARCHAR(3) = NULL
    , @DriverLicenseNo  NVARCHAR(30) = NULL
    , @GrossWeight      NUMERIC(7,2) = NULL
    , @TareWeight       NUMERIC(7,2) = NULL
    , @GrossDate        DATETIME = NULL
    , @TareDate         DATETIME = NULL
    , @Dataperiod       INT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;

    BEGIN TRY

        -- VALIDATION -------- START

        IF @SlipNo IS NULL OR @SlipNo <= 0
        BEGIN
            SELECT
                  Message = 'Valid Truck Slip No is required.'
                , Success = 'FALSE'
                , Code    = '400';
            RETURN;
        END

        IF NOT EXISTS
        (
            SELECT 1
            FROM [Gate].[Truck_Slip]
            WHERE [TS_SLIP_NO] = @SlipNo
        )
        BEGIN
            SELECT
                  Message = 'Truck Slip not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        IF @SlipDate IS NULL
        BEGIN
            SELECT
                  Message = 'Slip Date is required.'
                , Success = 'FALSE'
                , Code    = '400';
            RETURN;
        END

        IF @SaleCode IS NULL
        BEGIN
            SELECT
                  Message = 'Sale Code is required.'
                , Success = 'FALSE'
                , Code    = '400';
            RETURN;
        END

        IF @Vehicle IS NOT NULL AND LTRIM(RTRIM(@Vehicle)) = ''
        BEGIN
            SELECT
                  Message = 'Vehicle cannot be blank.'
                , Success = 'FALSE'
                , Code    = '400';
            RETURN;
        END

        IF @Driver IS NOT NULL AND LTRIM(RTRIM(@Driver)) = ''
        BEGIN
            SELECT
                  Message = 'Driver cannot be blank.'
                , Success = 'FALSE'
                , Code    = '400';
            RETURN;
        END

        IF @DriverLicenseNo IS NOT NULL
           AND LTRIM(RTRIM(@DriverLicenseNo)) = ''
        BEGIN
            SELECT
                  Message = 'Driver License No cannot be blank.'
                , Success = 'FALSE'
                , Code    = '400';
            RETURN;
        END

        IF @GrossWeight IS NOT NULL AND @GrossWeight < 0
        BEGIN
            SELECT
                  Message = 'Gross Weight cannot be negative.'
                , Success = 'FALSE'
                , Code    = '400';
            RETURN;
        END

        IF @TareWeight IS NOT NULL AND @TareWeight < 0
        BEGIN
            SELECT
                  Message = 'Tare Weight cannot be negative.'
                , Success = 'FALSE'
                , Code    = '400';
            RETURN;
        END

        IF @GrossWeight IS NOT NULL
           AND @TareWeight IS NOT NULL
           AND @TareWeight > @GrossWeight
        BEGIN
            SELECT
                  Message = 'Tare Weight cannot be greater than Gross Weight.'
                , Success = 'FALSE'
                , Code    = '400';
            RETURN;
        END

        IF @GrossDate IS NOT NULL
           AND @GrossDate < @SlipDate
        BEGIN
            SELECT
                  Message = 'Gross Date cannot be earlier than Slip Date.'
                , Success = 'FALSE'
                , Code    = '400';
            RETURN;
        END

        IF @TareDate IS NOT NULL
           AND @TareDate < @SlipDate
        BEGIN
            SELECT
                  Message = 'Tare Date cannot be earlier than Slip Date.'
                , Success = 'FALSE'
                , Code    = '400';
            RETURN;
        END

        IF @TareDate IS NOT NULL
           AND @GrossDate IS NOT NULL
           AND @TareDate < @GrossDate
        BEGIN
            SELECT
                  Message = 'Tare Date cannot be earlier than Gross Date.'
                , Success = 'FALSE'
                , Code    = '400';
            RETURN;
        END

        IF @Dataperiod IS NOT NULL AND @Dataperiod <= 0
        BEGIN
            SELECT
                  Message = 'Dataperiod must be greater than zero.'
                , Success = 'FALSE'
                , Code    = '400';
            RETURN;
        END

        -- VALIDATION -------- END

        UPDATE [Gate].[Truck_Slip]
        SET
              [TS_DATE]             = @SlipDate
            , [TS_VEHICLE]          = @Vehicle
            , [TS_DRIVER]           = @Driver
            , [TS_SALE_CODE]        = @SaleCode
            , [TS_RETURN_DATE]      = @ReturnDate
            , [TS_UCODE]            = @UCode
            , [TS_Driver_LicenseNo] = @DriverLicenseNo
            , [TS_GROSS_WEIGHT]     = @GrossWeight
            , [TS_TARE_WEIGHT]      = @TareWeight
            , [TS_Gross_DATE]       = @GrossDate
            , [TS_Tare_Date]        = @TareDate
            , [TS_Dataperiod]       = @Dataperiod
        WHERE [TS_SLIP_NO] = @SlipNo;

        SELECT
              Message = 'Truck Slip updated successfully.'
            , Success = 'TRUE'
            , Code    = '202';

    END TRY
    BEGIN CATCH

        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '402';

    END CATCH
END
GO
