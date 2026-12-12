-- ═══════════════════════════════════════════════════════════════════════════
-- Masterial Cost Setup — Stored Procedures
-- Tables: Material.Department, Material.Sections, Material.Station, Material.CCentre
-- ═══════════════════════════════════════════════════════════════════════════

-- ── Department ───────────────────────────────────────────────────────────

IF OBJECT_ID(N'dbo.usp_Department_GetAll', N'P') IS NOT NULL DROP PROCEDURE dbo.usp_Department_GetAll
go

CREATE PROCEDURE dbo.usp_Department_GetAll
AS
    SELECT d_code AS DCode, d_name AS DName, d_head AS DHead
    FROM   Material.Department
    ORDER  BY d_code;
GO

IF OBJECT_ID(N'dbo.usp_Department_GetById', N'P') IS NOT NULL DROP PROCEDURE dbo.usp_Department_GetById; 
go
CREATE PROCEDURE dbo.usp_Department_GetById
    @Id VARCHAR(20)
AS
    SELECT d_code AS DCode, d_name AS DName, d_head AS DHead
    FROM   Material.Department
    WHERE  d_code = @Id;
GO

IF OBJECT_ID(N'dbo.usp_Department_Insert', N'P') IS NOT NULL DROP PROCEDURE dbo.usp_Department_Insert; 
go

CREATE PROCEDURE dbo.usp_Department_Insert
    @DCode VARCHAR(20),
    @DName VARCHAR(50),
    @DHead VARCHAR(50) = NULL
AS
    INSERT INTO Material.Department (d_code, d_name, d_head)
    VALUES (@DCode, @DName, @DHead);
GO

IF OBJECT_ID(N'dbo.usp_Department_Update', N'P') IS NOT NULL DROP PROCEDURE dbo.usp_Department_Update; 
go
CREATE PROCEDURE dbo.usp_Department_Update
    @DCode VARCHAR(20),
    @DName VARCHAR(50),
    @DHead VARCHAR(50) = NULL
AS
    UPDATE Material.Department
    SET    d_name = @DName, d_head = @DHead
    WHERE  d_code = @DCode;
GO

IF OBJECT_ID(N'dbo.usp_Department_Delete', N'P') IS NOT NULL DROP PROCEDURE dbo.usp_Department_Delete; 
go
CREATE PROCEDURE dbo.usp_Department_Delete
    @Id VARCHAR(20)
AS
    DELETE FROM Material.Department WHERE d_code = @Id;
GO

IF OBJECT_ID(N'dbo.usp_Department_Lookup', N'P') IS NOT NULL DROP PROCEDURE dbo.usp_Department_Lookup;
go
CREATE PROCEDURE dbo.usp_Department_Lookup
AS
    SELECT d_code AS Value, d_name AS Label
    FROM   Material.Department
    ORDER  BY d_code;
GO


-- ── Section ───────────────────────────────────────────────────────────────

IF OBJECT_ID(N'dbo.usp_Section_GetAll', N'P') IS NOT NULL DROP PROCEDURE dbo.usp_Section_GetAll; 
go
CREATE PROCEDURE dbo.usp_Section_GetAll
AS
    SELECT s_code AS SCode, s_name AS SName, s_department AS SDepartment
    FROM   Material.Sections
    ORDER  BY s_code;
GO

IF OBJECT_ID(N'dbo.usp_Section_GetById', N'P') IS NOT NULL DROP PROCEDURE dbo.usp_Section_GetById; 
go
CREATE PROCEDURE dbo.usp_Section_GetById
    @Id VARCHAR(20)
AS
    SELECT s_code AS SCode, s_name AS SName, s_department AS SDepartment
    FROM   Material.Sections
    WHERE  s_code = @Id;
GO

IF OBJECT_ID(N'dbo.usp_Section_Insert', N'P') IS NOT NULL DROP PROCEDURE dbo.usp_Section_Insert; 
go
CREATE PROCEDURE dbo.usp_Section_Insert
    @SCode      VARCHAR(20),
    @SName      VARCHAR(50),
    @SDepartment VARCHAR(20)
AS
    INSERT INTO Material.Sections (s_code, s_name, s_department)
    VALUES (@SCode, @SName, @SDepartment);
GO

IF OBJECT_ID(N'dbo.usp_Section_Update', N'P') IS NOT NULL DROP PROCEDURE dbo.usp_Section_Update; 
go
CREATE PROCEDURE dbo.usp_Section_Update
    @SCode      VARCHAR(20),
    @SName      VARCHAR(50),
    @SDepartment VARCHAR(20)
AS
    UPDATE Material.Sections
    SET    s_name = @SName, s_department = @SDepartment
    WHERE  s_code = @SCode;
GO

IF OBJECT_ID(N'dbo.usp_Section_Delete', N'P') IS NOT NULL DROP PROCEDURE dbo.usp_Section_Delete; 
go
CREATE PROCEDURE dbo.usp_Section_Delete
    @Id VARCHAR(20)
