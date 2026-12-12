USE [DigisureERP_Dev]
GO
/****** Object:  StoredProcedure [Finance].[Accounts_Update]    Script Date: 14/10/2026 10:21:29 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Accounts_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Accounts_Update]
GO
/****** Object:  StoredProcedure [Finance].[Accounts_Insert]    Script Date: 14/10/2026 10:21:29 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Accounts_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Accounts_Insert]
GO
/****** Object:  StoredProcedure [Finance].[Accounts_GetAll]    Script Date: 14/10/2026 10:21:29 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Accounts_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Accounts_GetAll]
GO
/****** Object:  StoredProcedure [Finance].[Accounts_Get]    Script Date: 14/10/2026 10:21:29 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Accounts_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Accounts_Get]
GO
/****** Object:  StoredProcedure [Finance].[Accounts_Delete]    Script Date: 14/10/2026 10:21:29 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Accounts_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Accounts_Delete]
GO
/****** Object:  StoredProcedure [Finance].[Accounts_Delete]    Script Date: 14/10/2026 10:21:29 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 09 Jul 2026
-- DESCRIPTION  : IT WILL DELETE ACCOUNTS DATA
-- ======================================================================
CREATE   PROCEDURE [Finance].[Accounts_Delete]
	@ACode NVARCHAR(10)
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
				FROM [Finance].[ACCOUNTS]
				WHERE [A_CODE] = @ACode
		)
		BEGIN
			SELECT
			  Message  = 'ACCOUNTS not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [Finance].[ACCOUNTS]
			WHERE [A_CODE] = @ACode;
		SELECT
			  Message = 'ACCOUNTS deleted successfully.'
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
/****** Object:  StoredProcedure [Finance].[Accounts_Get]    Script Date: 14/10/2026 10:21:29 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : JAYA SRIVASTAVA
-- CREATE DATE  : 09 Jul 2026
-- DESCRIPTION  : IT WILL GET ACCOUNTS DATA BY [Finance].[Finance_Accounts_Get]
-- ======================================================================
CREATE    PROCEDURE [Finance].[Accounts_Get]
    @ACode NVARCHAR(10)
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
			SELECT [A_CODE] AS [ACode], [A_NAME] AS [AName], [A_LEDGER] AS [ALedger], [A_COP_CODE] AS [ACopCode], [A_COP_RATE] AS [ACopRate], [A_OP_BAL] AS [AOpBal], [A_DB_CR] AS [ADbCr], [A_QUANTITY] AS [AQuantity], [A_OP_QTY] AS [AOpQty], [A_TYPE] AS [AType], [A_PROV_CODE] AS [AProvCode], [A_DB_BSPL_HEAD] AS [ADbBsplHead], [A_CR_BSPL_HEAD] AS [ACrBsplHead], [A_AUTO_REF] AS [AAutoRef], [A_ALIAS] AS [AAlias], [A_LOCK] AS [ALock], [A_CLUBBED_LEDGER] AS [AClubbedLedger], [A_CR_DATE] AS [ACrDate], [A_OLD_CODE] AS [AOldCode], [a_last_clos] AS [ALastClos], [a_last_db_cr] AS [ALastDbCr], [A_LAST_CLOS_QTY] AS [ALastClosQty], [A_LAST_DB_BSPL_HEAD] AS [ALastDbBsplHead], [A_LAST_CR_BSPL_HEAD] AS [ALastCrBsplHead], [A_CLOSING_BAL] AS [AClosingBal], [A_TRIAL_SERIAL] AS [ATrialSerial], [S_OLD_CODE] AS [SOldCode], [A_CC_MANDATORY] AS [ACcMandatory], [A_AcGroup] AS [AAcGroup], [A_Dont_Take_CC] AS [ADontTakeCc], [A_UCode] AS [AUCode], [A_DateTime] AS [ADateTime], [A_TAG_OPENING] AS [ATagOpening], [A_SHEETNAME] AS [ASheetname], [A_Dr_CELLNAME] AS [ADrCellname], [A_Cr_CELLNAME] AS [ACrCellname], [A_PrintQty] AS [APrintQty], [A_NATURE] AS [ANature], [A_RCM_APPLICABLE] AS [ARcmApplicable]
			FROM [Finance].[ACCOUNTS]
			WHERE [A_CODE] = @ACode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Accounts_GetAll]    Script Date: 14/10/2026 10:21:29 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : JAYA SRIVASTAVA
-- CREATE DATE  : 09 Jul 2026
-- DESCRIPTION  : IT WILL GET ALL ACCOUNTS DATA 
-- ======================================================================
CREATE      PROCEDURE [Finance].[Accounts_GetAll]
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
			SELECT [A_CODE] AS [ACode], [A_NAME] AS [AName], [A_LEDGER] AS [ALedger], [A_COP_CODE] AS [ACopCode], [A_COP_RATE] AS [ACopRate], [A_OP_BAL] AS [AOpBal], [A_DB_CR] AS [ADbCr], [A_QUANTITY] AS [AQuantity], [A_OP_QTY] AS [AOpQty], [A_TYPE] AS [AType], [A_PROV_CODE] AS [AProvCode], [A_DB_BSPL_HEAD] AS [ADbBsplHead], [A_CR_BSPL_HEAD] AS [ACrBsplHead], [A_AUTO_REF] AS [AAutoRef], [A_ALIAS] AS [AAlias], [A_LOCK] AS [ALock], [A_CLUBBED_LEDGER] AS [AClubbedLedger], [A_CR_DATE] AS [ACrDate], [A_OLD_CODE] AS [AOldCode], [a_last_clos] AS [ALastClos], [a_last_db_cr] AS [ALastDbCr], [A_LAST_CLOS_QTY] AS [ALastClosQty], [A_LAST_DB_BSPL_HEAD] AS [ALastDbBsplHead], [A_LAST_CR_BSPL_HEAD] AS [ALastCrBsplHead], [A_CLOSING_BAL] AS [AClosingBal], [A_TRIAL_SERIAL] AS [ATrialSerial], [S_OLD_CODE] AS [SOldCode], [A_CC_MANDATORY] AS [ACcMandatory], [A_AcGroup] AS [AAcGroup], [A_Dont_Take_CC] AS [ADontTakeCc], [A_UCode] AS [AUCode], [A_DateTime] AS [ADateTime], [A_TAG_OPENING] AS [ATagOpening], [A_SHEETNAME] AS [ASheetname], [A_Dr_CELLNAME] AS [ADrCellname], [A_Cr_CELLNAME] AS [ACrCellname], [A_PrintQty] AS [APrintQty], [A_NATURE] AS [ANature], [A_RCM_APPLICABLE] AS [ARcmApplicable]
			FROM [Finance].[ACCOUNTS]
			ORDER BY [A_CODE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Accounts_Insert]    Script Date: 14/10/2026 10:21:29 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : JAYA SRIVASTAVA
-- CREATE DATE  : 09 Jul 2026
-- DESCRIPTION  : IT WILL INSERT ACCOUNTS DATA
-- ======================================================================
CREATE      PROCEDURE [Finance].[Accounts_Insert]
(
    @ACode						NVARCHAR(10),
    @AName						NVARCHAR(510)		= NULL,
    @ALedger					NVARCHAR(4)			= NULL,
    @ACopCode					SMALLINT				= NULL,
    @ACopRate					DECIMAL(18,4)		= NULL,
    @AOpBal						DECIMAL(18,4)		= NULL,
    @ADbCr						BIT							= NULL,
    @AQuantity				BIT							= NULL,
    @AOpQty						DECIMAL(18,4)		= NULL,
    @AType						SMALLINT				= NULL,
    @AProvCode				NVARCHAR(10)		= NULL,
    @ADbBsplHead			DECIMAL(18,4)		= NULL,
    @ACrBsplHead			DECIMAL(18,4)		= NULL,
    @AAutoRef					BIT							= NULL,
    @AAlias						NVARCHAR(24)		= NULL,
    @ALock						BIT							= NULL,
    @AClubbedLedger		BIT							= NULL,
    @ACrDate					DATETIME				= NULL,
    @AOldCode					NVARCHAR(20)		= NULL,
    @ALastClos				DECIMAL(18,4)		= NULL,
    @ALastDbCr				BIT							= NULL,
    @ALastClosQty			DECIMAL(18,4)		= NULL,
    @ALastDbBsplHead	DECIMAL(18,4)		= NULL,
    @ALastCrBsplHead	DECIMAL(18,4)		= NULL,
    @AClosingBal			DECIMAL(18,4)		= NULL,
    @ATrialSerial			NVARCHAR(10)		= NULL,
    @SOldCode					NVARCHAR(40)		= NULL,
    @ACcMandatory			BIT							= NULL,
    @AAcGroup					NVARCHAR(20)		= NULL,
    @ADontTakeCc			BIT							= NULL,
    @AUCode						NVARCHAR(6)			= NULL,
    @ADateTime				DATETIME				= NULL,
    @ATagOpening			DECIMAL(18,4)		= NULL,
    @ASheetname				NVARCHAR(40)		= NULL,
    @ADrCellname			NVARCHAR(20)		= NULL,
    @ACrCellname			NVARCHAR(20)		= NULL,
    @APrintQty				BIT							= NULL,
    @ANature					TINYINT					= NULL,
    @ARcmApplicable		BIT							= NULL
)
AS
BEGIN
	-- SET NOCOUNT ON ADDED TO PREVENT EXTRA RESULT SETS FROM
	-- INTERFERING WITH SELECT STATEMENTS.
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;
	-- INSERT STATEMENTS FOR PROCEDURE HERE
	BEGIN TRY
		INSERT INTO [Finance].[ACCOUNTS] 
							(
								[A_CODE]
							, [A_NAME]
							, [A_LEDGER]
							, [A_COP_CODE]
							, [A_COP_RATE]
							, [A_OP_BAL]
							, [A_DB_CR]
							, [A_QUANTITY]
							, [A_OP_QTY]
							, [A_TYPE]
							, [A_PROV_CODE]
							, [A_DB_BSPL_HEAD]
							, [A_CR_BSPL_HEAD]
							, [A_AUTO_REF]
							, [A_ALIAS]
							, [A_LOCK]
							, [A_CLUBBED_LEDGER]
							, [A_CR_DATE]
							, [A_OLD_CODE]
							, [a_last_clos]
							, [a_last_db_cr]
							, [A_LAST_CLOS_QTY]
							, [A_LAST_DB_BSPL_HEAD]
							, [A_LAST_CR_BSPL_HEAD]
							, [A_CLOSING_BAL]
							, [A_TRIAL_SERIAL]
							, [S_OLD_CODE]
							, [A_CC_MANDATORY]
							, [A_AcGroup]
							, [A_Dont_Take_CC]
							, [A_UCode]
							, [A_DateTime]
							, [A_TAG_OPENING]
							, [A_SHEETNAME]
							, [A_Dr_CELLNAME]
							, [A_Cr_CELLNAME]
							, [A_PrintQty]
							, [A_NATURE]
							, [A_RCM_APPLICABLE]
							)
							VALUES 
							(
									@ACode
								, @AName
								, @ALedger
								, @ACopCode
								, @ACopRate
								, @AOpBal
								, @ADbCr
								, @AQuantity
								, @AOpQty
								, @AType
								, @AProvCode
								, @ADbBsplHead
								, @ACrBsplHead
								, @AAutoRef
								, @AAlias
								, @ALock
								, @AClubbedLedger
								, @ACrDate
								, @AOldCode
								, @ALastClos
								, @ALastDbCr
								, @ALastClosQty
								, @ALastDbBsplHead
								, @ALastCrBsplHead
								, @AClosingBal
								, @ATrialSerial
								, @SOldCode
								, @ACcMandatory
								, @AAcGroup
								, @ADontTakeCc
								, @AUCode
								, @ADateTime
								, @ATagOpening
								, @ASheetname
								, @ADrCellname
								, @ACrCellname
								, @APrintQty
								, @ANature
								, @ARcmApplicable
								);
		SELECT
			  Message = 'ACCOUNTS saved successfully.'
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
/****** Object:  StoredProcedure [Finance].[Accounts_Update]    Script Date: 14/10/2026 10:21:29 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : JAYA SRIVASTAVA 
-- DESCRIPTION  : IT WILL UPDATE ACCOUNTS DATA
-- ======================================================================
CREATE    PROCEDURE [Finance].[Accounts_Update]
 (
    @ACode						NVARCHAR(10),
    @AName						NVARCHAR(510)		= NULL,
    @ALedger					NVARCHAR(4)			= NULL,
    @ACopCode					SMALLINT				= NULL,
    @ACopRate					DECIMAL(18,4)		= NULL,
    @AOpBal						DECIMAL(18,4)		= NULL,
    @ADbCr						BIT							= NULL,
    @AQuantity				BIT							= NULL,
    @AOpQty						DECIMAL(18,4)		= NULL,
    @AType						SMALLINT				= NULL,
    @AProvCode				NVARCHAR(10)		= NULL,
    @ADbBsplHead			DECIMAL(18,4)		= NULL,
    @ACrBsplHead			DECIMAL(18,4)		= NULL,
    @AAutoRef					BIT							= NULL,
    @AAlias						NVARCHAR(24)		= NULL,
    @ALock						BIT							= NULL,
    @AClubbedLedger		BIT							= NULL,
    @ACrDate					DATETIME				= NULL,
    @AOldCode					NVARCHAR(20)		= NULL,
    @ALastClos				DECIMAL(18,4)		= NULL,
    @ALastDbCr				BIT							= NULL,
    @ALastClosQty			DECIMAL(18,4)		= NULL,
    @ALastDbBsplHead	DECIMAL(18,4)		= NULL,
    @ALastCrBsplHead	DECIMAL(18,4)		= NULL,
    @AClosingBal			DECIMAL(18,4)		= NULL,
    @ATrialSerial			NVARCHAR(10)		= NULL,
    @SOldCode					NVARCHAR(40)		= NULL,
    @ACcMandatory			BIT							= NULL,
    @AAcGroup					NVARCHAR(20)		= NULL,
    @ADontTakeCc			BIT							= NULL,
    @AUCode						NVARCHAR(6)			= NULL,
    @ADateTime				DATETIME				= NULL,
    @ATagOpening			DECIMAL(18,4)		= NULL,
    @ASheetname				NVARCHAR(40)		= NULL,
    @ADrCellname			NVARCHAR(20)		= NULL,
    @ACrCellname			NVARCHAR(20)		= NULL,
    @APrintQty				BIT							= NULL,
    @ANature					TINYINT					= NULL,
    @ARcmApplicable		BIT							= NULL
)
AS
BEGIN
	SET NOCOUNT ON;
	SET FMTONLY OFF;
	SET DATEFORMAT DMY;

	BEGIN TRY
		IF NOT EXISTS
		(
			SELECT 1
			FROM [Finance].[ACCOUNTS]
			WHERE [A_CODE] = @ACode
		)
		BEGIN
			SELECT
			  Message  = 'ACCOUNTS not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [Finance].[ACCOUNTS]
			SET
           [A_LEDGER]						= @ALedger,
           [A_COP_CODE]					= @ACopCode,
           [A_COP_RATE]					= @ACopRate,
           [A_OP_BAL]						= @AOpBal,
           [A_DB_CR]						= @ADbCr,
           [A_QUANTITY]					= @AQuantity,
           [A_OP_QTY]						= @AOpQty,
           [A_TYPE]							= @AType,
           [A_PROV_CODE]				=	@AProvCode,
           [A_DB_BSPL_HEAD]			= @ADbBsplHead,
           [A_CR_BSPL_HEAD]			= @ACrBsplHead,
           [A_AUTO_REF]					= @AAutoRef,
           [A_ALIAS]						= @AAlias,
           [A_LOCK]							= @ALock,
           [A_CLUBBED_LEDGER]		= @AClubbedLedger,
           [A_CR_DATE]					= @ACrDate,
           [A_OLD_CODE]					= @AOldCode,
           [a_last_clos]				= @ALastClos,
           [a_last_db_cr]				= @ALastDbCr,
           [A_LAST_CLOS_QTY]		= @ALastClosQty,
           [A_LAST_DB_BSPL_HEAD] =@ALastDbBsplHead,
           [A_LAST_CR_BSPL_HEAD] =@ALastCrBsplHead,
           [A_CLOSING_BAL]			= @AClosingBal,
           [A_TRIAL_SERIAL]			= @ATrialSerial,
           [S_OLD_CODE]					= @SOldCode,
           [A_CC_MANDATORY]			= @ACcMandatory,
           [A_AcGroup]					= @AAcGroup,
           [A_Dont_Take_CC]			= @ADontTakeCc,
           [A_UCode]						= @AUCode,
           [A_DateTime]					= @ADateTime,
           [A_TAG_OPENING]			= @ATagOpening,
           [A_SHEETNAME]				= @ASheetname,
           [A_Dr_CELLNAME]			= @ADrCellname,
           [A_Cr_CELLNAME]			= @ACrCellname,
           [A_PrintQty]					= @APrintQty,
           [A_NATURE]						= @ANature,
           [A_RCM_APPLICABLE]		= @ARcmApplicable
			WHERE [A_CODE] = @ACode;
		SELECT
			  Message = 'ACCOUNTS updated successfully.'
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
