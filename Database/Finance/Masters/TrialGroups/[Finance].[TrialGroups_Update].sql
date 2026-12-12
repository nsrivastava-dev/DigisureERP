USE [DigisureERP_Dev]
GO
-- ============================================================================
-- AUTHOR      : Raja
-- CREATE DATE : 01.Oct.2026
-- DESCRIPTION : TrialGroups — Update GroupName and DisplayOrder only.
--               Structural fields (Code, Level, Parent, StatementType) are immutable.
-- ============================================================================
CREATE OR ALTER PROCEDURE [Finance].[TrialGroups_Update]
    @GroupCode    NVARCHAR(50),
    @GroupName    NVARCHAR(255),
    @DisplayOrder INT           = NULL,
    @BsplHeadCode NUMERIC(18,0) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Finance.TrialGroups WHERE GroupCode = @GroupCode)
    BEGIN
        SELECT Success = 0, Message = 'Group not found.', Code = '404';
        RETURN;
    END

    BEGIN TRY
        UPDATE Finance.TrialGroups
        SET GroupName    = @GroupName,
            DisplayOrder = @DisplayOrder,
            BsplHeadCode = @BsplHeadCode
        WHERE GroupCode = @GroupCode;

        SELECT Success = 1, Message = 'Group updated successfully.', Code = '200';
    END TRY
    BEGIN CATCH
        SELECT Success = 0, Message = ERROR_MESSAGE(), Code = '500';
    END CATCH
END
GO
