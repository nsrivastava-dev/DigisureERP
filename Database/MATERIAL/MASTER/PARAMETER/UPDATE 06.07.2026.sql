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
-- Description:	Updates The Material Parameter Master
-- =============================================
CREATE PROCEDURE [dbo].[Material_Parameter_Update]
(
	-- Add the parameters for the stored procedure here
      @ParameterCode		INT
	, @ParameterName		NVARCHAR(30)
	, @ParameterType		BIT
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
            FROM [Material].[Parameter]
            WHERE [PM_CODE] = @ParameterCode
        )
        BEGIN
            SELECT
                  Message = 'Parameter not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        UPDATE [Material].[Parameter]
        SET
             [PM_NAME]  = @ParameterName
			,[PM_TYPE]  = @ParameterType
        WHERE [PM_CODE]	= @ParameterCode;

        SELECT
              Message = 'Parameter updated successfully.'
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
