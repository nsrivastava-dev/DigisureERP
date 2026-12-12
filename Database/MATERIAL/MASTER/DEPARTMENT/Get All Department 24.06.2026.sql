SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Nitesh Srivastava
-- Create date: 24.06.2026
-- Description:	It Will Get All Records from the Material Department Master
-- =============================================
CREATE PROCEDURE Material_Department_GetAll
	-- Add the parameters for the stored procedure here
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT DepartmentCode = [d_code]
		 , DepartmentName = [d_name]
		 , DepartmentHead  = ISNULL([d_head],'NA')
	FROM [Material].[Department]
	ORDER BY [d_code] DESC
END
GO
