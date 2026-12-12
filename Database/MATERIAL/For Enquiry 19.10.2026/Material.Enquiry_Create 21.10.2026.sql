SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Nitesh Srivastava
-- Create date: 21.10.2026
-- Description:	Creates Enquiry
-- =============================================
CREATE OR ALTER PROCEDURE Material.Enquiry_Create
	-- Add the parameters for the stored procedure here
	@IndentNo			 INT,
	@IndentDataPeriod    INT,
	@Suppliers           NVARCHAR(MAX),
	@DataPeriod			 INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	DECLARE @IndentExist INT;
	DECLARE @IndentDetailExist INT;
	DECLARE @MaxEnquiryNo INT;
	DECLARE @IndentType NVARCHAR(2);
	DECLARE @EnquiryDataPeriod INT;

	SELECT @EnquiryDataPeriod = Material FROM FinancialYear 
	WHERE FinancialYearID = @DataPeriod


    -- Insert statements for procedure here
	BEGIN TRY

		SELECT @IndentExist = COUNT(*) FROM Material.Indents 
		WHERE im_dataperiod = @IndentDataPeriod
		AND im_no = @IndentNo

		SELECT @IndentType = im_ind_type FROM Material.Indents 
		WHERE im_dataperiod = @IndentDataPeriod
		AND im_no = @IndentNo

		SELECT @IndentDetailExist = COUNT(*) FROM Material.Ind_Tran 
		WHERE it_dataperiod = @IndentDataPeriod
		AND it_no = @IndentNo

		IF @IndentExist = 0 
			BEGIN
				SELECT Message = 'No Indent Found',
					   Code    = 404,
					   Success = 'False'
				RETURN;
			END
		ELSE
			BEGIN
				IF @IndentDetailExist = 0
					BEGIN
						SELECT Message = 'No Items Found for this Indent',
							   Code    = 404,
							   Success = 'False'
						RETURN;
					END

					DECLARE @SupplierList TABLE
					(
					    SupplierCode NVARCHAR(6) PRIMARY KEY
					);

					INSERT INTO @SupplierList (SupplierCode)
					SELECT DISTINCT LTRIM(RTRIM(SupplierCode))
					FROM OPENJSON(@Suppliers)
					WITH
					(
					    SupplierCode NVARCHAR(6) '$.SupplierCode'
					)
					WHERE NULLIF(LTRIM(RTRIM(SupplierCode)), '') IS NOT NULL;

					BEGIN TRANSACTION;

						SELECT @MaxEnquiryNo = ISNULL(MAX(en_no), 0)
						FROM Material.Enquiry WITH (UPDLOCK, HOLDLOCK)
						WHERE en_dataperiod = @EnquiryDataPeriod;

						;WITH NumberedSuppliers AS
						(
						    SELECT
						        SupplierCode,
						        ROW_NUMBER() OVER (ORDER BY SupplierCode) AS RowNum
						    FROM @SupplierList
						)
						INSERT INTO Material.Enquiry
						(
						    en_dataperiod,
						    en_no,
						    en_item,
						    en_qty,
						    en_supp,
						    en_date,
						    en_ind_dataperiod,
						    en_indno,
						    en_narr,
						    en_type
						)
						SELECT
						    @EnquiryDataPeriod,
						    @MaxEnquiryNo + NS.RowNum,
						    IT.it_item,
						    IT.it_qty,
						    NS.SupplierCode,
						    GETDATE(),
						    IT.it_dataperiod,
						    IT.it_no,
						    IT.it_narr,
						    @IndentType
						FROM NumberedSuppliers NS
						CROSS JOIN Material.Ind_Tran IT
						WHERE IT.it_dataperiod = @IndentDataPeriod
						  AND IT.it_no = @IndentNo;
						
						DECLARE @InsertedRows INT = @@ROWCOUNT;

						IF @InsertedRows > 0
							BEGIN
								COMMIT TRANSACTION;
						
								SELECT
								    Message = 'Enquiry created successfully',
								    Code = 200,
								    Success = 'True';
							END
						ELSE
							BEGIN
								ROLLBACK TRANSACTION;
						
								SELECT
								    Message = 'Enquiry creation failed',
								    Code = 400,
								    Success = 'False';
							END;

			END

	END TRY
	BEGIN CATCH
	 IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

		SELECT
		    Message = ERROR_MESSAGE(),
		    Code = 500,
		    Success = 'False';

	END CATCH
END
GO
