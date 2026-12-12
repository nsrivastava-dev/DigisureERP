USE [ITWorksHBL]
GO
/****** Object:  StoredProcedure [dbo].[Material_Section_Delete]    Script Date: 26-Jun-26 11:17:25 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Nitesh Srivastava
-- Create date: 26.06.2026
-- Description:	Deletes a Cost Centre on the basis of Cost Centre Code
-- =============================================
CREATE PROCEDURE [dbo].[Material_CostCentre_Delete]
	-- Add the parameters for the stored procedure here
	@CostCentreCode NVARCHAR(6)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;
    -- Insert statements for procedure here
	 BEGIN TRY

        IF NOT EXISTS
        (
            SELECT 1
            FROM [Material].[C_Centre]
            WHERE [cc_code] = @CostCentreCode
        )
        BEGIN
            SELECT
                  Message = 'Cost Centre not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        DELETE FROM [Material].[C_Centre]
        WHERE [cc_code] = @CostCentreCode;

        SELECT
              Message = 'Cost Centre deleted successfully.'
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
