-- ==============================================================================
-- DATABASE SCRIPT: Trial Groups Hierarchy & Accounts Table Alteration
-- Database Target: DigisureERP (or applicable target database)
-- Schema: Finance
-- ==============================================================================

USE DigisureERP;
GO

SET NOCOUNT ON;
GO

-- ==============================================================================
-- SECTION 1: CREATE TABLE Finance.TrialGroups
-- ==============================================================================
PRINT '=======================================================';
PRINT '1. Checking / Creating Table: Finance.TrialGroups';
PRINT '=======================================================';

-- Ensure schema exists
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'Finance')
BEGIN
    EXEC('CREATE SCHEMA Finance');
    PRINT 'Schema [Finance] created.';
END
GO

IF OBJECT_ID('Finance.TrialGroups', 'U') IS NULL
BEGIN
    CREATE TABLE Finance.TrialGroups (
        GroupCode        NVARCHAR(50)   NOT NULL,
        GroupName        NVARCHAR(255)  NOT NULL,
        GroupLevel       TINYINT        NOT NULL,
        ParentGroupCode  NVARCHAR(50)   NULL,
        IsLastLevel      BIT            NOT NULL DEFAULT 0,
        StatementType    VARCHAR(10)    NULL,     -- 'BS' (Balance Sheet) or 'PL' (Profit & Loss)
        DisplayOrder     INT            NULL,

        CONSTRAINT PK_TrialGroups PRIMARY KEY CLUSTERED (GroupCode),
        CONSTRAINT FK_TrialGroups_Parent FOREIGN KEY (ParentGroupCode) 
            REFERENCES Finance.TrialGroups (GroupCode),
        CONSTRAINT CHK_TrialGroups_Level1 CHECK (
            (GroupLevel = 1 AND ParentGroupCode IS NULL) OR 
            (GroupLevel > 1 AND ParentGroupCode IS NOT NULL)
        )
    );

    CREATE NONCLUSTERED INDEX IX_TrialGroups_ParentGroupCode 
        ON Finance.TrialGroups (ParentGroupCode);
        
    CREATE NONCLUSTERED INDEX IX_TrialGroups_GroupLevel 
        ON Finance.TrialGroups (GroupLevel);
        
    CREATE NONCLUSTERED INDEX IX_TrialGroups_DisplayOrder 
        ON Finance.TrialGroups (DisplayOrder);

    PRINT 'Table [Finance.TrialGroups] and its indexes created successfully.';
END
ELSE
BEGIN
    PRINT 'Table [Finance.TrialGroups] already exists.';
END
GO


-- ==============================================================================
-- SECTION 2: POPULATE Finance.TrialGroups DATA (62 HIERARCHICAL RECORDS)
-- Ordered by GroupLevel (1 to 6) to ensure parent records exist before children
-- ==============================================================================
PRINT '';
PRINT '=======================================================';
PRINT '2. Populating / Synchronizing 62 Records in Finance.TrialGroups';
PRINT '=======================================================';

