USE [DigisureERP_Dev]
GO
/****** Object:  StoredProcedure [Finance].[AccountType_Update]    Script Date: 14/10/2026 10:23:17 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[AccountType_Update]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[AccountType_Update]
GO
/****** Object:  StoredProcedure [Finance].[AccountType_Insert]    Script Date: 14/10/2026 10:23:17 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[AccountType_Insert]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[AccountType_Insert]
GO
/****** Object:  StoredProcedure [Finance].[AccountType_GetAll]    Script Date: 14/10/2026 10:23:17 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[AccountType_GetAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[AccountType_GetAll]
GO
/****** Object:  StoredProcedure [Finance].[AccountType_Get]    Script Date: 14/10/2026 10:23:17 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[AccountType_Get]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[AccountType_Get]
GO
/****** Object:  StoredProcedure [Finance].[AccountType_Delete]    Script Date: 14/10/2026 10:23:17 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Finance].[AccountType_Delete]') AND type in (N'P', N'PC'))
DROP PROCEDURE [Finance].[AccountType_Delete]
GO
/****** Object:  StoredProcedure [Finance].[AccountType_Delete]    Script Date: 14/10/2026 10:23:17 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 09.July.2026
-- DESCRIPTION  : ACCOUNT_TYPE - Delete
-- ======================================================================
CREATE   PROCEDURE [Finance].[AccountType_Delete]
(
    @AccountTypeCode SMALLINT
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF NOT EXISTS
        (
            SELECT 1
            FROM Finance.ACCOUNT_TYPE
            WHERE AT_CODE = @AccountTypeCode
        )
        BEGIN
            SELECT
                  Message = 'Account Type not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

        DELETE FROM Finance.ACCOUNT_TYPE
        WHERE AT_CODE = @AccountTypeCode;

        SELECT
              Message = 'Account Type deleted successfully.'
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
/****** Object:  StoredProcedure [Finance].[AccountType_Get]    Script Date: 14/10/2026 10:23:17 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 09.July.2026
-- DESCRIPTION  : ACCOUNT_TYPE - Get by Code
-- ======================================================================
CREATE    PROCEDURE [Finance].[AccountType_Get]
(
    @AccountTypeCode SMALLINT
)
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;

  SELECT
      AccountTypeCode = AT_CODE
    , AccountTypeName = AT_NAME
		FROM Finance.ACCOUNT_TYPE
    WHERE AT_CODE = @AccountTypeCode;
END

GO
/****** Object:  StoredProcedure [Finance].[AccountType_GetAll]    Script Date: 14/10/2026 10:23:17 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 09.July.2026
-- DESCRIPTION  : ACCOUNT_TYPE - Get All
-- ======================================================================
CREATE PROCEDURE [Finance].[AccountType_GetAll]
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;

   SELECT
      AccountTypeCode = AT_CODE
    , AccountTypeName = AT_NAME
FROM Finance.ACCOUNT_TYPE
ORDER BY AT_CODE;
END

GO
/****** Object:  StoredProcedure [Finance].[AccountType_Insert]    Script Date: 14/10/2026 10:23:17 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 09.July.2026
-- DESCRIPTION  : ACCOUNT_TYPE - Insert
-- ======================================================================
CREATE PROCEDURE [Finance].[AccountType_Insert]
(
      @AccountTypeCode SMALLINT
    , @AccountTypeName NVARCHAR(30) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF EXISTS
        (
            SELECT 1
            FROM Finance.ACCOUNT_TYPE
            WHERE AT_CODE = @AccountTypeCode
        )
        BEGIN
            SELECT
                  Message = 'Account Type already exists.'
                , Success = 'FALSE'
                , Code    = '409';
            RETURN;
        END

        INSERT INTO Finance.ACCOUNT_TYPE
				 (
				       AT_CODE
				     , AT_NAME
				 )
        VALUES
						(
						      @AccountTypeCode
						    , @AccountTypeName
						)

        SELECT
              Message = 'Account Type created successfully.'
            , Success = 'TRUE'
            , Code    = '201';

    END TRY
    BEGIN CATCH
        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '401';
    END CATCH
END

GO
/****** Object:  StoredProcedure [Finance].[AccountType_Update]    Script Date: 14/10/2026 10:23:17 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ======================================================================
-- AUTHOR       : Jaya Srivastava
-- CREATE DATE  : 09.July.2026
-- DESCRIPTION  : ACCOUNT_TYPE - Update
-- ======================================================================
CREATE PROCEDURE [Finance].[AccountType_Update]
(
      @AccountTypeCode SMALLINT
    , @AccountTypeName NVARCHAR(30) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF NOT EXISTS
        (
            SELECT 1
            FROM Finance.ACCOUNT_TYPE
            WHERE AT_CODE = @AccountTypeCode
        )
        BEGIN
            SELECT
                  Message = 'Account Type not found.'
                , Success = 'FALSE'
                , Code    = '404';
            RETURN;
        END

       UPDATE Finance.ACCOUNT_TYPE
							SET
						  AT_NAME = @AccountTypeName
				WHERE AT_CODE	= @AccountTypeCode

        SELECT
              Message = 'Account Type updated successfully.'
            , Success = 'TRUE'
            , Code    = '202';

    END TRY
    BEGIN CATCH
        SELECT
              Message = ERROR_MESSAGE()
            , Success = 'FALSE'
            , Code    = '402';
    END CATCH
END

GO
