using Dapper;
using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Application.Interfaces.Sales.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Activities;
using System.Text.Json;
using DigisureERP.Infrastructure.Persistence;
using System.Data;

//==============================Infrastructure@Repositories===================
//== AUTHOR NAME : GAURAV SHUKLA
//== CREATE DATE : 16 Oct 2026
//============================================================================
namespace DigisureERP.Infrastructure.Repositories.Sales.Activities;

public class SugarLoadingSlipEntryRepository : ISugarLoadingSlipEntryRepository
{
    private readonly DapperContext _ctx;

    public SugarLoadingSlipEntryRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync

    public async Task<IEnumerable<SugarLoadingSlipListItemDto>> GetAllAsync(SugarLoadingSlipListFilterDto filter)
    {
        var data = await _ctx.Connection.QueryAsync<SugarLoadingSlipListItemDto>
        (
            "[Sales].[Sugar_Loading_Slip_GetAll]"
            , new
            {
                filter.ProductCode,
                filter.DateFrom,
                filter.DateTo,
                InvoiceNumber = filter.InvoiceNumber,
                filter.PartyCode,
                filter.VehicleNo,
                filter.PageNumber,
                filter.PageSize
            }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );

        return data;
    }

    #endregion

    #region GetNextNumberAsync

    // VB6 SetCommonNewInvoiceNumber: Sales.CONTROL.Cn_Last_SugarSale_Invoice + 1 (SP ke andar)
    public async Task<long> GetNextNumberAsync(int productCode, short dataPeriod)
    {
        return await _ctx.Connection.QuerySingleAsync<long>
        (
            "[Sales].[Sugar_Loading_Slip_GetNextNumber]"
            , new { ProductCode = productCode, DataPeriod = dataPeriod }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    }

    #endregion

    #region GetByIdAsync

    public async Task<SugarLoadingSlipEntry?> GetByIdAsync(int productCode, long id)
    {
        var entity = await _ctx.Connection.QueryFirstOrDefaultAsync<SugarLoadingSlipEntry>
        (
            "[Sales].[Sugar_Loading_Slip_Get]"
            , new { ProductCode = productCode, InvoiceNumber = id }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );

        if (entity == null)
            return null;

        entity.Grades = (await _ctx.Connection.QueryAsync<SugarLoadingSlipGrade>
        (
            "[Sales].[Sugar_Loading_Slip_Grade_Get]"
            , new { ProductCode = productCode, InvoiceNumber = id, DataPeriod = entity.DataPeriod }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        )).ToList();

        entity.Duties = (await _ctx.Connection.QueryAsync<SugarLoadingSlipDuty>
        (
            "[Sales].[Sugar_Loading_Slip_Duty_Get]"
            , new { ProductCode = productCode, InvoiceNumber = id, DataPeriod = entity.DataPeriod }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        )).ToList();

        return entity;
    }

    #endregion

    #region Helper

    // SP ke OPENJSON paths (PascalCase) se match karta hai.
    // SrNo nahi bhejna: SP array position se IG_SR_NO banata hai.
    private static string ToGradesJson(IEnumerable<SugarLoadingSlipGrade>? grades)
        => JsonSerializer.Serialize((grades ?? Enumerable.Empty<SugarLoadingSlipGrade>()).Select(g => new
        {
            g.GradeCode,
            g.StockCode,
            g.Units,
            g.Quantity,
            g.Rate,
            g.Season,
            g.Brix,
            g.Pol
        }));

    private static string ToDutiesJson(IEnumerable<SugarLoadingSlipDuty>? duties)
        => JsonSerializer.Serialize((duties ?? Enumerable.Empty<SugarLoadingSlipDuty>()).Select(d => new
        {
            d.DutyCode,
            d.Amount
        }));

    // Insert / Update dono ke common header params (display names nahi bhejte)
    private static DynamicParameters HeaderParams(SugarLoadingSlipEntry e)
    {
        var p = new DynamicParameters();

        p.Add("ProductCode", e.ProductCode);
        p.Add("InvoiceNumber", e.InvoiceNumber);
        p.Add("InvoiceDate", e.InvoiceDate);

        p.Add("PaymentReceiptNo", e.PaymentReceiptNo);
        p.Add("PaymentReceiptDataPeriod", e.PaymentReceiptDataPeriod);

        p.Add("DoNumber", e.DoNumber);
        p.Add("DoDate", e.DoDate);
        p.Add("SaleOrderNo", e.SaleOrderNo);
        p.Add("RoNumber", e.RoNumber);

        p.Add("PartyCode", e.PartyCode);
        p.Add("AgentCode", e.AgentCode);
        p.Add("ConsigneePartyCode", e.ConsigneePartyCode);
        p.Add("OrganisationPartyCode", e.OrganisationPartyCode);
        p.Add("TransporterCode", e.TransporterCode);

        p.Add("SaleType", e.SaleType);
        p.Add("TaxType", e.TaxType);
        p.Add("IsDutyFree", e.IsDutyFree);
        p.Add("IsRoad", e.IsRoad);
        p.Add("IsDelivered", e.IsDelivered);

        p.Add("VehicleNo", e.VehicleNo);
        p.Add("Gross", e.Gross);
        p.Add("Tare", e.Tare);
        p.Add("CounterFrom", e.CounterFrom);
        p.Add("CounterTo", e.CounterTo);
        p.Add("PerTankWeight", e.PerTankWeight);
        p.Add("NikashiTime", e.NikashiTime);
        p.Add("PariwahanTime", e.PariwahanTime);
        p.Add("PariwahanMarg", e.PariwahanMarg);

        p.Add("Destination", e.Destination);
        p.Add("Distance", e.Distance);
        p.Add("TransporterAmount", e.TransporterAmount);

        p.Add("Amount", e.Amount);
        p.Add("TotalAmount", e.TotalAmount);
        p.Add("TcsApplicableValue", e.TcsApplicableValue);
        p.Add("TcsValue", e.TcsValue);
        p.Add("PenaltyChangeReason", e.PenaltyChangeReason);

        p.Add("GradesJson", ToGradesJson(e.Grades));
        p.Add("DutiesJson", ToDutiesJson(e.Duties));

        return p;
    }

    #endregion

    #region AddAsync

    public async Task<CommonResponse> AddAsync(SugarLoadingSlipEntry entity)
    {
        var res = new CommonResponse();

        try
        {
            // DataPeriod yahan NAHI bhejna (SP khud 501 leta hai)
            // InvoiceNumber SP lock ke andar dobara generate karke Cn_Last_SugarSale_Invoice update karega
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
            (
                "[Sales].[Sugar_Loading_Slip_Insert]"
                , HeaderParams(entity)
                , commandType: CommandType.StoredProcedure
                , transaction: _ctx.Transaction
            );

            if (resData != null)
            {
                res.Success = resData.Success;
                res.Message = resData.Message;
                res.Code = resData.Code;
            }
        }
        catch (Exception ex)
        {
            res.Success = false;
            res.Message = ex.Message;
            res.Code = "999";
        }

        return res;
    }

    #endregion

    #region UpdateAsync

    public async Task<CommonResponse> UpdateAsync(SugarLoadingSlipEntry entity)
    {
        var res = new CommonResponse();

        try
        {
            var param = HeaderParams(entity);
            param.Add("DataPeriod", entity.DataPeriod);   // GetById se aaya (501), SP ka param hai

            // Sugar_Loading_Slip_Update grades + duties dono sambhalta hai
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
            (
                "[Sales].[Sugar_Loading_Slip_Update]"
                , param
                , commandType: CommandType.StoredProcedure
                , transaction: _ctx.Transaction
            );

            if (resData != null)
            {
                res.Success = resData.Success;
                res.Message = resData.Message;
                res.Code = resData.Code;
            }
        }
        catch (Exception ex)
        {
            res.Success = false;
            res.Message = ex.Message;
            res.Code = "999";
        }

        return res;
    }

    #endregion

    #region DeleteAsync

    public async Task<CommonResponse> DeleteAsync(int productCode, long id)
    {
        var res = new CommonResponse();

        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
            (
                "[Sales].[Sugar_Loading_Slip_Delete]"
                , new { ProductCode = productCode, InvoiceNumber = id }
                , commandType: CommandType.StoredProcedure
                , transaction: _ctx.Transaction
            );

            if (resData != null)
            {
                res.Success = resData.Success;
                res.Message = resData.Message;
                res.Code = resData.Code;
            }
        }
        catch (Exception ex)
        {
            res.Success = false;
            res.Message = ex.Message;
            res.Code = "999";
        }

        return res;
    }

