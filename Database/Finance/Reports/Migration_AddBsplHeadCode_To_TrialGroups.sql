USE [DigisureERP_Dev]
GO
-- ============================================================================
-- AUTHOR      : Raja
-- CREATE DATE : 29.Oct.2026
-- DESCRIPTION : Add BsplHeadCode to Finance.TrialGroups to link each TB group
--               to a BS/PL face head in Finance.BSPL_HEADS.
--               Run once on Dev, then on Prod.
-- ============================================================================
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('Finance.TrialGroups') AND name = 'BsplHeadCode'
)
BEGIN
    ALTER TABLE Finance.TrialGroups
    ADD BsplHeadCode NUMERIC(18,0) NULL
        CONSTRAINT FK_TrialGroups_BsplHeadCode
        FOREIGN KEY REFERENCES Finance.BSPL_HEADS(BS_CODE);

    PRINT 'BsplHeadCode column added to Finance.TrialGroups';
END
ELSE
    PRINT 'BsplHeadCode already exists — skipped';
GO
