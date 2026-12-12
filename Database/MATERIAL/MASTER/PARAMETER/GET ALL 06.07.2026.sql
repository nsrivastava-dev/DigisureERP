USE [ITWorksHBL]
GO
/****** Object:  StoredProcedure [dbo].[Material_Plant_GetAll]    Script Date: 27-Jun-26 10:39:00 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Nitesh Srivastava
-- Create date: 06.07.2026
-- Description:	It Will Get All Records from the Material Parameter Master
-- =============================================
CREATE PROCEDURE [dbo].[Material_Parameter_GetAll]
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
          ParameterCode    = [PM_CODE]
		, ParameterName    = [PM_NAME]
		, ParameterType    = [PM_TYPE]
	FROM [Material].[Parameter]
	ORDER BY [PM_CODE] DESC
END
