USE [DigisureERP_Dev]
GO
-- ============================================================================
-- AUTHOR      : Raja
-- CREATE DATE : 01.Oct.2026
-- DESCRIPTION : TrialGroups — Get All (flat list for TreeGrid; includes AccountCount)
-- ============================================================================
CREATE OR ALTER PROCEDURE [Finance].[TrialGroups_GetAll]
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;

    SELECT
        GroupCode
      , GroupName
      , GroupLevel
      , ParentGroupCode
      , IsLastLevel
      , StatementType
      , DisplayOrder
      , BsplHeadCode
      , AccountCount = (
            SELECT COUNT(*)
            FROM Finance.ACCOUNTS
            WHERE A_GroupCode = TG.GroupCode
        )
    FROM Finance.TrialGroups TG
    ORDER BY DisplayOrder, GroupCode;
END
GO
