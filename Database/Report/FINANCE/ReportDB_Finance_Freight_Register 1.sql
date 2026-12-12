USE [DigisureERP]
GO
/****** Object:  StoredProcedure [dbo].[ReportDB_Finance_Freight_Register]    Script Date: 13/10/2026 16:28:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =====================================================================
-- Author:		<Rohit Tiwari>
-- Create date: <15.09.26>
-- Description:	<Freight Register>
-- EXEC [dbo].[ReportDB_Finance_Freight_Register] '01/09/2026',  '30/09/2026', 'P'
-- =====================================================================
CREATE OR ALTER    PROCEDURE [dbo].[ReportDB_Finance_Freight_Register2]
(
      @DateFrom		NVARCHAR(20) = NULL   
    , @DateTill		NVARCHAR(20) = NULL   
    , @VoucherType	NVARCHAR(20) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;
    SET DATEFORMAT DMY;
    SET FMTONLY OFF

    DECLARE @FromDate DATE;
    DECLARE @TillDate DATE;

    -- Convert incoming DD/MM/YYYY dates safely
    SET @FromDate =
        ISNULL(
            TRY_CONVERT(DATE, NULLIF(@DateFrom, ''), 103),
            DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)
        );

    SET @TillDate =
        ISNULL(
            TRY_CONVERT(DATE, NULLIF(@DateTill, ''), 103),
            CONVERT(DATE, GETDATE())
        );


SELECT
    Srno = ROW_NUMBER() Over(Order by gi_no) 
	,BILL_VERIFICATION_DT=gi_b_vdate 
	,GI_DATE=gi_date
	,GI_NO=Gi_no
	,CODE=gi_tr_code
	,PARTY_NAME=sp_name
	,BILL_NUMBER = gi_b_no
	,BILL_DATE=gi_b_dt
	,VOUCHER_NO=Gi_Fr_vch_Number
	,AMOUNT= gi_ex_Freight
	,CGST	= ISNULL(GI_TRP1_CGST ,0)           
	,SGST	= ISNULL(GI_TRP1_SGST ,0)           
	,IGST	= ISNULL(GI_TRP1_IGST ,0) 
	,TOTAL  = ISNULL(gi_ex_Freight,0) + ISNULL(GI_TRP1_CGST ,0) + ISNULL(GI_TRP1_SGST ,0) + ISNULL(GI_TRP1_IGST ,0)
FROM Material.GI_Master
Left Outer Join Material.Supplier on sp_code = gi_tr_code
Where gi_tr_code is not null
and gi_DATE >= @FromDate
      AND gi_DATE < DATEADD(DAY, 1, @TillDate)
Order by gi_no
END
