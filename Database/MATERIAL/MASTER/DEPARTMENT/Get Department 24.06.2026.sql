SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Nitesh Srivastava	
-- Create date: 24.06.2026
-- Description:	Gets The Material Department on the Basis of Department Code
-- =============================================
CREATE PROCEDURE Material_Department_Get
	-- Add the parameters for the stored procedure here
	@DepartmentCode INT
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
	WHERE [d_code] = @DepartmentCode
END
GO
