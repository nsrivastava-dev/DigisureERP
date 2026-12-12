


/****** Object:  StoredProcedure [dbo].[Material_Employee_Update]    Script Date: 27/06/2026 1:18:15 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- =============================================
-- Author:		Rohit Tiwari 
-- Create date: 24.06.2026
-- Description:	Updates The Material Employee Master
-- =============================================
CREATE PROCEDURE [dbo].[Material_Employee_Update]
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

        IF NOT EXISTS
        (
            SELECT 1
            FROM [Material].[Employee]
            WHERE [e_code] = @EmployeeCode
        )
        BEGIN
            SELECT
                  Message = 'Employee not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        UPDATE [Material].[Employee]
        SET
              e_name = @EmployeeName 
	        , e_fname = @FatherName  
            , e_dptcd = @DepartmentCode 
            , e_desig = @DesignationName
            , e_appro = @IsApprover
            , e_type =  @EmployeeType 
            , e_class = @EmployeeClass 
            , E_HodCode = @HODCode  
            , E_LOCK = @Discontinued 
        WHERE [e_code] = @EmployeeCode;

        SELECT
              Message = 'Employee updated successfully.'
            , Success = 'TRUE'
            , Code    = '202';

    END TRY
    BEGIN CATCH

        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '402';

    END CATCH
END
GO


