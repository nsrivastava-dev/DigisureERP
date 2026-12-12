SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Nitesh Srivastava
-- Create date: 24.06.2026
-- Description:	For Creating The Material Plant Master
-- =============================================
CREATE PROCEDURE Material_Plant_Insert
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
		 IF EXISTS
        (
            SELECT 1
            FROM Material.Plant
            WHERE PL_CODE = @PlantCode
        )
        BEGIN
            SELECT
                  Message = 'Plant already exists.'
                , Success = 'FALSE'
                , Code    = '409';
            RETURN;
        END

        INSERT INTO [Material].[Plant]
        (
           [PL_CODE]
		 , [PL_NAME]
		 , [PL_ECC]
        )
        VALUES
        (
              @PlantCode
            , @PlantName
            , @PlantECC
        );

        SELECT
              Message = 'Plant created successfully.'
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
