-- ================================================
-- Template generated from Template Explorer using:
-- Create Procedure (New Menu).SQL
--
-- Use the Specify Values for Template Parameters 
-- command (Ctrl-Shift-M) to fill in the parameter 
-- values below.
--
-- This block of comments will not be included in
-- the definition of the procedure.
-- ================================================
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Gaurav Shukla>
-- Create date: <12.11.2026>
-- Description:	<Sale Advice Approval>
-- =============================================
CREATE OR ALTER PROCEDURE [Sales].[Advice_Approve]
(
    @ApprovedBy   VARCHAR(50),
    @ApprovedDate DATE,
    @ItemsJson    NVARCHAR(MAX)
)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY

        IF ISNULL(@ApprovedBy, '') = ''
        BEGIN
            SELECT Message = 'Approved By is required.', Success = 'FALSE', Code = '400';
            RETURN;
        END

        DECLARE @Items TABLE (DataPeriod SMALLINT, SaleAdviceNumber INT);

        INSERT INTO @Items (DataPeriod, SaleAdviceNumber)
        SELECT DataPeriod, SaleAdviceNumber
        FROM OPENJSON(@ItemsJson)
        WITH (
            DataPeriod       SMALLINT '$.DataPeriod',
            SaleAdviceNumber INT      '$.SaleAdviceNumber'
        );

        IF NOT EXISTS (SELECT 1 FROM @Items)
        BEGIN
            SELECT Message = 'Select at least one Sale Advice.', Success = 'FALSE', Code = '400';
            RETURN;
        END

        BEGIN TRAN;

        UPDATE SA
        SET    SA.[SA_Approved_By]   = @ApprovedBy,
               SA.[SA_Approved_Date] = @ApprovedDate
        FROM   [Sales].[SALE_ADVICE] SA
        JOIN   @Items I
               ON  I.DataPeriod       = SA.[SA_Dataperiod]
               AND I.SaleAdviceNumber = SA.[SA_NO]
        WHERE  SA.[SA_PARTY] IS NULL
          AND  ISNULL(SA.[SA_Approved_By], '') = '';   -- pehle se approved skip

        DECLARE @Cnt INT = @@ROWCOUNT;

        COMMIT TRAN;

        IF @Cnt > 0
            SELECT Message = CAST(@Cnt AS VARCHAR(10)) + ' Sale Advice approved.', Success = 'TRUE', Code = '200';
        ELSE
            SELECT Message = 'No record approved (already approved ho sakta hai).', Success = 'FALSE', Code = '404';

    END TRY

    BEGIN CATCH

        IF @@TRANCOUNT > 0 ROLLBACK TRAN;

        SELECT Message = ERROR_MESSAGE(), Success = 'FALSE', Code = '999';

    END CATCH
END
GO