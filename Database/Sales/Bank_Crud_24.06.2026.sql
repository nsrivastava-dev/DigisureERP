USE [ITWorksHBL]
GO
/****** Object:  StoredProcedure [dbo].[Sales_Bank_Update]    Script Date: 24/06/2026 2:05:48 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Sales_Bank_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Sales_Bank_Update]
GO
/****** Object:  StoredProcedure [dbo].[Sales_Bank_Insert]    Script Date: 24/06/2026 2:05:48 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Sales_Bank_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Sales_Bank_Insert]
GO
/****** Object:  StoredProcedure [dbo].[Sales_Bank_GetAll]    Script Date: 24/06/2026 2:05:48 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Sales_Bank_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Sales_Bank_GetAll]
GO
/****** Object:  StoredProcedure [dbo].[Sales_Bank_Get]    Script Date: 24/06/2026 2:05:48 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Sales_Bank_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Sales_Bank_Get]
GO
/****** Object:  StoredProcedure [dbo].[Sales_Bank_Delete]    Script Date: 24/06/2026 2:05:48 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Sales_Bank_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[Sales_Bank_Delete]
GO
/****** Object:  StoredProcedure [dbo].[Sales_Bank_Delete]    Script Date: 24/06/2026 2:05:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Akash Chaurasia
-- Create date: 24.06.2026
-- Description:	Deletes a Bank on the basis of Bank Code
-- =============================================
CREATE PROCEDURE [dbo].[Sales_Bank_Delete]
	-- Add the parameters for the stored procedure here
	@BankCode INT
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
            FROM [Sales].[Bank]
            WHERE [B_CODE] = @BankCode
        )
        BEGIN
            SELECT
                  Message = 'Bank not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        DELETE FROM [Sales].[Bank]
        WHERE [B_CODE] = @BankCode;

        SELECT
              Message = 'Bank deleted successfully.'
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
/****** Object:  StoredProcedure [dbo].[Sales_Bank_Get]    Script Date: 24/06/2026 2:05:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Akash Chaurasia	
-- Create date: 24.06.2026
-- Description:	Gets The Sales Bank on the Basis of Bank Code
-- =============================================
CREATE PROCEDURE [dbo].[Sales_Bank_Get]
	-- Add the parameters for the stored procedure here
	@BankCode INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT BankCode = [B_CODE]
	     , BankName = [B_NAME]
		 , BankLock  = ISNULL(B_LOCK, 0)
	FROM [Sales].[Bank]
	WHERE [B_CODE] = @BankCode
END
GO
/****** Object:  StoredProcedure [dbo].[Sales_Bank_GetAll]    Script Date: 24/06/2026 2:05:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Akash Chaurasia
-- Create date: 24.06.2026
-- Description:	It Will Get All Records from the Sales Bank Master
-- =============================================
CREATE PROCEDURE [dbo].[Sales_Bank_GetAll]
	-- Add the parameters for the stored procedure here
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT BankCode = [B_CODE]
		 , BankName = [B_NAME]
		 , BankLock  = ISNULL(B_LOCK, 0)
	FROM [Sales].[Bank]
	ORDER BY [B_CODE] DESC
END
GO
/****** Object:  StoredProcedure [dbo].[Sales_Bank_Insert]    Script Date: 24/06/2026 2:05:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Akash Chaurasia
-- Create date: 24.06.2026
-- Description:	For Creating The Sales Bank Master
-- =============================================
CREATE PROCEDURE [dbo].[Sales_Bank_Insert]
	-- Add the parameters for the stored procedure here
	@BankCode INT,
	@BankName NVARCHAR(30),
	@BankLock BIT = 0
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
            FROM Sales.Bank
            WHERE B_CODE = @BankCode
        )
        BEGIN
            SELECT
                  Message = 'Bank already exists.'
                , Success = 'FALSE'
                , Code    = '409';
            RETURN;
        END

        INSERT INTO [Sales].[Bank]
        (
           [B_CODE]
		 , [B_NAME]
		 , [B_LOCK]
        )
        VALUES
        (
              @BankCode
            , @BankName
            , @BankLock
        );

        SELECT
              Message = 'Bank created successfully.'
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
/****** Object:  StoredProcedure [dbo].[Sales_Bank_Update]    Script Date: 24/06/2026 2:05:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Akash Chaurasia
-- Create date: 24.06.2026
-- Description:	Updates The Sales Bank Master
-- =============================================
CREATE PROCEDURE [dbo].[Sales_Bank_Update]
	-- Add the parameters for the stored procedure here
	@BankCode INT,
	@BankName NVARCHAR(30),
	@BankLock BIT = 0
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
            FROM [Sales].[Bank]
            WHERE [B_CODE] = @BankCode
        )
        BEGIN
            SELECT
                  Message = 'Bank not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        UPDATE [Sales].[Bank]
        SET
              [B_NAME] = @BankName
            , [B_LOCK]	= @BankLock
        WHERE [B_CODE] = @BankCode;

        SELECT
              Message = 'Bank updated successfully.'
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
VALUES ('MANAGE_SALES_PLANT', 'Bank', 22, '/Sales/Master/Bank/Index', 'bi-box-seam', 'Sales', 10)
GO

