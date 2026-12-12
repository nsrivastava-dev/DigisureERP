USE [DigisureERP]
GO
-- ==============================================================================
-- AUTHOR      : Raja
-- CREATE DATE : 31.Oct.2026
-- DESCRIPTION : Posts a Cane Purchase Journal Voucher from Cane API import.
--               Debit  : ZE001 (Cane Purchase) for total dayvalue
--               Credit : Each society account (sap_code) for their dayvalue
--               Atomically increments Finance.VOUCHER_TYPE.VT_L_NUMBER.
-- PARAMS      : @DataPeriod  – from FinancialYear.Finance (via control settings)
--               @VoucherDate – user-selected JV date
--               @UserCode    – logged-in user initials (V_ENTRY)
--               @Narration   – voucher narration
--               @Lines       – JSON array:
--                   [{"acCode":"ZE001","amount":100.00,"qty":0},
--                    {"acCode":"SOC01","amount":60.00,"qty":1000.00},...]
--               First element MUST be the debit line (ZE001), rest are credits.
-- RETURNS     : Message, Success, Code, VoucherNumber
-- ==============================================================================
CREATE OR ALTER PROCEDURE [Finance].[CanePurchaseVoucher_Post]
(
      @DataPeriod   SMALLINT
    , @VoucherDate  DATE
    , @UserCode     NVARCHAR(3)
    , @Narration    NVARCHAR(3000)
    , @Lines        NVARCHAR(MAX)  -- JSON
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        -- Validate JSON
        IF ISJSON(@Lines) = 0
        BEGIN
            SELECT Message = 'Invalid JSON for Lines parameter.', Success = 'FALSE', Code = '400', VoucherNumber = 0;
            RETURN;
        END

        -- Parse lines from JSON
        DECLARE @parsed TABLE (SrNo INT, AcCode NVARCHAR(10), Amount NUMERIC(18,2), Qty NUMERIC(18,2), DbCr BIT);
        INSERT INTO @parsed (SrNo, AcCode, Amount, Qty, DbCr)
        SELECT
              ROW_NUMBER() OVER (ORDER BY (SELECT NULL))
            , AcCode
            , Amount
            , ISNULL(Qty, 0)
            , DbCr
        FROM OPENJSON(@Lines) WITH (
              AcCode NVARCHAR(10) '$.acCode'
            , Amount NUMERIC(18,2) '$.amount'
            , Qty    NUMERIC(18,2) '$.qty'
            , DbCr   BIT          '$.dbCr'
        );

        IF NOT EXISTS (SELECT 1 FROM @parsed)
        BEGIN
            SELECT Message = 'No line items provided.', Success = 'FALSE', Code = '400', VoucherNumber = 0;
            RETURN;
        END

        -- Validate all account codes exist
        DECLARE @BadAccount NVARCHAR(10);
        SELECT TOP 1 @BadAccount = p.AcCode
        FROM @parsed p
        WHERE NOT EXISTS (SELECT 1 FROM Finance.ACCOUNTS WHERE A_CODE = p.AcCode);

        IF @BadAccount IS NOT NULL
        BEGIN
            SELECT Message = 'Account code not found: ' + @BadAccount, Success = 'FALSE', Code = '404', VoucherNumber = 0;
            RETURN;
        END

        BEGIN TRANSACTION;

        -- Atomically get next voucher number
        DECLARE @NextNumber INT;
        UPDATE Finance.VOUCHER_TYPE WITH (UPDLOCK, ROWLOCK)
        SET VT_L_NUMBER = VT_L_NUMBER + 1
        WHERE VT_CODE = 'J';

        SELECT @NextNumber = VT_L_NUMBER FROM Finance.VOUCHER_TYPE WHERE VT_CODE = 'J';

        -- Insert voucher header
        INSERT INTO Finance.VOUCHER
            (V_DATAPERIOD, V_TYPE, V_NUMBER, V_DATE, V_TRANSACTION, V_ENTRY, V_NARRATION)
        VALUES
            (@DataPeriod, 'J', @NextNumber, @VoucherDate, 30, @UserCode, @Narration);

        -- Insert voucher detail lines
        INSERT INTO Finance.VOUCHER_DETAIL
            (VD_DATAPERIOD, VD_TYPE, VD_NUMBER, VD_SR_NO, VD_AC_CODE, VD_AMOUNT, VD_DB_CR, VD_QTY)
        SELECT
              @DataPeriod
            , 'J'
            , @NextNumber
            , SrNo
            , AcCode
            , Amount
            , DbCr
            , CASE WHEN Qty = 0 THEN NULL ELSE Qty END
        FROM @parsed;

        COMMIT TRANSACTION;

        SELECT Message = 'Cane Purchase Voucher posted successfully.', Success = 'TRUE', Code = '201', VoucherNumber = @NextNumber;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        SELECT Message = ERROR_MESSAGE(), Success = 'FALSE', Code = '500', VoucherNumber = 0;
    END CATCH
END
GO
