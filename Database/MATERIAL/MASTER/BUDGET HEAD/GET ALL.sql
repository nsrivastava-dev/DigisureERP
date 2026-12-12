USE [ITWorksHBL]
GO
/****** Object:  StoredProcedure [dbo].[Material_Plant_GetAll]    Script Date: 27-Jun-26 10:39:00 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Nitesh Srivastava
-- Create date: 04.07.2026
-- Description:	It Will Get All Records from the Material Budget Head Master
-- =============================================
CREATE PROCEDURE [dbo].[Material_BudgetHead_GetAll]
	-- Add the parameters for the stored procedure here
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
    SET FMTONLY OFF;
	SET DATEFORMAT DMY

	-- VALIDATION -------- START

	-- VALIDATION -------- END

    -- STATEMENTS FOR PROCEDURE HERE
	SELECT 
          BudgetHeadCode    = [bh_code]
		, BudgetHeadName    = [bh_name]
		, BudgetHeadType    = [BH_TYPE]
	FROM [Material].[BHEADS]
	ORDER BY [bh_code] DESC
END
