USE [ITWorksHBL]
GO
/****** Object:  StoredProcedure [dbo].[Material_Plant_Get]    Script Date: 27-Jun-26 10:36:29 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Nitesh Srivastava	
-- Create date: 04.07.2026
-- Description:	Gets The Material Budget Head on the Basis of Budget Head Code
-- =============================================
CREATE PROCEDURE [dbo].[Material_BudgetHead_Get]
(
	-- Add the parameters for the stored procedure here
	@BudgetHeadCode INT
)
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
	WHERE [bh_code] = @BudgetHeadCode
END