AS
    DELETE FROM Material.Sections WHERE s_code = @Id;
GO

IF OBJECT_ID(N'dbo.usp_Section_Lookup', N'P') IS NOT NULL DROP PROCEDURE dbo.usp_Section_Lookup;
go
CREATE PROCEDURE dbo.usp_Section_Lookup
AS
    SELECT s_code AS Value, s_name AS Label
    FROM   Material.Sections
    ORDER  BY s_code;
GO


-- ── Station ───────────────────────────────────────────────────────────────

IF OBJECT_ID(N'dbo.usp_Station_GetAll', N'P') IS NOT NULL DROP PROCEDURE dbo.usp_Station_GetAll; 
go
CREATE PROCEDURE dbo.usp_Station_GetAll
AS
    SELECT st_code AS StCode, st_name AS StName, st_section AS StSection
    FROM   Material.Station
    ORDER  BY st_code;
GO

IF OBJECT_ID(N'dbo.usp_Station_GetById', N'P') IS NOT NULL DROP PROCEDURE dbo.usp_Station_GetById; 
go
CREATE PROCEDURE dbo.usp_Station_GetById
    @Id VARCHAR(20)
AS
    SELECT st_code AS StCode, st_name AS StName, st_section AS StSection
    FROM   Material.Station
    WHERE  st_code = @Id;
GO

IF OBJECT_ID(N'dbo.usp_Station_Insert', N'P') IS NOT NULL DROP PROCEDURE dbo.usp_Station_Insert; 
go
CREATE PROCEDURE dbo.usp_Station_Insert
    @StCode    VARCHAR(20),
    @StName    VARCHAR(50),
    @StSection VARCHAR(20),
    @StAcCode  VARCHAR(20) = NULL
AS
    INSERT INTO Material.Station (st_code, st_name, st_section)
    VALUES (@StCode, @StName, @StSection);
GO

IF OBJECT_ID(N'dbo.usp_Station_Update', N'P') IS NOT NULL DROP PROCEDURE dbo.usp_Station_Update; 
go
CREATE PROCEDURE dbo.usp_Station_Update
    @StCode    VARCHAR(20),
    @StName    VARCHAR(50),
    @StSection VARCHAR(20),
    @StAcCode  VARCHAR(20) = NULL
AS
    UPDATE Material.Station
    SET    st_name = @StName, st_section = @StSection
    WHERE  st_code = @StCode;
GO

IF OBJECT_ID(N'dbo.usp_Station_Delete', N'P') IS NOT NULL DROP PROCEDURE dbo.usp_Station_Delete; 
go
CREATE PROCEDURE dbo.usp_Station_Delete
    @Id VARCHAR(20)
AS
    DELETE FROM Material.Station WHERE st_code = @Id;
GO

IF OBJECT_ID(N'dbo.usp_Station_Lookup', N'P') IS NOT NULL DROP PROCEDURE dbo.usp_Station_Lookup; 
go
CREATE PROCEDURE dbo.usp_Station_Lookup
AS
    SELECT st_code AS Value, st_name AS Label
    FROM   Material.Station
    ORDER  BY st_code;
GO


-- ── CCentre ───────────────────────────────────────────────────────────────

IF OBJECT_ID(N'dbo.usp_CCentre_GetAll', N'P') IS NOT NULL DROP PROCEDURE dbo.usp_CCentre_GetAll; 
go
CREATE PROCEDURE dbo.usp_CCentre_GetAll
AS
    SELECT cc_code  AS CcCode,  cc_name  AS CcName,  cc_stncd AS CcStncd,
           cc_acode AS CcAccode, cc_cori  AS CcCOrI,  cc_plant AS CcPlant,
           cc_lock  AS CcLock,  cc_startdt AS CcStartdt, cc_enddt AS CcEnddt,
           cc_type  AS CcType,  cc_old_code AS CcOldCode, cc_long_name AS CcLongName,
           cc_process AS CcProcess,
           cc_consider_for_store_abstract AS CcConsiderForStoreAbstract,
           cc_consumption_dtl_code AS CcConsumptionDtlCode,
           cc_consumption_cc_code  AS CcConsumptionCcCode
    FROM   Material.CCentre
    ORDER  BY cc_code;
GO

IF OBJECT_ID(N'dbo.usp_CCentre_GetById', N'P') IS NOT NULL DROP PROCEDURE dbo.usp_CCentre_GetById; 
go
CREATE PROCEDURE dbo.usp_CCentre_GetById
    @Id VARCHAR(20)
