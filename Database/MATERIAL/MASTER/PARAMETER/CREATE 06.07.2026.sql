USE [ITWorksHBL]
GO
/****** Object:  StoredProcedure [dbo].[Material_Uom_Insert]    Script Date: 27-Jun-26 10:50:50 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Nitesh Srivastava
-- Create date: 06.07.2026
-- Description:	For Creating The Material Parameter Master
-- =============================================
CREATE PROCEDURE [dbo].[Material_Parameter_Insert]
(
	-- Add the parameters for the stored procedure here
	@ParameterCode    INT,
	@ParameterName    NVARCHAR(30),
	@ParameterType    BIT 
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
            FROM [Material].[Parameter]
            WHERE [PM_CODE] = @ParameterCode
        )
        BEGIN
            SELECT
                  Message = 'Parameter already exists.'
                , Success = 'FALSE'
                , Code    = '409';
            RETURN;
        END

        INSERT INTO [Material].[Parameter]
        (
			[PM_CODE]
		   ,[PM_NAME]
		   ,[PM_TYPE]
        )
        VALUES
        (
			@ParameterCode
		   ,@ParameterName
		   ,@ParameterType
        );

        SELECT
              Message = 'Parameter created successfully.'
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
