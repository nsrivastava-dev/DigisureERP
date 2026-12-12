USE [DigisureERP_Dev]
GO
/****** Object:  StoredProcedure [Finance].[VoucherType_Update]    Script Date: 14/10/2026 10:46:17 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherType_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[VoucherType_Update]
GO
/****** Object:  StoredProcedure [Finance].[VoucherType_Insert]    Script Date: 14/10/2026 10:46:17 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherType_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[VoucherType_Insert]
GO
/****** Object:  StoredProcedure [Finance].[VoucherType_GetAll]    Script Date: 14/10/2026 10:46:17 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherType_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[VoucherType_GetAll]
GO
/****** Object:  StoredProcedure [Finance].[VoucherType_Get]    Script Date: 14/10/2026 10:46:17 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherType_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[VoucherType_Get]
GO
/****** Object:  StoredProcedure [Finance].[VoucherType_Delete]    Script Date: 14/10/2026 10:46:17 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[VoucherType_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[VoucherType_Delete]
GO
/****** Object:  StoredProcedure [Finance].[VoucherType_Delete]    Script Date: 14/10/2026 10:46:17 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL DELETE VOUCHER_TYPE DATA
-- ======================================================================
CREATE   PROCEDURE [Finance].[VoucherType_Delete]
	@VtCode NVARCHAR(4)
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
				FROM [Finance].[VOUCHER_TYPE]
				WHERE [VT_CODE] = @VtCode
		)
		BEGIN
			SELECT
			  Message  = 'VOUCHER_TYPE not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [Finance].[VOUCHER_TYPE]
			WHERE [VT_CODE] = @VtCode;
		SELECT
			  Message = 'VOUCHER_TYPE deleted successfully.'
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
/****** Object:  StoredProcedure [Finance].[VoucherType_Get]    Script Date: 14/10/2026 10:46:17 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL GET VOUCHER_TYPE DATA BY [Finance].[Finance_VoucherType_Get]
-- ======================================================================
CREATE   PROCEDURE [Finance].[VoucherType_Get]
    @VtCode NVARCHAR(4)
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
			SELECT [VT_CODE] AS [VtCode], [VT_NAME] AS [VtName], [VT_L_NUMBER] AS [VtLNumber], [VT_NATURE] AS [VtNature], [VT_MONTHLY_NUMBER] AS [VtMonthlyNumber], [VT_DATEWISE_NUMBER] AS [VtDatewiseNumber]
			FROM [Finance].[VOUCHER_TYPE]
			WHERE [VT_CODE] = @VtCode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[VoucherType_GetAll]    Script Date: 14/10/2026 10:46:17 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL GET ALL VOUCHER_TYPE DATA 
-- ======================================================================
CREATE   PROCEDURE [Finance].[VoucherType_GetAll]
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
			SELECT [VT_CODE] AS [VtCode], [VT_NAME] AS [VtName], [VT_L_NUMBER] AS [VtLNumber], [VT_NATURE] AS [VtNature], [VT_MONTHLY_NUMBER] AS [VtMonthlyNumber], [VT_DATEWISE_NUMBER] AS [VtDatewiseNumber]
			FROM [Finance].[VOUCHER_TYPE]
			ORDER BY [VT_CODE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[VoucherType_Insert]    Script Date: 14/10/2026 10:46:17 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL INSERT VOUCHER_TYPE DATA
-- ======================================================================
CREATE   PROCEDURE  [Finance].[VoucherType_Insert]
    @VtCode NVARCHAR(4),
    @VtName NVARCHAR(60),
    @VtLNumber INT = NULL,
    @VtNature TINYINT = NULL,
    @VtMonthlyNumber BIT = NULL,
    @VtDatewiseNumber BIT = NULL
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
			INSERT INTO [Finance].[VOUCHER_TYPE] ([VT_CODE], [VT_NAME], [VT_L_NUMBER], [VT_NATURE], [VT_MONTHLY_NUMBER], [VT_DATEWISE_NUMBER])
			VALUES (@VtCode, @VtName, @VtLNumber, @VtNature, @VtMonthlyNumber, @VtDatewiseNumber);
		SELECT
			  Message = 'VOUCHER TYPE saved successfully.'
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
/****** Object:  StoredProcedure [Finance].[VoucherType_Update]    Script Date: 14/10/2026 10:46:17 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL UPDATE VOUCHER_TYPE DATA
-- ======================================================================
CREATE   PROCEDURE [Finance].[VoucherType_Update]
    @VtCode NVARCHAR(4),
    @VtName				 NVARCHAR(60),
    @VtLNumber				 INT = NULL,
    @VtNature				 TINYINT = NULL,
    @VtMonthlyNumber				 BIT = NULL,
    @VtDatewiseNumber				 BIT = NULL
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
			FROM [Finance].[VOUCHER_TYPE]
			WHERE [VT_CODE] = @VtCode
		)
		BEGIN
			SELECT
			  Message  = 'VOUCHER TYPE not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [Finance].[VOUCHER_TYPE]
			SET
			[VT_NAME]		 = @VtName,
           [VT_L_NUMBER]		 = @VtLNumber,
           [VT_NATURE]		 = @VtNature,
           [VT_MONTHLY_NUMBER]		 = @VtMonthlyNumber,
           [VT_DATEWISE_NUMBER]		 = @VtDatewiseNumber
			WHERE [VT_CODE] = @VtCode;
		SELECT
			  Message = 'VOUCHER TYPE updated successfully.'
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