AS
    SELECT cc_code  AS CcCode,  cc_name  AS CcName,  cc_stncd AS CcStncd,
           cc_acode AS CcAccode, cc_cori  AS CcCOrI,  cc_plant AS CcPlant,
           cc_lock  AS CcLock,  cc_startdt AS CcStartdt, cc_enddt AS CcEnddt,
           cc_type  AS CcType,  cc_old_code AS CcOldCode, cc_long_name AS CcLongName,
           cc_process AS CcProcess,
           cc_consider_for_store_abstract AS CcConsiderForStoreAbstract,
           cc_consumption_dtl_code AS CcConsumptionDtlCode,
           cc_consumption_cc_code  AS CcConsumptionCcCode
    FROM   Material.CCentre
    WHERE  cc_code = @Id;
GO

IF OBJECT_ID(N'dbo.usp_CCentre_Insert', N'P') IS NOT NULL DROP PROCEDURE dbo.usp_CCentre_Insert; 
go
CREATE PROCEDURE dbo.usp_CCentre_Insert
    @CcCode    VARCHAR(20),
    @CcName    VARCHAR(50),
    @CcStncd   VARCHAR(20),
    @CcAccode  VARCHAR(20)  = NULL,
    @CcCOrI    BIT          = NULL,
    @CcPlant   SMALLINT     = 0,
    @CcLock    BIT          = NULL,
    @CcStartdt DATE         = NULL,
    @CcEnddt   DATE         = NULL,
    @CcType    SMALLINT     = NULL,
    @CcOldCode VARCHAR(20)  = NULL,
    @CcLongName VARCHAR(100) = NULL,
    @CcProcess BIT          = NULL,
    @CcConsiderForStoreAbstract BIT = NULL,
    @CcConsumptionDtlCode VARCHAR(20) = NULL,
    @CcConsumptionCcCode  SMALLINT    = NULL
AS
    INSERT INTO Material.CCentre
        (cc_code, cc_name, cc_stncd, cc_acode, cc_cori, cc_plant,
         cc_lock, cc_startdt, cc_enddt, cc_type, cc_old_code, cc_long_name,
         cc_process, cc_consider_for_store_abstract,
         cc_consumption_dtl_code, cc_consumption_cc_code)
    VALUES
        (@CcCode, @CcName, @CcStncd, @CcAccode, @CcCOrI, @CcPlant,
         @CcLock, @CcStartdt, @CcEnddt, @CcType, @CcOldCode, @CcLongName,
         @CcProcess, @CcConsiderForStoreAbstract,
         @CcConsumptionDtlCode, @CcConsumptionCcCode);
GO

IF OBJECT_ID(N'dbo.usp_CCentre_Update', N'P') IS NOT NULL DROP PROCEDURE dbo.usp_CCentre_Update; 
go
CREATE PROCEDURE dbo.usp_CCentre_Update
    @CcCode    VARCHAR(20),
    @CcName    VARCHAR(50),
    @CcStncd   VARCHAR(20),
    @CcAccode  VARCHAR(20)  = NULL,
    @CcCOrI    BIT          = NULL,
    @CcPlant   SMALLINT     = 0,
    @CcLock    BIT          = NULL,
    @CcStartdt DATE         = NULL,
    @CcEnddt   DATE         = NULL,
    @CcType    SMALLINT     = NULL,
    @CcOldCode VARCHAR(20)  = NULL,
    @CcLongName VARCHAR(100) = NULL,
    @CcProcess BIT          = NULL,
    @CcConsiderForStoreAbstract BIT = NULL,
    @CcConsumptionDtlCode VARCHAR(20) = NULL,
    @CcConsumptionCcCode  SMALLINT    = NULL
AS
    UPDATE Material.CCentre
    SET    cc_name   = @CcName,   cc_stncd  = @CcStncd,  cc_acode  = @CcAccode,
           cc_cori   = @CcCOrI,   cc_plant  = @CcPlant,  cc_lock   = @CcLock,
           cc_startdt = @CcStartdt, cc_enddt = @CcEnddt,  cc_type   = @CcType,
           cc_old_code = @CcOldCode, cc_long_name = @CcLongName,
           cc_process = @CcProcess,
           cc_consider_for_store_abstract = @CcConsiderForStoreAbstract,
           cc_consumption_dtl_code = @CcConsumptionDtlCode,
           cc_consumption_cc_code  = @CcConsumptionCcCode
    WHERE  cc_code = @CcCode;
GO

IF OBJECT_ID(N'dbo.usp_CCentre_Delete', N'P') IS NOT NULL DROP PROCEDURE dbo.usp_CCentre_Delete;
go
CREATE PROCEDURE dbo.usp_CCentre_Delete
    @Id VARCHAR(20)
AS
    DELETE FROM Material.CCentre WHERE cc_code = @Id;
GO

IF OBJECT_ID(N'dbo.usp_CCentre_Lookup', N'P') IS NOT NULL DROP PROCEDURE dbo.usp_CCentre_Lookup; 
go
CREATE PROCEDURE dbo.usp_CCentre_Lookup
AS
    SELECT cc_code AS Value, cc_name AS Label
    FROM   Material.CCentre
    ORDER  BY cc_code;
GO
