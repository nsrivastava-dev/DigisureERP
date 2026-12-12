USE [ITWorksHBL]
GO
/****** Object:  StoredProcedure [dbo].[Sales_ValidReleaseOrder_Update]    Script Date: 24/06/2026 2:05:48 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Sales_ValidReleaseOrder_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Sales_ValidReleaseOrder_Update]
GO
/****** Object:  StoredProcedure [dbo].[Sales_ValidReleaseOrder_Insert]    Script Date: 24/06/2026 2:05:48 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Sales_ValidReleaseOrder_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Sales_ValidReleaseOrder_Insert]
GO
/****** Object:  StoredProcedure [dbo].[Sales_ValidReleaseOrder_GetAll]    Script Date: 24/06/2026 2:05:48 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Sales_ValidReleaseOrder_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Sales_ValidReleaseOrder_GetAll]
GO
/****** Object:  StoredProcedure [dbo].[Sales_ValidReleaseOrder_Get]    Script Date: 24/06/2026 2:05:48 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Sales_ValidReleaseOrder_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Sales_ValidReleaseOrder_Get]
GO
/****** Object:  StoredProcedure [dbo].[Sales_ValidReleaseOrder_Delete]    Script Date: 24/06/2026 2:05:48 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Sales_ValidReleaseOrder_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Sales_ValidReleaseOrder_Delete]
GO
/****** Object:  StoredProcedure [dbo].[Sales_ValidReleaseOrder_Delete]    Script Date: 24/06/2026 2:05:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Akash Chaurasia
-- Create date: 26.06.2026
-- Description:	Deletes a ValidReleaseOrder on the basis of ValidReleaseOrder Code
-- =============================================
CREATE PROCEDURE [dbo].[Sales_ValidReleaseOrder_Delete]
	-- Add the parameters for the stored procedure here
	@ReleaseOrderNumber nvarchar(80)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	 BEGIN TRY

        IF NOT EXISTS
        (
            SELECT 1
            FROM [Sales].[VALID_RO_AO]
            WHERE [RO_NO] = @ReleaseOrderNumber
        )
        BEGIN
            SELECT
                  Message = 'Release Order not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        DELETE FROM [Sales].[VALID_RO_AO]
        WHERE [RO_NO] = @ReleaseOrderNumber;

        SELECT
              Message = 'Release Order deleted successfully.'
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
/****** Object:  StoredProcedure [dbo].[Sales_ValidReleaseOrder_Get]    Script Date: 24/06/2026 2:05:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Akash Chaurasia	
-- Create date: 26.06.2026
-- Description:	Gets The Sales ValidReleaseOrder on the Basis of ValidReleaseOrder Code
-- =============================================
CREATE PROCEDURE [dbo].[Sales_ValidReleaseOrder_Get]
	-- Add the parameters for the stored procedure here
	@ReleaseOrderNumber nvarchar(80)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT ReleaseOrderNumber	= [RO_NO]
	     , IsReleaseOrder		= [RO_OR_AO]
		 , ReleaseOrderDateFrom	= [RO_DT_FR]
		 , ReleaseOrderDateTill	= [RO_DT_TL]
		 , ReleaseOrderDate		= [RO_DATE]
		 , ReleaseOrderQuantity	= [RO_DATE]
	FROM [Sales].[VALID_RO_AO]
	WHERE [RO_NO] = @ReleaseOrderNumber
END
GO
/****** Object:  StoredProcedure [dbo].[Sales_ValidReleaseOrder_GetAll]    Script Date: 24/06/2026 2:05:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Akash Chaurasia
-- Create date: 26.06.2026
-- Description:	It Will Get All Records from the Sales ValidReleaseOrder Master
-- =============================================
CREATE PROCEDURE [dbo].[Sales_ValidReleaseOrder_GetAll]
	-- Add the parameters for the stored procedure here
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT ReleaseOrderNumber	= [RO_NO]
	     , IsReleaseOrder		= [RO_OR_AO]
		 , ReleaseOrderDateFrom	= [RO_DT_FR]
		 , ReleaseOrderDateTill	= [RO_DT_TL]
		 , ReleaseOrderDate		= [RO_DATE]
		 , ReleaseOrderQuantity	= [RO_DATE]
	FROM [Sales].[VALID_RO_AO]
	ORDER BY [RO_NO] DESC
END
GO
/****** Object:  StoredProcedure [dbo].[Sales_ValidReleaseOrder_Insert]    Script Date: 24/06/2026 2:05:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Akash Chaurasia
-- Create date: 26.06.2026
-- Description:	For Creating The Sales ValidReleaseOrder Master
-- =============================================
CREATE PROCEDURE [dbo].[Sales_ValidReleaseOrder_Insert]
	-- Add the parameters for the stored procedure here
	@ReleaseOrderNumber		Nvarchar(80),
	@IsReleaseOrder			bit,
	@ReleaseOrderDateFrom   datetime,
	@ReleaseOrderDateTill	datetime,
	@ReleaseOrderDate		datetime,
	@ReleaseOrderQuantity	Numeric(18,2)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
    -- Insert statements for procedure here
	BEGIN TRY 
		 IF EXISTS
        (
            SELECT 1
            FROM [Sales].[VALID_RO_AO]
            WHERE RO_NO = @ReleaseOrderNumber
        )
        BEGIN
            SELECT
                  Message = 'Release Order already exists.'
                , Success = 'FALSE'
                , Code    = '409';
            RETURN;
        END

      INSERT INTO [Sales].[VALID_RO_AO]
           ([RO_NO]
           ,[RO_OR_AO]
           ,[RO_DT_FR]
           ,[RO_DT_TL]
           ,[RO_DATE]
           ,[RO_QTY])
        VALUES
        (
              @ReleaseOrderNumber
            , @IsReleaseOrder
            , @ReleaseOrderDateFrom
			, @ReleaseOrderDateTill
			, @ReleaseOrderDate
			, @ReleaseOrderQuantity
        );

        SELECT
              Message = 'Release Order created successfully.'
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
/****** Object:  StoredProcedure [dbo].[Sales_ValidReleaseOrder_Update]    Script Date: 24/06/2026 2:05:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Akash Chaurasia
-- Create date: 26.06.2026
-- Description:	Updates The Sales ValidReleaseOrder Master
-- =============================================
CREATE PROCEDURE [dbo].[Sales_ValidReleaseOrder_Update]
	-- Add the parameters for the stored procedure here
	@ReleaseOrderNumber		Nvarchar(80),
	@IsReleaseOrder			bit,
	@ReleaseOrderDateFrom   datetime,
	@ReleaseOrderDateTill	datetime,
	@ReleaseOrderDate		datetime,
	@ReleaseOrderQuantity	Numeric(18,2)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	 BEGIN TRY

        IF NOT EXISTS
        (
            SELECT 1
            FROM [Sales].[VALID_RO_AO]
            WHERE [RO_NO] = @ReleaseOrderNumber
        )
        BEGIN
            SELECT
                  Message = 'Release Order not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        UPDATE [Sales].[VALID_RO_AO]
		SET	 [RO_OR_AO] = @IsReleaseOrder
			,[RO_DT_FR] = @ReleaseOrderDateFrom
			,[RO_DT_TL] = @ReleaseOrderDateTill
			,[RO_DATE]  = @ReleaseOrderDate
			,[RO_QTY]	= @ReleaseOrderQuantity
        WHERE [RO_NO]	= @ReleaseOrderNumber;

        SELECT
              Message = 'Release Order updated successfully.'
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
INSERT INTO dbo.Permissions (PermissionCode, PermissionName, MenuParentId, Url, Icon, Module, OrderIndex)
VALUES ('MANAGE_SALES_Valid_RO_AO', 'Valid RO /AO', 22, '/Sales/Master/ValidReleaseOrder/Index', 'bi-box-seam', 'Sales', 1)
GO

