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
-- Description:	Gets The Material Parameter on the Basis of Parameter Code
-- =============================================
CREATE PROCEDURE [dbo].[Material_Parameter_Get]
(
	-- Add the parameters for the stored procedure here
	@ParameterCode INT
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
          ParameterCode    = [PM_CODE]
		, ParameterName    = [PM_NAME]
		, ParameterType    = [PM_TYPE]
	FROM [Material].[Parameter]
	WHERE [PM_CODE] = @ParameterCode
END
