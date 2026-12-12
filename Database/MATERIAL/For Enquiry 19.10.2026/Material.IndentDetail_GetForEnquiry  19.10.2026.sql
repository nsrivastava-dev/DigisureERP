SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Nitesh Srivastava
-- Create date: 19.10.2026
-- Description:	Gets the Detail Data of the Indent
-- =============================================
CREATE PROCEDURE Material.IndentDetail_GetForEnquiry 
	-- Add the parameters for the stored procedure here
	@IndentNo  INT,
	@DataPeriod INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	 SELECT
          ItemCode		=   IT.it_item    
	    , ItemName		=	IM.i_name		
	    , Uom     		=	IM.i_uom		
        , Quantity      =	IT.it_qty     
        , Stock			=	IT.it_stock   
        , OrderQuantity	=	IT.it_ordqty  
        , Rate			=	IT.it_rate    
        , Amount		=	IT.it_amt     
        , Expense		=	IT.it_expense 
        , ExpenseName	=	EX.ET_NAME    
        , Narration		=	IT.it_narr    
    FROM Material.Ind_Tran IT
    LEFT JOIN Material.Item IM ON IM.i_code = IT.it_item
    LEFT JOIN Material.Expense EX ON EX.ET_CODE = IT.it_expense
    WHERE IT.it_no = @IndentNo
    AND IT.it_dataperiod = @DataPeriod;
END
GO
