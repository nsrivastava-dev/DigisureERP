SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Nitesh Srivastava
-- Create date: 26.06.2026
-- Description:	Deletes a Expense Type on the basis of ExpenseType Code
-- =============================================
CREATE PROCEDURE Material_ExpenseType_Delete
	-- Add the parameters for the stored procedure here
	@ExpenseTypeCode INT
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
            FROM [Material].[Expense]
            WHERE [ET_CODE] = @ExpenseTypeCode
        )
        BEGIN
            SELECT
                  Message = 'Expense Type not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        DELETE FROM [Material].[Expense]
        WHERE [ET_CODE] = @ExpenseTypeCode;

        SELECT
              Message = 'Expense Type deleted successfully.'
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
