SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Nitesh Srivastava
-- Create date: 21.10.2026
-- Description:	Gets the List of Enquiry
-- =============================================
CREATE PROCEDURE Material.Enquiry_GetAll
	-- Add the parameters for the stored procedure here
	@FinancialYearID INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
    SET DATEFORMAT DMY;
    -- Insert statements for procedure here
	DECLARE @MaterialFinancialYear INT

	SELECT @MaterialFinancialYear = Material FROM FinancialYear WHERE FinancialYearID = @FinancialYearID

	SELECT DataPeriod		= [en_dataperiod]
		 , EnquiryNo		= [en_no]
		 , ItemCode			= [en_item]
		 , ItemName			= I.[i_name]
		 , Quantity			= [en_qty]
		 , SupplierCode		= [en_supp]
		 , SupplierName		= S.[sp_name]
		 , EnquiryDate		= FORMAT([en_date],'dd/MMM/yyyy hh:mm:ss tt')
		 , IndentDataPeriod = [en_ind_dataperiod]
		 , IndentNo			= [en_indno]
		 , Narration		= [en_narr]
		 , EnquiryType		= ot.OT_NAME
	FROM [Material].[Enquiry] E
	LEFT JOIN [Material].[Item] I ON I.i_code = E.en_item
	LEFT JOIN [Material].[Supplier] S ON S.sp_code = E.en_supp
	LEFT JOIN Material.Order_Type ot ON ot.OT_CODE = E.en_type
	WHERE en_dataperiod = @MaterialFinancialYear

END
GO
