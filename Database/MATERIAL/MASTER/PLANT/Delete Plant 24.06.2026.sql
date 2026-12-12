SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Nitesh Srivastava
-- Create date: 24.06.2026
-- Description:	Deletes a Plant on the basis of Plant Code
-- =============================================
CREATE PROCEDURE Material_Plant_Delete
	-- Add the parameters for the stored procedure here
	@PlantCode INT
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
            FROM [Material].[Plant]
            WHERE [PL_CODE] = @PlantCode
        )
        BEGIN
            SELECT
                  Message = 'Plant not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        DELETE FROM [Material].[Plant]
        WHERE [PL_CODE] = @PlantCode;

        SELECT
              Message = 'Plant deleted successfully.'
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
