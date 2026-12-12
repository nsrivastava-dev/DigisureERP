SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Nitesh Srivastava
-- Create date: 24.06.2026
-- Description:	Updates The Material Plant Master
-- =============================================
CREATE PROCEDURE Material_Plant_Update
	-- Add the parameters for the stored procedure here
	@PlantCode INT,
	@PlantName NVARCHAR(30),
	@PlantECC NVARCHAR(65) = NULL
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

        UPDATE [Material].[Plant]
        SET
              [PL_NAME] = @PlantName
            , [PL_ECC]	= @PlantECC
        WHERE [PL_CODE] = @PlantCode;

        SELECT
              Message = 'Plant updated successfully.'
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
