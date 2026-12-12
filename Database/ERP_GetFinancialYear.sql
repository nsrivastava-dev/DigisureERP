
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE OR ALTER PROCEDURE ERP_GetFinancialYear
	-- Add the parameters for the stored procedure here
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT TOP 1
		   FinancialYearID		= ISNULL(FinancialYearID,0)
		  ,FinancialYearName	= ISNULL(FinancialYearName,'NA')
		  ,Finance				= ISNULL(Finance,0)
		  ,HRMS					= ISNULL(HRMS,0)
		  ,Material				= ISNULL(Material,0)
		  ,Sales				= ISNULL(Sales,0)
	FROM [dbo].[FinancialYear]
	ORDER BY FinancialYearID DESC
END
GO
