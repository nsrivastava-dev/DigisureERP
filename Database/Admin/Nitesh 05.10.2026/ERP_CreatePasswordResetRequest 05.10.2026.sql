use DigisureERP
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Nitesh Srivastava
-- Create date: 05.10.2026
-- Description:	Creates Password Reset Request
-- EXEC ERP_CreatePasswordResetRequest 'asdas','asdsa'
-- =============================================
CREATE OR ALTER PROCEDURE ERP_CreatePasswordResetRequest
	-- Add the parameters for the stored procedure here
	@Username NVARCHAR(200),
	@PasswordHash NVARCHAR(500)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	DECLARE @UserExist INT;
	DECLARE @PendingRequestExist INT;
	DECLARE @PendingRequestDate NVARCHAR(20);
	DECLARE @RequestId INT;

	SELECT @UserExist = COUNT(*) FROM [dbo].[Users] 
	WHERE [Username] = @Username

	SELECT @PendingRequestExist = COUNT(*) FROM [dbo].[PasswordResetRequest]
	WHERE Username = @Username AND ISNULL(Status,0) = 0

	SELECT @PendingRequestDate = FORMAT(CreatedAt,'dd/MMM/yyyy') FROM [dbo].[PasswordResetRequest]
	WHERE Username = @Username AND ISNULL(Status,0) = 0
	--PRINT @UserExist
	IF @UserExist = 0
		BEGIN
			SELECT Message = 'No user exist on this username',
				   Code    = 404,
				   Success = 'false'
			RETURN;
		END	
	ELSE	
		BEGIN
			
			IF @PendingRequestExist > 0 
				BEGIN
					SELECT Message = 'There is pending request raised on ' + @PendingRequestDate,
						   Code    = 202,
						   Success = 'false'
					RETURN;
				END
			ELSE
				BEGIN
					INSERT INTO [dbo].[PasswordResetRequest]( [Username]
													, [PasswordHash]
													, [CreatedAt])
											VALUES  ( @Username
											        , @PasswordHash
													, GETDATE()
													)
					SET @RequestId = SCOPE_IDENTITY();
					IF ISNULL(@RequestId,0) > 0 
						BEGIN
							SELECT Message = 'Request Raised Successfully',
								   Code    = 200,
								   Success = 'true'
							RETURN;
						END
					ELSE
					BEGIN
							SELECT Message = 'Request Creation Failed',
							   Code    = 500,
							   Success = 'true'
						RETURN;
					END
				END
		END
END
GO
