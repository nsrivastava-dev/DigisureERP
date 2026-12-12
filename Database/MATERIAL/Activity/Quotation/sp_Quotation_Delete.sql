CREATE OR ALTER PROCEDURE Material.Quotation_Delete
    @DataPeriod SMALLINT,
    @SuppCode   NVARCHAR(6),
    @QuotNo     NVARCHAR(25)
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Material.Quotation
    WHERE q_dataperiod = @DataPeriod AND q_supp = @SuppCode AND q_no = @QuotNo;
    SELECT AffectedRows = @@ROWCOUNT;
END
