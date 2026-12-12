USE [ITWorksHBL]
GO
/****** Object:  StoredProcedure [dbo].[Material_Uom_Delete]    Script Date: 27-Jun-26 11:32:55 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Nitesh Srivastava
-- Create date: 27.06.2026
-- Description:	Deletes a Budget Head on the basis of Budget Head Code
-- =============================================
CREATE PROCEDURE [dbo].[Material_BudgetHead_Delete]
(
	-- Add the parameters for the stored procedure here
	@BudgetHeadCode    INT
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
            FROM [Material].[BHEADS]
            WHERE [bh_code] = @BudgetHeadCode
        )
        BEGIN
            SELECT
                  Message = 'Budget Head not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        DELETE FROM [Material].[BHEADS]
        WHERE  [bh_code] = @BudgetHeadCode

        SELECT
              Message = 'Budget Head deleted successfully.'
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
