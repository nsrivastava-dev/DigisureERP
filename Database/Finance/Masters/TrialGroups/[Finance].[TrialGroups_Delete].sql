USE [DigisureERP_Dev]
GO
-- ============================================================================
-- AUTHOR      : Raja
-- CREATE DATE : 01.Oct.2026
-- DESCRIPTION : TrialGroups — Delete (leaf only; blocks if accounts are linked)
-- ============================================================================
CREATE OR ALTER PROCEDURE [Finance].[TrialGroups_Delete]
    @GroupCode NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsLastLevel BIT;
    SELECT @IsLastLevel = IsLastLevel FROM Finance.TrialGroups WHERE GroupCode = @GroupCode;

    IF @IsLastLevel IS NULL
    BEGIN
        SELECT Success = 0, Message = 'Group not found.', Code = '404';
        RETURN;
    END

    IF @IsLastLevel = 0
    BEGIN
        SELECT Success = 0, Message = 'Only leaf groups (last-level) can be deleted.', Code = '400';
        RETURN;
    END

    -- Block if accounts are linked
    DECLARE @AccCount INT = (SELECT COUNT(*) FROM Finance.ACCOUNTS WHERE A_GroupCode = @GroupCode);
    IF @AccCount > 0
    BEGIN
        SELECT Success = 0,
               Message = 'Cannot delete: ' + CAST(@AccCount AS NVARCHAR) + ' account(s) are assigned to this group.',
               Code = '409';
        RETURN;
    END

    -- Block if has children (defensive — leaf should have none)
    IF EXISTS (SELECT 1 FROM Finance.TrialGroups WHERE ParentGroupCode = @GroupCode)
    BEGIN
        SELECT Success = 0, Message = 'Cannot delete: this group has child groups.', Code = '409';
        RETURN;
    END

    BEGIN TRANSACTION;
    BEGIN TRY
        DELETE FROM Finance.TrialGroups WHERE GroupCode = @GroupCode;
        COMMIT TRANSACTION;
        SELECT Success = 1, Message = 'Group deleted successfully.', Code = '200';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        SELECT Success = 0, Message = ERROR_MESSAGE(), Code = '500';
    END CATCH
END
GO