    #endregion

    #region GetPaymentReceiptLookupAsync

    // SP 2 result sets deta hai: (1) header (Payment_Receipt + Party + Sale_Advice), (2) SA_QUOTA grades
    public async Task<SugarLoadingSlipPaymentReceiptLookupDto?> GetPaymentReceiptLookupAsync(
        int productCode, long paymentReceiptNo, int paymentReceiptDataPeriod)
    {
        using var multi = await _ctx.Connection.QueryMultipleAsync
        (
            "[Sales].[Sugar_Loading_Slip_PaymentReceipt_Lookup]"
            , new
            {
                ProductCode = productCode,
                PaymentReceiptNo = paymentReceiptNo,
                PaymentReceiptDataPeriod = paymentReceiptDataPeriod
            }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );

        var header = await multi.ReadFirstOrDefaultAsync<SugarLoadingSlipPaymentReceiptLookupDto>();

        if (header == null)
            return null;

        header.Grades = (await multi.ReadAsync<SugarLoadingSlipAdviceGradeDto>()).ToList();

        return header;
    }

    #endregion

    #region GetDealLookupAsync

    // VB6 txtFields(43) validate: Sale_Advice se party, agent, DO no, DO date
    public async Task<SugarLoadingSlipDealLookupDto?> GetDealLookupAsync(long dealNo, short dataPeriod)
    {
        return await _ctx.Connection.QueryFirstOrDefaultAsync<SugarLoadingSlipDealLookupDto>
        (
            "[Sales].[Sugar_Loading_Slip_Deal_Lookup]"
            , new { DealNo = dealNo, DataPeriod = dataPeriod }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    }

    #endregion

    #region GetDutyMasterAsync

    // VB6 LoadDuties: Product_Codes + Duties (product / sale type / tax type)
    public async Task<IEnumerable<SugarLoadingSlipDutyMasterDto>> GetDutyMasterAsync(
        int productCode, int saleType, int taxType)
    {
        return await _ctx.Connection.QueryAsync<SugarLoadingSlipDutyMasterDto>
        (
            "[Sales].[Sugar_Loading_Slip_Duty_Master_Get]"
            , new { ProductCode = productCode, SaleType = saleType, TaxType = taxType }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    }

    #endregion

    #region GetPartiesAsync

    // Party / Agent / Ship To / Organisation / Transporter sab ke liye (VB6 gFindParty, koi type filter nahi)
    public async Task<IEnumerable<SugarLoadingSlipLookupDto>> GetPartiesAsync()
    {
        return await _ctx.Connection.QueryAsync<SugarLoadingSlipLookupDto>
        (
            "[Sales].[Sugar_Loading_Slip_Party_Lookup]"
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    }

    #endregion

    #region GetStocksAsync

    // VB6 stock help: Stock.St_product + Stock.St_grade
    public async Task<IEnumerable<SugarLoadingSlipLookupDto>> GetStocksAsync(int productCode, int? gradeCode)
    {
        return await _ctx.Connection.QueryAsync<SugarLoadingSlipLookupDto>
        (
            "[Sales].[Sugar_Loading_Slip_Stock_Lookup]"
            , new { ProductCode = productCode, GradeCode = gradeCode }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    }

    #endregion
}
