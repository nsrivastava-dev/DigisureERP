using System.Data;
using Dapper;
using DigisureERP.Application.DTOs.MATERIAL.Activity;
using DigisureERP.Application.Interfaces.MATERIAL.Activity;
using DigisureERP.Infrastructure.Persistence;

namespace DigisureERP.Infrastructure.Repositories.MATERIAL.Activity;

public class QuotationRepository : IQuotationRepository
{
    private readonly DapperContext _ctx;
    public QuotationRepository(DapperContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<QuotationListDto>> GetListAsync(QuotationFilterDto f)
    {
        var p = new DynamicParameters();
        p.Add("DataPeriod", f.DataPeriod, DbType.Int16);
        p.Add("SuppCode",   f.SuppCode);
        p.Add("DateFrom",   !string.IsNullOrEmpty(f.DateFrom) ? Convert.ToDateTime(f.DateFrom) : (DateTime?)null, DbType.DateTime);
        p.Add("DateTill",   !string.IsNullOrEmpty(f.DateTill) ? Convert.ToDateTime(f.DateTill) : (DateTime?)null, DbType.DateTime);
        p.Add("IndNo",      f.IndNo, DbType.Int32);
        p.Add("EnqNo",      f.EnqNo, DbType.Int32);
        return await _ctx.Connection.QueryAsync<QuotationListDto>(
            "Material.Quotation_GetList", p,
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);
    }

    public async Task<QuotationDto?> GetAsync(short dataPeriod, string suppCode, string quotNo)
    {
        var rows = (await _ctx.Connection.QueryAsync<dynamic>(
            "Material.Quotation_Get",
            new { DataPeriod = dataPeriod, SuppCode = suppCode, QuotNo = quotNo },
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction)).ToList();

        if (!rows.Any()) return null;

        var first = rows[0];
        return new QuotationDto
        {
            DataPeriod    = (short)first.DataPeriod,
            SuppCode      = first.SuppCode,
            SuppName      = first.SuppName,
            QuotNo        = first.QuotNo,
            QuotDate      = first.QuotDate,
            EnqNo         = first.EnqNo,
            EnqDataPeriod = first.EnqDataPeriod,
            Nego          = first.Nego,
            IndNo         = first.IndNo,
            IndDataPeriod = first.IndDataPeriod,
            AdditionalInf = first.AdditionalInf,
            Items = rows.Select(r => new QuotationItemDto
            {
                ItemCode         = r.ItemCode,
                ItemName         = r.ItemName,
                ItemUOM          = r.ItemUOM,
                Qty              = r.Qty,
                ARate            = r.ARate,
                Disc             = r.Disc,
                Rate             = r.Rate,
                Packing          = r.Packing,
                Forwording       = r.Forwording,
                Insurance        = r.Insurance,
                Loading          = r.Loading,
                Freight          = r.Freight,
                UnLoading        = r.UnLoading,
                Misc             = r.Misc,
                LandingRate      = r.LandingRate,
                Tot              = r.Tot,
                DeliveryPeriod   = r.DeliveryPeriod,
                TcDeliveryPeriod = r.TcDeliveryPeriod,
                ValidityPeriod   = r.ValidityPeriod,
                TcValidityPeriod = r.TcValidityPeriod,
                PaymentPeriod    = r.PaymentPeriod,
                TcPaymentPeriod  = r.TcPaymentPeriod,
                WarranteePeriod  = r.WarranteePeriod,
                TcWarranteePeriod= r.TcWarranteePeriod,
                TcPriceBasis     = r.TcPriceBasis,
                Narr             = r.Narr,
                GSTRate          = r.GSTRate
            }).ToList()
        };
    }

    public async Task<int> SaveAsync(QuotationSaveDto dto)
    {
        // Delete + re-insert strategy for single-table master-detail
        await _ctx.Connection.ExecuteAsync(
            "Material.Quotation_Delete",
            new { DataPeriod = dto.DataPeriod, SuppCode = dto.SuppCode, QuotNo = dto.QuotNo },
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);

        int inserted = 0;
        var date = string.IsNullOrEmpty(dto.QuotDate) ? (DateTime?)null : Convert.ToDateTime(dto.QuotDate);

        foreach (var item in dto.Items)
        {
            await _ctx.Connection.ExecuteAsync(@"
                INSERT INTO Material.Quotation
                    (q_dataperiod, q_supp, q_no, Q_NEGO, q_item, q_qty, q_date,
                     q_enqno, Q_Enq_Dataperiod, Q_INDNO, q_ind_Dataperiod,
                     q_AdditionalInf, q_arate, q_disc, q_rate,
                     q_Packing, q_Forwording, q_Insurance, q_Loading,
                     q_Freight, q_UnLoading, q_Misc, q_LandingRate, q_tot,
                     q_DeliveryPeriod, q_tcDeliveryPeriod,
                     q_ValidityPeriod, q_tcValidityPeriod,
                     q_PaymentPeriod, q_tcPaymentPeriod,
                     q_WarranteePeriod, q_tcWarranteePeriod,
                     q_tcPriceBasis, q_narr, q_GSTRate)
                VALUES
                    (@DataPeriod, @SuppCode, @QuotNo, @Nego, @ItemCode, @Qty, @Date,
                     @EnqNo, @EnqDataPeriod, @IndNo, @IndDataPeriod,
                     @AdditionalInf, @ARate, @Disc, @Rate,
                     @Packing, @Forwording, @Insurance, @Loading,
                     @Freight, @UnLoading, @Misc, @LandingRate, @Tot,
                     @DeliveryPeriod, @TcDeliveryPeriod,
                     @ValidityPeriod, @TcValidityPeriod,
                     @PaymentPeriod, @TcPaymentPeriod,
                     @WarranteePeriod, @TcWarranteePeriod,
                     @TcPriceBasis, @Narr, @GSTRate)",
                new
                {
                    dto.DataPeriod,
                    dto.SuppCode,
                    dto.QuotNo,
                    dto.Nego,
                    ItemCode          = item.ItemCode,
                    Qty               = item.Qty,
                    Date              = date,
                    EnqNo             = dto.EnqNo,
                    EnqDataPeriod     = dto.EnqDataPeriod,
                    IndNo             = dto.IndNo,
                    IndDataPeriod     = dto.IndDataPeriod,
                    AdditionalInf     = dto.AdditionalInf,
                    ARate             = item.ARate,
                    Disc              = item.Disc,
                    Rate              = item.Rate,
                    Packing           = item.Packing,
                    Forwording        = item.Forwording,
                    Insurance         = item.Insurance,
                    Loading           = item.Loading,
                    Freight           = item.Freight,
                    UnLoading         = item.UnLoading,
                    Misc              = item.Misc,
                    LandingRate       = item.LandingRate,
                    Tot               = item.Tot,
                    DeliveryPeriod    = item.DeliveryPeriod,
                    TcDeliveryPeriod  = item.TcDeliveryPeriod,
                    ValidityPeriod    = item.ValidityPeriod,
                    TcValidityPeriod  = item.TcValidityPeriod,
                    PaymentPeriod     = item.PaymentPeriod,
                    TcPaymentPeriod   = item.TcPaymentPeriod,
                    WarranteePeriod   = item.WarranteePeriod,
                    TcWarranteePeriod = item.TcWarranteePeriod,
                    TcPriceBasis      = item.TcPriceBasis,
                    Narr              = item.Narr,
                    GSTRate           = item.GSTRate
                },
                transaction: _ctx.Transaction);
            inserted++;
        }
        return inserted;
    }

    public async Task<int> DeleteAsync(short dataPeriod, string suppCode, string quotNo)
    {
        var result = await _ctx.Connection.QueryFirstOrDefaultAsync<int?>(
            "Material.Quotation_Delete",
            new { DataPeriod = dataPeriod, SuppCode = suppCode, QuotNo = quotNo },
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);
        return result ?? 0;
    }
}
