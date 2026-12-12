use DigisureERP
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Nitesh Srivastava
-- Create date: 05.10.2026
-- Description:	Consume the Password Reset Link
-- =============================================
CREATE PROCEDURE ERP_ConsumePasswordResetRequest
	-- Add the parameters for the stored procedure here
	@RequestId INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	DECLARE @Username NVARCHAR(200);
	DECLARE @PasswordHash NVARCHAR(500);
	DECLARE @Status INT;
	DECLARE @RequestExist INT;
	
	SELECT @Username = Username,
		   @PasswordHash = PasswordHash,
		   @Status = Status
	FROM [dbo].[PasswordResetRequest]
	WHERE [RequestId] = @RequestId

	SELECT @RequestExist = Count(*) FROM [dbo].[PasswordResetRequest]
	WHERE Username = @Username And Status = 0

	IF @RequestExist = 0
		BEGIN
			SELECT Message = 'This request is already Consumed.Please raise another',
				   Code    = 404,
				   Success = 'false'
			RETURN;
		END
	ELSE
		BEGIN
			UPDATE Users SET PasswordHash = @PasswordHash 
			WHERE Username = @Username

			Update [dbo].[PasswordResetRequest] SET Status = 1 
			WHERE [RequestId] = @RequestId

			SELECT Message = 'Password Reset successfully.Please Login',
				   Code    = 200,
				   Success = 'true'
		END

END
GO
