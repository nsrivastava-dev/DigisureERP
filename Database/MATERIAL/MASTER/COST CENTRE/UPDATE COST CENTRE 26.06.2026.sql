USE [ITWorksHBL]
GO
/****** Object:  StoredProcedure [dbo].[Material_CostCentre_Update]    Script Date: 26-Jun-26 11:25:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Nitesh Srivastava
-- Create date: 26.06.2026
-- Description:	For Updating The Material Cost Center Master
-- EXEC [dbo].[Material_CostCentre_Update] 'NIT01','Nitesh','S','AA001','NITESH SRIVASTAVA','012',1,null,'2026-06-26','2026-06-30',1,1,1,null,null
-- =============================================
ALTER PROCEDURE [dbo].[Material_CostCentre_Update]
	-- Add the parameters for the stored procedure here
	@CostCentreCode				  NVARCHAR(6),
	@CostCentreName				  NVARCHAR(40),
	@CostCentreStation			  NVARCHAR(4),
	@CostCentreAccountCode		  NVARCHAR(5),
	@CostCentreLongName			  NVARCHAR(80),
	@CostCentreOldCode			  NVARCHAR(6),
	@CostCentrePlant			  INT,
	@CostCentreType				  INT,
	@CostCentreStartDate		  DATETIME,
	@CostCentreEndDate			  DATETIME,
	@CostCentreCorI				  BIT,
	@CostCentreLocked			  BIT,
	@CostCentreProcess			  BIT,
	@CostCentreStoreAbstract	  BIT,
	@CostCentreConsumptionDtlCode NVARCHAR(3) = NULL,
	@CostCentreConsumptionCcCode  INT = null
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;
    -- Insert statements for procedure here
	 BEGIN TRY

        IF NOT EXISTS
        (
            SELECT 1
            FROM [Material].[C_Centre]
            WHERE [cc_code] = @CostCentreCode
        )
        BEGIN
            SELECT
                  Message = 'Cost Centre not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        UPDATE [Material].[C_Centre]
        SET  [cc_code]							= @CostCentreCode
		   , [cc_name]							= @CostCentreName
		   , [cc_stncd]							= @CostCentreStation
		   , [cc_accode]						= @CostCentreAccountCode
		   , [cc_c_or_i]						= @CostCentreCorI
		   , [cc_plant]							= @CostCentrePlant
		   , [cc_lock]							= @CostCentreLocked
		   , [cc_startdt]						= @CostCentreStartDate
		   , [cc_enddt]							= @CostCentreEndDate
		   , [cc_type]							= @CostCentreType
		   , [cc_old_code]						= @CostCentreOldCode
		   , [CC_LONG_NAME]						= @CostCentreLongName
		   , [cc_Process]						= @CostCentreProcess
		   , [CC_CONSIDER_FOR_STORE_ABSTRACT]	= @CostCentreStoreAbstract
        WHERE [cc_code] = @CostCentreCode;

        SELECT
              Message = 'Cost Centre updated successfully.'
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