BEGIN TRANSACTION;
BEGIN TRY

    -- Temporary table to hold source definition
    CREATE TABLE #SrcTrialGroups (
        GroupCode        NVARCHAR(50)   NOT NULL,
        GroupName        NVARCHAR(255)  NOT NULL,
        GroupLevel       TINYINT        NOT NULL,
        ParentGroupCode  NVARCHAR(50)   NULL,
        IsLastLevel      BIT            NOT NULL,
        StatementType    VARCHAR(10)    NOT NULL,
        DisplayOrder     INT            NOT NULL
    );

    INSERT INTO #SrcTrialGroups (GroupCode, GroupName, GroupLevel, ParentGroupCode, IsLastLevel, StatementType, DisplayOrder)
    VALUES
        -- Level 1 (Roots)
        (N'AST', N'Asset', 1, NULL, 0, 'BS', 1),
        (N'LIA', N'Liabilities', 1, NULL, 0, 'BS', 2),
        (N'INC', N'Income', 1, NULL, 0, 'PL', 3),
        (N'EXP', N'Expenses', 1, NULL, 0, 'PL', 4),

        -- Level 2
        (N'AST01', N'Non - current assets', 2, N'AST', 0, 'BS', 10),
        (N'AST02', N'Current assets', 2, N'AST', 0, 'BS', 30),
        (N'LIA01', N'EQUITY', 2, N'LIA', 0, 'BS', 50),
        (N'LIA02', N'LIABILITIES', 2, N'LIA', 0, 'BS', 60),
        (N'INC01', N'Revenue from operations', 2, N'INC', 1, 'PL', 110),
        (N'INC02', N'Other income', 2, N'INC', 1, 'PL', 120),
        (N'EXP01', N'Cost of materials consumed', 2, N'EXP', 1, 'PL', 130),
        (N'EXP02', N'Purchase of goods for resale', 2, N'EXP', 1, 'PL', 140),
        (N'EXP03', N'Changes in inventories of finished goods, work - in - progress and stock - in - trade', 2, N'EXP', 1, 'PL', 150),
        (N'EXP04', N'Employee benefits expenses', 2, N'EXP', 1, 'PL', 160),
        (N'EXP05', N'Depreciation and amortization expenses', 2, N'EXP', 1, 'PL', 170),
        (N'EXP06', N'Finance costs', 2, N'EXP', 1, 'PL', 180),
        (N'EXP07', N'Other expenses', 2, N'EXP', 1, 'PL', 190),
        (N'EXP08', N'Pre-operative and trail run expenses capitalised', 2, N'EXP', 1, 'PL', 200),

        -- Level 3
        (N'AST0101', N'Property, plant and Equipment', 3, N'AST01', 1, 'BS', 11),
        (N'AST0102', N'Capital work - in - progress', 3, N'AST01', 1, 'BS', 12),
        (N'AST0103', N'Other intangible assets', 3, N'AST01', 1, 'BS', 13),
        (N'AST0104', N'Financial assets', 3, N'AST01', 0, 'BS', 14),
        (N'AST0105', N'Deferred tax asset (net)', 3, N'AST01', 1, 'BS', 19),
        (N'AST0106', N'Other non - current assets', 3, N'AST01', 1, 'BS', 20),
        (N'AST0201', N'Inventories', 3, N'AST02', 1, 'BS', 31),
        (N'AST0202', N'Biological asset', 3, N'AST02', 1, 'BS', 32),
        (N'AST0203', N'Assets Held for disposal', 3, N'AST02', 1, 'BS', 33),
        (N'AST0204', N'Financial assets', 3, N'AST02', 0, 'BS', 34),
        (N'AST0205', N'Other current assets', 3, N'AST02', 1, 'BS', 39),
        (N'AST0206', N'Current Tax Assets (Net)', 3, N'AST02', 1, 'BS', 40),
        (N'LIA0101', N'Head Office Balance', 3, N'LIA01', 1, 'BS', 51),
        (N'LIA0102', N'Other equity', 3, N'LIA01', 1, 'BS', 52),
        (N'LIA0201', N'Non - current liabilities', 3, N'LIA02', 0, 'BS', 70),
        (N'LIA0202', N'Current liabilities', 3, N'LIA02', 0, 'BS', 90),

        -- Level 4
        (N'AST010401', N'Investments', 4, N'AST0104', 1, 'BS', 15),
        (N'AST010402', N'Loans', 4, N'AST0104', 1, 'BS', 16),
        (N'AST010403', N'Bank Balances other than cash & cash equivalents', 4, N'AST0104', 1, 'BS', 17),
        (N'AST010404', N'Other financial assets', 4, N'AST0104', 1, 'BS', 18),
        (N'AST020401', N'Trade receivables', 4, N'AST0204', 1, 'BS', 35),
        (N'AST020402', N'Cash and cash equivalents', 4, N'AST0204', 1, 'BS', 36),
        (N'AST020403', N'Bank Balances other than cash & cash equivalents', 4, N'AST0204', 1, 'BS', 37),
        (N'AST020404', N'Other financial assets', 4, N'AST0204', 1, 'BS', 38),
        (N'LIA020101', N'Financial liabilities', 4, N'LIA0201', 0, 'BS', 71),
        (N'LIA020102', N'Other non - current liabilities', 4, N'LIA0201', 1, 'BS', 78),
        (N'LIA020103', N'Provisions', 4, N'LIA0201', 1, 'BS', 79),
        (N'LIA020104', N'Deferred tax liabilities (net)', 4, N'LIA0201', 1, 'BS', 80),
        (N'LIA020201', N'Financial liabilities', 4, N'LIA0202', 0, 'BS', 91),
        (N'LIA020202', N'Other current liabilities', 4, N'LIA0202', 1, 'BS', 98),
        (N'LIA020203', N'Provisions', 4, N'LIA0202', 1, 'BS', 99),
        (N'LIA020204', N'Current tax liabilities (net)', 4, N'LIA0202', 1, 'BS', 100),

        -- Level 5
        (N'LIA02010101', N'Borrowings', 5, N'LIA020101', 1, 'BS', 72),
        (N'LIA02010102', N'Lease Liabilities', 5, N'LIA020101', 1, 'BS', 73),
        (N'LIA02010103', N'Trade payables', 5, N'LIA020101', 0, 'BS', 74),
        (N'LIA02010104', N'Other financial liabilities', 5, N'LIA020101', 1, 'BS', 77),
        (N'LIA02020101', N'Borrowings', 5, N'LIA020201', 1, 'BS', 92),
        (N'LIA02020102', N'Lease Liabilities', 5, N'LIA020201', 1, 'BS', 93),
        (N'LIA02020103', N'Trade payables', 5, N'LIA020201', 0, 'BS', 94),
        (N'LIA02020104', N'Other financial liabilities', 5, N'LIA020201', 1, 'BS', 97),

        -- Level 6
        (N'LIA0201010301', N'Total outstanding due of micro enterprises and small enterprises', 6, N'LIA02010103', 1, 'BS', 75),
        (N'LIA0201010302', N'Total outstanding due of creditors other than micro enterprises and small enterprises', 6, N'LIA02010103', 1, 'BS', 76),
        (N'LIA0202010301', N'Total outstanding due of micro enterprises and small enterprises', 6, N'LIA02020103', 1, 'BS', 95),
        (N'LIA0202010302', N'Total outstanding due of creditors other than micro enterprises and small enterprises', 6, N'LIA02020103', 1, 'BS', 96);

    -- Level-by-level upsert ensures parent foreign key integrity
    DECLARE @lvl INT = 1;
    WHILE @lvl <= 6
    BEGIN
        MERGE Finance.TrialGroups AS Target
        USING (SELECT * FROM #SrcTrialGroups WHERE GroupLevel = @lvl) AS Source
        ON (Target.GroupCode = Source.GroupCode)
        WHEN MATCHED THEN
            UPDATE SET 
                Target.GroupName       = Source.GroupName,
                Target.GroupLevel      = Source.GroupLevel,
                Target.ParentGroupCode = Source.ParentGroupCode,
                Target.IsLastLevel     = Source.IsLastLevel,
                Target.StatementType   = Source.StatementType,
                Target.DisplayOrder    = Source.DisplayOrder
        WHEN NOT MATCHED BY TARGET THEN
            INSERT (GroupCode, GroupName, GroupLevel, ParentGroupCode, IsLastLevel, StatementType, DisplayOrder)
            VALUES (Source.GroupCode, Source.GroupName, Source.GroupLevel, Source.ParentGroupCode, Source.IsLastLevel, Source.StatementType, Source.DisplayOrder);

        SET @lvl = @lvl + 1;
    END

    DROP TABLE #SrcTrialGroups;

    COMMIT TRANSACTION;
    PRINT 'All 62 records successfully populated / synchronized in [Finance.TrialGroups].';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
    RAISERROR(@ErrMsg, 16, 1);
END CATCH
GO


-- ==============================================================================
-- SECTION 3: ALTER TABLE Finance.Accounts (ADD A_GroupCode & FOREIGN KEY)
-- ==============================================================================
PRINT '';
PRINT '=======================================================';
PRINT '3. Altering Table: Finance.Accounts';
PRINT '=======================================================';

-- 3.1 Add Column A_GroupCode if not present
IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_SCHEMA = 'Finance' 
      AND TABLE_NAME = 'Accounts' 
      AND COLUMN_NAME = 'A_GroupCode'
)
BEGIN
    ALTER TABLE Finance.Accounts 
    ADD A_GroupCode NVARCHAR(50) NULL;
    PRINT 'Column [A_GroupCode] successfully added to [Finance.Accounts].';
