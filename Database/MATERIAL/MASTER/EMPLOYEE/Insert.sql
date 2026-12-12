

/****** Object:  StoredProcedure [dbo].[Material_Employee_Insert]    Script Date: 27/06/2026 1:17:59 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Rohit Tiwari
-- Create date: 26.06.2026
-- Description:	For Creating The Material Employee Master
-- =============================================
CREATE PROCEDURE [dbo].[Material_Employee_Insert]
(
	-- Add the parameters for the stored procedure here
	  @EmployeeCode NVARCHAR(6)
	, @EmployeeName NVARCHAR(50)
	, @FatherName   NVARCHAR(65) 
    , @DepartmentCode NVARCHAR(2)
    , @DesignationName NVARCHAR(50) 
    , @IsApprover bit 
    , @EmployeeType INT 
    , @EmployeeClass NVARCHAR(1) 
    , @HODCode NVARCHAR(6) 
    , @Discontinued bit 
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
	BEGIN TRY 
        
        -- Validation
		IF EXISTS
        (
            SELECT 1
            FROM Material.Employee
            WHERE E_CODE = @EmployeeCode
        )
        BEGIN
            SELECT
                  Message = 'Employee already exists.'
                , Success = 'FALSE'
                , Code    = '409';
            RETURN;
        END

        INSERT INTO [Material].[Employee]
        (
              [e_code]
              ,[e_name]
              ,[e_fname]
              ,[e_dptcd]
              ,[e_desig]
              ,[e_appro]
              ,[e_type]
              ,[e_class]
              ,[E_HodCode]
              ,[E_LOCK]
        )
        VALUES
        (
             @EmployeeCode 
	        , @EmployeeName 
	        , @FatherName 
            , @DepartmentCode 
            , @DesignationName 
            , @IsApprover 
            , @EmployeeType 
            , @EmployeeClass 
            , @HODCode 
            , @Discontinued 
        );

        SELECT
              Message = 'Employee created successfully.'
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


