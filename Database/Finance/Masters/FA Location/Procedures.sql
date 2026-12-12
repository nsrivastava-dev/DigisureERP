USE [DigisureERP_Dev]
GO
/****** Object:  StoredProcedure [Finance].[FaLocation_Update]    Script Date: 14/10/2026 10:44:35 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[FaLocation_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[FaLocation_Update]
GO
/****** Object:  StoredProcedure [Finance].[FaLocation_Insert]    Script Date: 14/10/2026 10:44:35 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[FaLocation_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[FaLocation_Insert]
GO
/****** Object:  StoredProcedure [Finance].[FaLocation_GetAll]    Script Date: 14/10/2026 10:44:35 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[FaLocation_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[FaLocation_GetAll]
GO
/****** Object:  StoredProcedure [Finance].[FaLocation_Get]    Script Date: 14/10/2026 10:44:35 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[FaLocation_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[FaLocation_Get]
GO
/****** Object:  StoredProcedure [Finance].[FaLocation_Delete]    Script Date: 14/10/2026 10:44:35 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[FaLocation_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[FaLocation_Delete]
GO
/****** Object:  StoredProcedure [Finance].[FaLocation_Delete]    Script Date: 14/10/2026 10:44:35 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL DELETE FA_Location DATA
-- ======================================================================
CREATE   PROCEDURE [Finance].[FaLocation_Delete]
	@LCode TINYINT
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;
	-- VALIDATION -------- START
	-- VALIDATION -------- END
	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
		IF NOT EXISTS
		(
			SELECT 1
				FROM [Finance].[FA_Location]
				WHERE [L_CODE] = @LCode
		)
		BEGIN
			SELECT
			  Message  = 'Location not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [Finance].[FA_Location]
			WHERE [L_CODE] = @LCode;
		SELECT
			  Message = 'Location deleted successfully.'
			, Success = 'TRUE'
			, Code    = '203';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[FaLocation_Get]    Script Date: 14/10/2026 10:44:35 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL GET FA_Location DATA BY [Finance].[Finance_FaLocation_Get]
-- ======================================================================
CREATE   PROCEDURE [Finance].[FaLocation_Get]
    @LCode TINYINT
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			SELECT	
					[L_CODE] AS [LCode]
				, [L_NAME] AS [LName]
			FROM [Finance].[FA_Location]
			WHERE [L_CODE] = @LCode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[FaLocation_GetAll]    Script Date: 14/10/2026 10:44:35 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL GET ALL FA_Location DATA 
-- ======================================================================
CREATE   PROCEDURE [Finance].[FaLocation_GetAll]
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;
	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			SELECT
					[L_CODE] AS [LCode]
				, [L_NAME] AS [LName]
			FROM [Finance].[FA_Location]
			ORDER BY [L_CODE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[FaLocation_Insert]    Script Date: 14/10/2026 10:44:35 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL INSERT FA_Location DATA
-- ======================================================================
CREATE   PROCEDURE  [Finance].[FaLocation_Insert]
    @LCode TINYINT,
    @LName NVARCHAR(100) = NULL
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;
	-- VALIDATION -------- START
	-- VALIDATION -------- END
	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
			INSERT INTO [Finance].[FA_Location]
				(
					[L_CODE]
				, [L_NAME]
				)
			VALUES
				(	
						@LCode
					, @LName
				);
		SELECT
			  Message = 'Location saved successfully.'
			, Success = 'TRUE'
			, Code    = '201';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[FaLocation_Update]    Script Date: 14/10/2026 10:44:35 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL UPDATE FA_Location DATA
-- ======================================================================
CREATE   PROCEDURE [Finance].[FaLocation_Update]
    @LCode TINYINT,
    @LName				 NVARCHAR(100) = NULL
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;
	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
		IF NOT EXISTS
		(
			SELECT 1
			FROM [Finance].[FA_Location]
			WHERE [L_CODE] = @LCode
		)
		BEGIN
			SELECT
			  Message  = 'Location not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [Finance].[FA_Location]
			SET
			[L_NAME]		 = @LName
			WHERE [L_CODE] = @LCode;
		SELECT
			  Message = 'Location updated successfully.'
			, Success = 'TRUE'
			, Code    = '202';
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
