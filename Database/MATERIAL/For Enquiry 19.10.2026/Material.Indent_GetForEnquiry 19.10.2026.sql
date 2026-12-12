SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Nitesh Srivastava
-- Create date: 19.10.2026
-- Description:	<Description,,>
-- EXEC Material.Indent_GetForEnquiry 201
-- =============================================
CREATE OR ALTER PROCEDURE Material.Indent_GetForEnquiry
	-- Add the parameters for the stored procedure here
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT
		    IndentNo                   =  i.im_no
		 ,  DataPeriod                 =  i.im_dataperiod
		 ,  IndentDate	               =  FORMAT(i.im_date, 'dd/MMM/yyyy hh:mm:ss tt')
		 ,  IndentType	               =  ot.OT_NAME  
		 ,  RequiredDate               =  FORMAT(i.im_reqdt, 'dd/MMM/yyyy hh:mm:ss tt')
		 ,  CostCentre	               =  cc.cc_name  
		 ,  Indentor	               =  E.e_name  
		 ,  Department	               =  d.d_name    
		 ,  ImExpectedConsumptionMonth =  i.IM_ExpectedConsumptionMonth 
		 ,	Status                     =  CASE
												WHEN i.it_Approval_sts = 0  THEN 'Pending'
												WHEN i.it_Approval_sts = 11 THEN 'Approved By HOD'
												WHEN i.it_Approval_sts = 12 THEN 'Reverted By HOD'
												WHEN i.it_Approval_sts = 13 THEN 'Rejected By HOD'
												WHEN i.it_Approval_sts = 31 THEN 'Approved By Unit Head'
												WHEN i.it_Approval_sts = 32 THEN 'Reverted By Unit Head'
												WHEN i.it_Approval_sts = 33 THEN 'Rejected By Unit Head'
											END 

	FROM Material.Indents i
	LEFT JOIN Material.C_Centre  cc ON cc.cc_code = i.im_ccnt
	LEFT JOIN Material.Department d ON d.d_code  = i.im_dept
	LEFT JOIN Material.Order_Type ot ON ot.OT_CODE = i.im_ind_type
	LEFT JOIN HRMS.EMPLOYEE E ON E.E_CODE = i.im_indtr
	WHERE I.it_Approval_sts = 31
	  AND NOT EXISTS
  (
      SELECT 1
      FROM Material.Enquiry en
      WHERE en.en_ind_dataperiod = i.im_dataperiod
        AND en.en_indno = i.im_no
  )
END
GO
