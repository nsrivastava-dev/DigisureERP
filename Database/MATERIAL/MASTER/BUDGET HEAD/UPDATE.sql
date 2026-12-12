USE [ITWorksHBL]
GO
/****** Object:  StoredProcedure [dbo].[Material_Plant_Update]    Script Date: 27-Jun-26 10:44:52 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Nitesh Srivastava
-- Create date: 27.06.2026
-- Description:	Updates The Material Budget Head Master
-- =============================================
CREATE PROCEDURE [dbo].[Material_BudgetHead_Update]
(
	-- Add the parameters for the stored procedure here
      @BudgetHeadCode		INT
	, @BudgetHeadName		NVARCHAR(30)
	, @BudgetHeadType		INT = NULL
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

        UPDATE [Material].[BHEADS]
        SET
             [bh_name]  = @BudgetHeadName
			,[BH_TYPE]  = @BudgetHeadType
        WHERE [bh_code]	= @BudgetHeadCode;

        SELECT
              Message = 'Budget Head updated successfully.'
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
