
-- ================================================
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Gaurav Shukla>
-- Create date: <12.11.2026>
-- Description:	<Description,,>
-- =============================================

CREATE OR ALTER PROCEDURE [Sales].[AdviceApproval_GetAll]
(
    @DataPeriod SMALLINT = 501
)
AS
BEGIN
    SET NOCOUNT ON;
    SET FMTONLY OFF;
    SET DATEFORMAT DMY;

    BEGIN TRY

        SELECT
              SA.[SA_Dataperiod]     AS [DataPeriod]
            , SA.[SA_NO]             AS [SaleAdviceNumber]
            , SA.[SA_AGENT]          AS [AgentCode]
            , SA.[SA_DT_FR]          AS [ValidFromDate]
            , SA.[SA_DT_TL]          AS [ValidTillDate]
            , SA.[SA_TOTAL_QTY]      AS [TotalQuantity]
            , SA.[SA_Reference_No]   AS [ReferenceNumber]
            , SA.[SA_Approved_By]    AS [ApprovedBy]
            , SA.[SA_Approved_Date]  AS [ApprovedDate]
        FROM [Sales].[SALE_ADVICE] SA
        WHERE SA.[SA_Dataperiod] = @DataPeriod
          AND SA.[SA_PARTY] IS NULL          -- sirf Sale Advice, Order nahi
        ORDER BY SA.[SA_NO] DESC;

    END TRY

    BEGIN CATCH

        SELECT Message = ERROR_MESSAGE()
             , Success = 'FALSE'
             , Code    = '403';

    END CATCH
END
GO