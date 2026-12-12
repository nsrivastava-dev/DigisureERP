USE [DigisureERP_Dev]
GO
/****** Object:  StoredProcedure [Finance].[Bank_Update]    Script Date: 14/10/2026 10:24:36 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Bank_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Bank_Update]
GO
/****** Object:  StoredProcedure [Finance].[Bank_Insert]    Script Date: 14/10/2026 10:24:36 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Bank_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Bank_Insert]
GO
/****** Object:  StoredProcedure [Finance].[Bank_GetAll]    Script Date: 14/10/2026 10:24:36 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Bank_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Bank_GetAll]
GO
/****** Object:  StoredProcedure [Finance].[Bank_Get]    Script Date: 14/10/2026 10:24:36 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Bank_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Bank_Get]
GO
/****** Object:  StoredProcedure [Finance].[Bank_Delete]    Script Date: 14/10/2026 10:24:36 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[Bank_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[Bank_Delete]
GO
/****** Object:  StoredProcedure [Finance].[Bank_Delete]    Script Date: 14/10/2026 10:24:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL DELETE BANK DATA
-- ======================================================================
CREATE   PROCEDURE [Finance].[Bank_Delete]
	@BCode INT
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
				FROM [Finance].[BANK]
				WHERE [B_CODE] = @BCode
		)
		BEGIN
			SELECT
			  Message  = 'BANK not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			DELETE FROM [Finance].[BANK]
			WHERE [B_CODE] = @BCode;
		SELECT
			  Message = 'BANK deleted successfully.'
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
/****** Object:  StoredProcedure [Finance].[Bank_Get]    Script Date: 14/10/2026 10:24:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL GET BANK DATA BY [Finance].[Finance_Bank_Get]
-- ======================================================================
CREATE   PROCEDURE [Finance].[Bank_Get]
    @BCode INT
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
			SELECT [B_CODE] AS [BCode], [B_NAME] AS [BName], [B_AC_CODE] AS [BAcCode], [B_CC_ACCOUNT] AS [BCcAccount], [B_CC_LIMIT] AS [BCcLimit], [B_LOCK] AS [BLock], [B_OP_BAL] AS [BOpBal], [B_DB_CR] AS [BDbCr], [B_Cheque_Name_Top] AS [BChequeNameTop], [B_Cheque_Name_Left] AS [BChequeNameLeft], [B_Cheque_Name_Length] AS [BChequeNameLength], [B_Cheque_Date_Top] AS [BChequeDateTop], [B_Cheque_Date_Left] AS [BChequeDateLeft], [B_Cheque_Date_Length] AS [BChequeDateLength], [B_Cheque_Amt_Top] AS [BChequeAmtTop], [B_Cheque_Amt_Left] AS [BChequeAmtLeft], [B_Cheque_Amt_Length] AS [BChequeAmtLength], [B_Cheque_AmtWords_Top] AS [BChequeAmtWordsTop], [B_Cheque_AmtWords_Left] AS [BChequeAmtWordsLeft], [B_Cheque_AmtWords_Length] AS [BChequeAmtWordsLength], [b_acpayee_top] AS [BAcpayeeTop], [b_acpayee_left] AS [BAcpayeeLeft], [b_ac_payee_left] AS [BAcPayeeLeft2], [B_AcCode_top] AS [BAcCodeTop], [B_AcCode_Left] AS [BAcCodeLeft], [B_AcCode_Len] AS [BAcCodeLen], [B_Ftr1_top] AS [BFtr1Top], [B_Ftr1_Left] AS [BFtr1Left], [B_Ftr1_Len] AS [BFtr1Len], [B_Ftr2_top] AS [BFtr2Top], [B_Ftr2_Left] AS [BFtr2Left], [B_Ftr2_Len] AS [BFtr2Len], [B_Ftr3_top] AS [BFtr3Top], [B_Ftr3_Left] AS [BFtr3Left], [B_Ftr3_Len] AS [BFtr3Len], [b_Acnumber] AS [BAcnumber], [B_RTGS_DEBIT_AC_CODE] AS [BRtgsDebitAcCode], [B_Address1] AS [BAddress1], [B_Address2] AS [BAddress2], [B_Address3] AS [BAddress3]
			FROM [Finance].[BANK]
			WHERE [B_CODE] = @BCode;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END


GO
/****** Object:  StoredProcedure [Finance].[Bank_GetAll]    Script Date: 14/10/2026 10:24:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL GET ALL BANK DATA 
-- ======================================================================
CREATE   PROCEDURE [Finance].[Bank_GetAll]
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
			SELECT [B_CODE] AS [BCode], [B_NAME] AS [BName]
			, [B_AC_CODE] AS [BAcCode], [B_CC_ACCOUNT] AS [BCcAccount], [B_CC_LIMIT] AS [BCcLimit], [B_LOCK] AS [BLock], [B_OP_BAL] AS [BOpBal], [B_DB_CR] AS [BDbCr], [B_Cheque_Name_Top] AS [BChequeNameTop], [B_Cheque_Name_Left] AS [BChequeNameLeft], [B_Cheque_Name_Length] AS [BChequeNameLength], [B_Cheque_Date_Top] AS [BChequeDateTop], [B_Cheque_Date_Left] AS [BChequeDateLeft], [B_Cheque_Date_Length] AS [BChequeDateLength], [B_Cheque_Amt_Top] AS [BChequeAmtTop], [B_Cheque_Amt_Left] AS [BChequeAmtLeft], [B_Cheque_Amt_Length] AS [BChequeAmtLength], [B_Cheque_AmtWords_Top] AS [BChequeAmtWordsTop], [B_Cheque_AmtWords_Left] AS [BChequeAmtWordsLeft], [B_Cheque_AmtWords_Length] AS [BChequeAmtWordsLength], [b_acpayee_top] AS [BAcpayeeTop]
			, [b_acpayee_left] AS [BAcpayeeLeft], [b_ac_payee_left] AS [BAcPayeeLeft2],
			[B_AcCode_top] AS [BAcCodeTop], [B_AcCode_Left] AS [BAcCodeLeft], [B_AcCode_Len] AS [BAcCodeLen],
			[B_Ftr1_top] AS [BFtr1Top], [B_Ftr1_Left] AS [BFtr1Left], [B_Ftr1_Len] AS [BFtr1Len], [B_Ftr2_top]
			AS [BFtr2Top], [B_Ftr2_Left] AS [BFtr2Left], [B_Ftr2_Len] AS [BFtr2Len], [B_Ftr3_top] AS [BFtr3Top],
			[B_Ftr3_Left] AS [BFtr3Left], [B_Ftr3_Len] AS [BFtr3Len], [b_Acnumber] AS [BAcnumber], [B_RTGS_DEBIT_AC_CODE]
			AS [BRtgsDebitAcCode], [B_Address1] AS [BAddress1], [B_Address2] AS [BAddress2], [B_Address3] AS [BAddress3]
			FROM [Finance].[BANK]
			ORDER BY [B_CODE] DESC;
	END TRY

	BEGIN CATCH
		SELECT
			  Message = ERROR_MESSAGE()
			, Success = 'FALSE'
			, Code    = '403';
	END CATCH
END
GO
/****** Object:  StoredProcedure [Finance].[Bank_Insert]    Script Date: 14/10/2026 10:24:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL INSERT BANK DATA
-- ======================================================================
CREATE   PROCEDURE  [Finance].[Bank_Insert]
    @BCode INT,
    @BName NVARCHAR(80),
    @BAcCode NVARCHAR(10) = NULL,
    @BCcAccount BIT = NULL,
    @BCcLimit DECIMAL(18,4) = NULL,
    @BLock BIT = NULL,
    @BOpBal DECIMAL(18,4) = NULL,
    @BDbCr BIT = NULL,
    @BChequeNameTop INT = NULL,
    @BChequeNameLeft INT = NULL,
    @BChequeNameLength INT = NULL,
    @BChequeDateTop INT = NULL,
    @BChequeDateLeft INT = NULL,
    @BChequeDateLength INT = NULL,
    @BChequeAmtTop INT = NULL,
    @BChequeAmtLeft INT = NULL,
    @BChequeAmtLength INT = NULL,
    @BChequeAmtWordsTop INT = NULL,
    @BChequeAmtWordsLeft INT = NULL,
    @BChequeAmtWordsLength INT = NULL,
    @BAcpayeeTop INT = NULL,
    @BAcpayeeLeft INT = NULL,
    @BAcPayeeLeft2 INT = NULL,
    @BAcCodeTop INT = NULL,
    @BAcCodeLeft INT = NULL,
    @BAcCodeLen INT = NULL,
    @BFtr1Top INT = NULL,
    @BFtr1Left INT = NULL,
    @BFtr1Len INT = NULL,
    @BFtr2Top INT = NULL,
    @BFtr2Left INT = NULL,
    @BFtr2Len INT = NULL,
    @BFtr3Top INT = NULL,
    @BFtr3Left INT = NULL,
    @BFtr3Len INT = NULL,
    @BAcnumber NVARCHAR(40) = NULL,
    @BRtgsDebitAcCode NVARCHAR(40) = NULL,
    @BAddress1 NVARCHAR(100) = NULL,
    @BAddress2 NVARCHAR(100) = NULL,
    @BAddress3 NVARCHAR(100) = NULL,
    @BChqdateGap INT = NULL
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
			INSERT INTO [Finance].[BANK] ([B_CODE], [B_NAME], [B_AC_CODE], [B_CC_ACCOUNT], [B_CC_LIMIT], [B_LOCK], [B_OP_BAL], [B_DB_CR], [B_Cheque_Name_Top], [B_Cheque_Name_Left], [B_Cheque_Name_Length], [B_Cheque_Date_Top], [B_Cheque_Date_Left], [B_Cheque_Date_Length], [B_Cheque_Amt_Top], [B_Cheque_Amt_Left], [B_Cheque_Amt_Length], [B_Cheque_AmtWords_Top], [B_Cheque_AmtWords_Left], [B_Cheque_AmtWords_Length], [b_acpayee_top], [b_acpayee_left], [b_ac_payee_left], [B_AcCode_top], [B_AcCode_Left], [B_AcCode_Len], [B_Ftr1_top], [B_Ftr1_Left], [B_Ftr1_Len], [B_Ftr2_top], [B_Ftr2_Left], [B_Ftr2_Len], [B_Ftr3_top], [B_Ftr3_Left], [B_Ftr3_Len], [b_Acnumber], [B_RTGS_DEBIT_AC_CODE], [B_Address1], [B_Address2], [B_Address3], [B_CHQDATE_GAP])
			VALUES (@BCode, @BName, @BAcCode, @BCcAccount, @BCcLimit, @BLock, @BOpBal, @BDbCr, @BChequeNameTop, @BChequeNameLeft, @BChequeNameLength, @BChequeDateTop, @BChequeDateLeft, @BChequeDateLength, @BChequeAmtTop, @BChequeAmtLeft, @BChequeAmtLength, @BChequeAmtWordsTop, @BChequeAmtWordsLeft, @BChequeAmtWordsLength, @BAcpayeeTop
			, @BAcpayeeLeft, @BAcPayeeLeft2, @BAcCodeTop, @BAcCodeLeft, @BAcCodeLen, @BFtr1Top, @BFtr1Left, @BFtr1Len, @BFtr2Top, @BFtr2Left, @BFtr2Len, @BFtr3Top, @BFtr3Left, @BFtr3Len, @BAcnumber, @BRtgsDebitAcCode, @BAddress1, @BAddress2, @BAddress3, @BChqdateGap);
		SELECT
			  Message = 'BANK saved successfully.'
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
/****** Object:  StoredProcedure [Finance].[Bank_Update]    Script Date: 14/10/2026 10:24:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================================
-- AUTHOR       : YOGRAJ VERMA
-- CREATE DATE  : 10 Jul 2026
-- DESCRIPTION  : IT WILL UPDATE BANK DATA
-- ======================================================================
CREATE   PROCEDURE [Finance].[Bank_Update]
    @BCode INT,
    @BName									NVARCHAR(80),
    @BAcCode								NVARCHAR(10)		= NULL,
    @BCcAccount							BIT							= NULL,
    @BCcLimit								DECIMAL(18,4)		= NULL,
    @BLock									BIT							= NULL,
    @BOpBal									DECIMAL(18,4)		= NULL,
    @BDbCr									BIT							= NULL,
    @BChequeNameTop					INT							= NULL,
    @BChequeNameLeft				INT							= NULL,
    @BChequeNameLength			INT							= NULL,
    @BChequeDateTop					INT							= NULL,
    @BChequeDateLeft				INT							= NULL,
    @BChequeDateLength			INT							= NULL,
    @BChequeAmtTop					INT							= NULL,
    @BChequeAmtLeft					INT							= NULL,
    @BChequeAmtLength				INT							= NULL,
    @BChequeAmtWordsTop			INT							= NULL,
    @BChequeAmtWordsLeft		INT							= NULL,
    @BChequeAmtWordsLength	INT							= NULL,
    @BAcpayeeTop						INT							= NULL,
    @BAcpayeeLeft						INT							= NULL,
    @BAcPayeeLeft2					INT							= NULL,
    @BAcCodeTop							INT							= NULL,
    @BAcCodeLeft						INT							= NULL,
    @BAcCodeLen							INT							= NULL,
    @BFtr1Top								INT							= NULL,
    @BFtr1Left							INT							= NULL,
    @BFtr1Len								INT							= NULL,
    @BFtr2Top								INT							= NULL,
    @BFtr2Left							INT							= NULL,
    @BFtr2Len								INT							= NULL,
    @BFtr3Top								INT							= NULL,
    @BFtr3Left							INT							= NULL,
    @BFtr3Len								INT							= NULL,
    @BAcnumber							NVARCHAR(40)		= NULL,
    @BRtgsDebitAcCode				NVARCHAR(40)		= NULL,
    @BAddress1							NVARCHAR(100)		= NULL,
    @BAddress2							NVARCHAR(100)		= NULL,
    @BAddress3							NVARCHAR(100)		= NULL,
    @BChqdateGap						INT							= NULL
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
			FROM [Finance].[BANK]
			WHERE [B_CODE] = @BCode
		)
		BEGIN
			SELECT
			  Message  = 'BANK not found.'
			, Success  = 'FALSE'
			, Code     = '404';
			RETURN;
		END
			UPDATE [Finance].[BANK]
			SET
					 [B_NAME]											= @BName,
           [B_AC_CODE]									= @BAcCode,
           [B_CC_ACCOUNT]								= @BCcAccount,
           [B_CC_LIMIT]									= @BCcLimit,
           [B_LOCK]											= @BLock,
           [B_OP_BAL]										= @BOpBal,
           [B_DB_CR]										= @BDbCr,
           [B_Cheque_Name_Top]					= @BChequeNameTop,
           [B_Cheque_Name_Left]					= @BChequeNameLeft,
           [B_Cheque_Name_Length]				= @BChequeNameLength,
           [B_Cheque_Date_Top]					= @BChequeDateTop,
           [B_Cheque_Date_Left]					= @BChequeDateLeft,
           [B_Cheque_Date_Length]				= @BChequeDateLength,
           [B_Cheque_Amt_Top]						= @BChequeAmtTop,
           [B_Cheque_Amt_Left]					= @BChequeAmtLeft,
           [B_Cheque_Amt_Length]				= @BChequeAmtLength,
           [B_Cheque_AmtWords_Top]			= @BChequeAmtWordsTop,
           [B_Cheque_AmtWords_Left]			= @BChequeAmtWordsLeft,
           [B_Cheque_AmtWords_Length]		= @BChequeAmtWordsLength,
           [b_acpayee_top]							= @BAcpayeeTop,
           [b_acpayee_left]							= @BAcpayeeLeft,
           [b_ac_payee_left]						= @BAcPayeeLeft2,
           [B_AcCode_top]								= @BAcCodeTop,
           [B_AcCode_Left]							= @BAcCodeLeft,
           [B_AcCode_Len]								= @BAcCodeLen,
           [B_Ftr1_top]									= @BFtr1Top,
           [B_Ftr1_Left]								= @BFtr1Left,
           [B_Ftr1_Len]									= @BFtr1Len,
           [B_Ftr2_top]									= @BFtr2Top,
           [B_Ftr2_Left]								= @BFtr2Left,
           [B_Ftr2_Len]									= @BFtr2Len,
           [B_Ftr3_top]									= @BFtr3Top,
           [B_Ftr3_Left]								= @BFtr3Left,
           [B_Ftr3_Len]									= @BFtr3Len,
           [b_Acnumber]									= @BAcnumber,
           [B_RTGS_DEBIT_AC_CODE]				= @BRtgsDebitAcCode,
           [B_Address1]									= @BAddress1,
           [B_Address2]									= @BAddress2,
           [B_Address3]									= @BAddress3,
           [B_CHQDATE_GAP]							= @BChqdateGap
			WHERE [B_CODE]										= @BCode;
		SELECT
			  Message = 'BANK updated successfully.'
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
