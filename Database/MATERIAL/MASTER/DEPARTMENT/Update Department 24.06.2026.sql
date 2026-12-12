SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Nitesh Srivastava
-- Create date: 24.06.2026
-- Description:	Updates The Material Department Master
-- =============================================
ALTER PROCEDURE Material_Department_Update
	-- Add the parameters for the stored procedure here
	@DepartmentCode NVARCHAR(2),
	@DepartmentName NVARCHAR(30),
	@DepartmentHead NVARCHAR(65) = NULL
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

        UPDATE [Material].[Department]
        SET
              [d_name] = @DepartmentName
            , [d_head]	= @DepartmentHead
        WHERE [d_code] = @DepartmentCode;

        SELECT
              Message = 'Department updated successfully.'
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
