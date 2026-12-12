

/****** Object:  StoredProcedure [dbo].[Material_Employee_Get]    Script Date: 27/06/2026 1:17:27 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- =============================================
-- Author:		Rohit Tiwari
-- Create date: 26.06.2026
-- Description:	Gets The Material Employee on the Basis of Employee Code
-- =============================================
CREATE PROCEDURE [dbo].[Material_Employee_Get]
(
	-- Add the parameters for the stored procedure here
	@EmployeeCode nvarchar(6)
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
	SELECT EmployeeCode=[e_code]
      ,EmployeeName=isnull([e_name],'')
      ,FatherName=isnull([e_fname],'')
      ,DepartmentCode=isnull([e_dptcd],'')
      ,DesignationName=isnull([e_desig],'')
      ,IsApprover=isnull([e_appro],0)
      ,EmployeeType=[e_type]
      ,EmployeeClass=isnull([e_class],'')
      ,HODCode=isnull([E_HodCode],'')
      ,Discontinued=isnull([E_LOCK],0)
  FROM [Material].[Employee]
  WHERE [e_code] = @EmployeeCode
END
GO


