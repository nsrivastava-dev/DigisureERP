CREATE OR ALTER PROCEDURE Material.Quotation_Get
    @DataPeriod SMALLINT,
    @SuppCode   NVARCHAR(6),
    @QuotNo     NVARCHAR(25)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        q.q_dataperiod          AS DataPeriod,
        q.q_supp                AS SuppCode,
        sp.SP_NAME              AS SuppName,
        q.q_no                  AS QuotNo,
        q.q_date                AS QuotDate,
        q.q_enqno               AS EnqNo,
        q.Q_Enq_Dataperiod      AS EnqDataPeriod,
        q.Q_NEGO                AS Nego,
        q.Q_INDNO               AS IndNo,
        q.q_ind_Dataperiod      AS IndDataPeriod,
        q.q_AdditionalInf       AS AdditionalInf,
        q.q_item                AS ItemCode,
        itm.I_NAME              AS ItemName,
        itm.I_UOM               AS ItemUOM,
        q.q_qty                 AS Qty,
        q.q_arate               AS ARate,
        q.q_disc                AS Disc,
        q.q_rate                AS Rate,
        q.q_Packing             AS Packing,
        q.q_Forwording          AS Forwording,
        q.q_Insurance           AS Insurance,
        q.q_Loading             AS Loading,
        q.q_Freight             AS Freight,
        q.q_UnLoading           AS UnLoading,
        q.q_Misc                AS Misc,
        q.q_LandingRate         AS LandingRate,
        q.q_tot                 AS Tot,
        q.q_DeliveryPeriod      AS DeliveryPeriod,
        q.q_tcDeliveryPeriod    AS TcDeliveryPeriod,
        q.q_ValidityPeriod      AS ValidityPeriod,
        q.q_tcValidityPeriod    AS TcValidityPeriod,
        q.q_PaymentPeriod       AS PaymentPeriod,
        q.q_tcPaymentPeriod     AS TcPaymentPeriod,
        q.q_WarranteePeriod     AS WarranteePeriod,
        q.q_tcWarranteePeriod   AS TcWarranteePeriod,
        q.q_tcPriceBasis        AS TcPriceBasis,
        CAST(q.q_narr AS NVARCHAR(MAX)) AS Narr,
        q.q_GSTRate             AS GSTRate
    FROM Material.Quotation q
    JOIN Material.Supplier sp  ON sp.SP_CODE = q.q_supp
    JOIN Material.Item     itm ON itm.I_CODE = q.q_item
    WHERE q.q_dataperiod = @DataPeriod AND q.q_supp = @SuppCode AND q.q_no = @QuotNo
    ORDER BY q.q_item;
END