END
ELSE
BEGIN
    PRINT 'Column [A_GroupCode] already exists in [Finance.Accounts].';
END
GO

-- 3.2 Add Foreign Key Constraint FK_ACCOUNTS_TRIALGROUPS if not present
IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys 
    WHERE name = 'FK_ACCOUNTS_TRIALGROUPS'
      AND parent_object_id = OBJECT_ID('Finance.Accounts')
)
BEGIN
    ALTER TABLE Finance.Accounts 
    ADD CONSTRAINT FK_ACCOUNTS_TRIALGROUPS 
    FOREIGN KEY (A_GroupCode) REFERENCES Finance.TrialGroups (GroupCode);
    PRINT 'Foreign Key constraint [FK_ACCOUNTS_TRIALGROUPS] successfully created.';
END
ELSE
BEGIN
    PRINT 'Foreign Key constraint [FK_ACCOUNTS_TRIALGROUPS] already exists.';
END
GO

-- 3.3 Create Non-Clustered Index on A_GroupCode for fast reporting joins
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_Accounts_A_GroupCode' 
      AND object_id = OBJECT_ID('Finance.Accounts')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Accounts_A_GroupCode 
        ON Finance.Accounts (A_GroupCode);
    PRINT 'Index [IX_Accounts_A_GroupCode] successfully created on [Finance.Accounts](A_GroupCode).';
END
ELSE
BEGIN
    PRINT 'Index [IX_Accounts_A_GroupCode] already exists.';
END
GO


-- ==============================================================================
-- SECTION 4: VERIFICATION REPORT
-- ==============================================================================
PRINT '';
PRINT '=======================================================';
PRINT '4. Verification Summary';
PRINT '=======================================================';

SELECT 
    'Finance.TrialGroups Record Count' AS [Check], 
    COUNT(*) AS [Value] 
FROM Finance.TrialGroups
UNION ALL
SELECT 
    'Finance.TrialGroups Leaf Groups (IsLastLevel = 1)', 
    COUNT(*) 
FROM Finance.TrialGroups 
WHERE IsLastLevel = 1
UNION ALL
SELECT 
    'Finance.Accounts with A_GroupCode column present', 
    COUNT(*) 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_SCHEMA = 'Finance' AND TABLE_NAME = 'Accounts' AND COLUMN_NAME = 'A_GroupCode';
GO
