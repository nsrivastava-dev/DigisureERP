
/****** Object:  StoredProcedure [dbo].[Material_Employee_Delete]    Script Date: 27/06/2026 1:15:58 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- =============================================
-- Author:		Rohit Tiwari
-- Create date: 26.06.2026
-- Description:	Deletes a Employee on the basis of Employee Code
-- =============================================
CREATE PROCEDURE [dbo].[Material_Employee_Delete]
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

        DELETE FROM [Material].[Employee]
        WHERE [e_code] = @EmployeeCode;

        SELECT
              Message = 'Plant deleted successfully.'
            , Success = 'TRUE'
            , Code    = '203';

    END TRY
    BEGIN CATCH

        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '403';

    END CATCH
END
GO


