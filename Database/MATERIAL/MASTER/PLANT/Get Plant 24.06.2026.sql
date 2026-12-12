SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Nitesh Srivastava	
-- Create date: 24.06.2026
-- Description:	Gets The Material Plant on the Basis of Plant Code
-- =============================================
CREATE PROCEDURE Material_Plant_Get
	-- Add the parameters for the stored procedure here
	@PlantCode INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT PlantCode = [PL_CODE]
	     , PlantName = [PL_NAME]
		 , PlantECC  = ISNULL([PL_ECC],'NA')
	FROM [Material].[Plant]
	WHERE [PL_CODE] = @PlantCode
END
GO
