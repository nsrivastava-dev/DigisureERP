USE [ITWorksHBL]
GO
/****** Object:  StoredProcedure [dbo].[Sales_PartyType_Update]    Script Date: 24/06/2026 2:05:48 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Sales_PartyType_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Sales_PartyType_Update]
GO
/****** Object:  StoredProcedure [dbo].[Sales_PartyType_Insert]    Script Date: 24/06/2026 2:05:48 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Sales_PartyType_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Sales_PartyType_Insert]
GO
/****** Object:  StoredProcedure [dbo].[Sales_PartyType_GetAll]    Script Date: 24/06/2026 2:05:48 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Sales_PartyType_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Sales_PartyType_GetAll]
GO
/****** Object:  StoredProcedure [dbo].[Sales_PartyType_Get]    Script Date: 24/06/2026 2:05:48 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Sales_PartyType_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Sales_PartyType_Get]
GO
/****** Object:  StoredProcedure [dbo].[Sales_PartyType_Delete]    Script Date: 24/06/2026 2:05:48 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Sales_PartyType_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Sales_PartyType_Delete]
GO
/****** Object:  StoredProcedure [dbo].[Sales_PartyType_Delete]    Script Date: 24/06/2026 2:05:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Akash Chaurasia
-- Create date: 26.06.2026
-- Description:	Deletes a PartyType on the basis of PartyType Code
-- =============================================
CREATE PROCEDURE [dbo].[Sales_PartyType_Delete]
	-- Add the parameters for the stored procedure here
	@PartyTypeCode nvarchar(1)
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
            FROM [Sales].[PARTY_TYPE]
            WHERE [PT_CODE] = @PartyTypeCode
        )
        BEGIN
            SELECT
                  Message = 'Party Type not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        DELETE FROM [Sales].[PARTY_TYPE]
        WHERE [PT_CODE] = @PartyTypeCode;

        SELECT
              Message = 'Party Type deleted successfully.'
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
/****** Object:  StoredProcedure [dbo].[Sales_PartyType_Get]    Script Date: 24/06/2026 2:05:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Akash Chaurasia	
-- Create date: 26.06.2026
-- Description:	Gets The Sales PartyType on the Basis of PartyType Code
-- =============================================
CREATE PROCEDURE [dbo].[Sales_PartyType_Get]
	-- Add the parameters for the stored procedure here
	@PartyTypeCode nvarchar(1)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT PartyTypeCode	= [PT_CODE]
	     , PartyTypeName	= [PT_NAME]
		 , PartyTypeType	= [PT_TYPE]
		 , PartyTypeLedger	 = [pt_ledger]
	FROM [Sales].[PARTY_TYPE]
	WHERE [PT_CODE] = @PartyTypeCode
END
GO
/****** Object:  StoredProcedure [dbo].[Sales_PartyType_GetAll]    Script Date: 24/06/2026 2:05:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Akash Chaurasia
-- Create date: 26.06.2026
-- Description:	It Will Get All Records from the Sales PartyType Master
-- =============================================
CREATE PROCEDURE [dbo].[Sales_PartyType_GetAll]
	-- Add the parameters for the stored procedure here
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT PartyTypeCode	= [PT_CODE]
		 , PartyTypeName	= [PT_NAME]
		 , PartyTypeType	= [PT_TYPE]
		 , PartyTypeLedger	= [pt_ledger]
	FROM [Sales].[PARTY_TYPE]
	ORDER BY [PT_CODE] DESC
END
GO
/****** Object:  StoredProcedure [dbo].[Sales_PartyType_Insert]    Script Date: 24/06/2026 2:05:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Akash Chaurasia
-- Create date: 26.06.2026
-- Description:	For Creating The Sales PartyType Master
-- =============================================
CREATE PROCEDURE [dbo].[Sales_PartyType_Insert]
	-- Add the parameters for the stored procedure here
	@PartyTypeCode  Nvarchar(1),
	@PartyTypeName  NVARCHAR(30),
	@PartyTypeType  int = null,
	@PartyTypeLedger Nvarchar(2) = null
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
            FROM [Sales].[PARTY_TYPE]
            WHERE PT_CODE = @PartyTypeCode
        )
        BEGIN
            SELECT
                  Message = 'Party Type already exists.'
                , Success = 'FALSE'
                , Code    = '409';
            RETURN;
        END

        INSERT INTO [Sales].[PARTY_TYPE]
        (
           [PT_CODE]
		 , [PT_NAME]
		 , [PT_TYPE]
		 , [pt_ledger]
        )
        VALUES
        (
              @PartyTypeCode
            , @PartyTypeName
            , @PartyTypeType
			, @PartyTypeLedger
        );

        SELECT
              Message = 'Party Type created successfully.'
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
/****** Object:  StoredProcedure [dbo].[Sales_PartyType_Update]    Script Date: 24/06/2026 2:05:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Akash Chaurasia
-- Create date: 26.06.2026
-- Description:	Updates The Sales PartyType Master
-- =============================================
CREATE PROCEDURE [dbo].[Sales_PartyType_Update]
	-- Add the parameters for the stored procedure here
	@PartyTypeCode nvarchar(1),
	@PartyTypeName NVARCHAR(30),
	@PartyTypeType int = null,
	@PartyTypeLedger Nvarchar(2) = null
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
            FROM [Sales].[PARTY_TYPE]
            WHERE [PT_CODE] = @PartyTypeCode
        )
        BEGIN
            SELECT
                  Message = 'Party Type not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        UPDATE [Sales].[PARTY_TYPE]
        SET
              [PT_NAME]		= @PartyTypeName
            , [PT_TYPE]		= @PartyTypeType
			, [pt_ledger]	= @PartyTypeLedger
        WHERE [PT_CODE] = @PartyTypeCode;

        SELECT
              Message = 'PartyType updated successfully.'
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
VALUES ('MANAGE_SALES_PARTY_TYPE', 'PartyType', 22, '/Sales/Master/PartyType/Index', 'bi-box-seam', 'Sales', 1)
GO

