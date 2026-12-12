USE [DigisureERP]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
--==============================Stored Procedure==============================
--== AUTHOR NAME : Jaya Srivastava
--== CREATE DATE : 28 Sep 2026
--============================================================================
CREATE OR ALTER PROCEDURE [Admin].[GetDataPeriods]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        d_code AS DCode,
        d_name AS DName
     FROM [Admin].[dbo].[DataPeriods]
    ORDER BY d_code;
END
GO