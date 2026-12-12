USE [ITWorksHBL]
GO
/****** Object:  StoredProcedure [dbo].[Material_Uom_Insert]    Script Date: 27-Jun-26 10:50:50 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Nitesh Srivastava
-- Create date: 04.07.2026
-- Description:	For Creating The Material Budget Head Master
-- =============================================
CREATE PROCEDURE [dbo].[Material_BudgetHead_Insert]
(
	-- Add the parameters for the stored procedure here
	@BudgetHeadCode    INT,
	@BudgetHeadName    NVARCHAR(30),
	@BudgetHeadType    INT = NULL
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
            FROM [Material].[BHEADS]
            WHERE [bh_code] = @BudgetHeadCode
        )
        BEGIN
            SELECT
                  Message = 'Budget Head already exists.'
                , Success = 'FALSE'
                , Code    = '409';
            RETURN;
        END

        INSERT INTO [Material].[BHEADS]
        (
			[bh_code]
		   ,[bh_name]
		   ,[BH_TYPE]
        )
        VALUES
        (
			@BudgetHeadCode
		   ,@BudgetHeadName
		   ,@BudgetHeadType
        );

        SELECT
              Message = 'Budget Head created successfully.'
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
