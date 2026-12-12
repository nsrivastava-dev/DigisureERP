SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Nitesh Srivastava
-- Create date: 24.06.2026
-- Description:	For Creating The Material Department Master
-- =============================================
CREATE PROCEDURE Material_Department_Insert
	-- Add the parameters for the stored procedure here
	@DepartmentCode NVARCHAR(2),
	@DepartmentName NVARCHAR(30),
	@DepartmentHead NVARCHAR(30) = NULL
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	BEGIN TRY 
		 IF EXISTS
        (
            SELECT 1
            FROM Material.Department
            WHERE [d_code] = @DepartmentCode
        )
        BEGIN
            SELECT
                  Message = 'Department already exists.'
                , Success = 'FALSE'
                , Code    = '409';
            RETURN;
        END

        INSERT INTO [Material].[Department]
        (
          [d_code]
		, [d_name]
		, [d_head]
        )
        VALUES
        (
              @DepartmentCode
            , @DepartmentName
            , @DepartmentHead
        );

        SELECT
              Message = 'Department created successfully.'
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
