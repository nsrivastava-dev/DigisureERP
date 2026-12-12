use DigisureERP
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Nitesh Srivastava
-- Create date: 05.10.2026
-- Description:	Gets the List of Password Reset Request
-- =============================================
CREATE PROCEDURE ERP_GetPasswordResetRequest
	-- Add the parameters for the stored procedure here
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT [RequestId]
		 , [Username]
		 , [PasswordHash]
		 , [CreatedAt] = FORMAT(CreatedAt,'dd/MMM/yyyy')
		 , [Status]
		 , [StatusValue] = CASE WHEN Status = 0 THEN 'Raised'
								WHEN Status = 1 THEN 'Consumed'
							END
	FROM [dbo].[PasswordResetRequest]
END
GO
