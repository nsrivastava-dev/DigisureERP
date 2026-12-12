SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Nitesh Srivastava
-- Create date: 24.06.2026
-- Description:	Deletes a Department on the basis of Department Code
-- =============================================
CREATE PROCEDURE Material_Department_Delete
	-- Add the parameters for the stored procedure here
	@DepartmentCode INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	 BEGIN TRY

        IF NOT EXISTS
        (
            SELECT 1
            FROM [Material].[Department]
            WHERE [d_code] = @DepartmentCode
        )
        BEGIN
            SELECT
                  Message = 'Department not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        DELETE FROM [Material].[Department]
        WHERE [d_code] = @DepartmentCode;

        SELECT
              Message = 'Department deleted successfully.'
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
