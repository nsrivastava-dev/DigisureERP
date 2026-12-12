USE [DigisureERP_Dev]
GO
-- ============================================================================
-- AUTHOR      : Raja
-- CREATE DATE : 01.Oct.2026
-- DESCRIPTION : TrialGroups — Insert (leaf or node; root inserts are blocked)
--               If ParentGroupCode was a leaf, it is promoted to a node.
-- ============================================================================
CREATE OR ALTER PROCEDURE [Finance].[TrialGroups_Insert]
    @GroupCode       NVARCHAR(50),
    @GroupName       NVARCHAR(255),
    @ParentGroupCode NVARCHAR(50),
    @IsLastLevel     BIT,
    @DisplayOrder    INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET DATEFORMAT DMY;

    -- Block root inserts
    IF @ParentGroupCode IS NULL OR LTRIM(RTRIM(@ParentGroupCode)) = ''
    BEGIN
        SELECT Success = 0, Message = 'Root-level groups cannot be added from here.', Code = '400';
        RETURN;
    END

    -- Validate parent exists
    DECLARE @ParentLevel    TINYINT;
    DECLARE @ParentStatType VARCHAR(10);
    DECLARE @ParentIsLast   BIT;
    SELECT  @ParentLevel    = GroupLevel,
            @ParentStatType = StatementType,
            @ParentIsLast   = IsLastLevel
    FROM Finance.TrialGroups
    WHERE GroupCode = @ParentGroupCode;

    IF @ParentLevel IS NULL
    BEGIN
        SELECT Success = 0, Message = 'Parent group not found.', Code = '404';
        RETURN;
    END

    -- Duplicate code check
    IF EXISTS (SELECT 1 FROM Finance.TrialGroups WHERE GroupCode = @GroupCode)
    BEGIN
        SELECT Success = 0, Message = 'Group Code already exists.', Code = '409';
        RETURN;
    END

    BEGIN TRANSACTION;
    BEGIN TRY
        -- If parent was a leaf, promote it to a node
        IF @ParentIsLast = 1
            UPDATE Finance.TrialGroups SET IsLastLevel = 0 WHERE GroupCode = @ParentGroupCode;

        INSERT INTO Finance.TrialGroups
            (GroupCode, GroupName, GroupLevel, ParentGroupCode, IsLastLevel, StatementType, DisplayOrder)
        VALUES
            (@GroupCode, @GroupName, @ParentLevel + 1, @ParentGroupCode, @IsLastLevel, @ParentStatType, @DisplayOrder);

        COMMIT TRANSACTION;
        SELECT Success = 1, Message = 'Group added successfully.', Code = '200';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        SELECT Success = 0, Message = ERROR_MESSAGE(), Code = '500';
    END CATCH
END
GO
