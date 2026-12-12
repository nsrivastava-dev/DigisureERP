using Dapper;
using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Application.Interfaces.Sales.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Activities;
using DigisureERP.Infrastructure.Persistence;
using System.Data;
using System.Text.Json;

//==============================Infrastructure@Repositories===================
//== AUTHOR NAME : Gaurav  Shukla
//== CREATE DATE : 13 Oct 2026
//============================================================================
namespace DigisureERP.Infrastructure.Repositories.Sales.Activities;

public class SalePaymentReceiptRepository : ISalePaymentReceiptRepository
{
    private readonly DapperContext _ctx;

    public SalePaymentReceiptRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync

    public async Task<IEnumerable<SalePaymentReceiptListDto>> GetAllAsync(
        SalePaymentReceiptFilterDto filter)
    {
        var data = await _ctx.Connection.QueryAsync<SalePaymentReceiptListDto>
        (
            "[Sales].[PaymentReceipt_GetAll]"
            , new
            {
                filter.DataPeriod,
                filter.FromDate,
                filter.ToDate,
                filter.PartyFrom,
                filter.PartyTo,
                filter.NumberFrom,
                filter.NumberTo,
                filter.AdvNo
            }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );

        return data;
    }

    #endregion


    #region GetNextNumberAsync

    public async Task<int> GetNextNumberAsync(short dataPeriod)
    {
        try
        {
            
            const string sql = @"
        SELECT ISNULL(MAX(pr.PR_NUMBER), 0) + 1
        FROM   [Sales].[PAYMENT_RECEIPT] pr
        WHERE  pr.PR_DATAPERIOD =
               (
                   SELECT fy.Sales
                   FROM   dbo.FinancialYear fy
                   WHERE  fy.FinancialYearId = @DataPeriod
               );";

            var res =  await _ctx.Connection.QuerySingleAsync<int>
            (
                sql
                , new { DataPeriod = dataPeriod }
                , transaction: _ctx.Transaction
            );
            return res;
        }
        catch(Exception ex)
        {
            return 0;
        }
       
    }

    #endregion


    #region GetByIdAsync

    public async Task<SalePaymentReceipt?> GetByIdAsync(short dataPeriod, int number)
    {
        var entity = await _ctx.Connection.QueryFirstOrDefaultAsync<SalePaymentReceipt>
        (
            "[Sales].[PaymentReceipt_Get]"
            , new { DataPeriod = dataPeriod, PaymentReceiptNumber = number }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );

        if (entity == null)
            return null;

        entity.Details = (await _ctx.Connection.QueryAsync<SalePaymentReceiptDetail>
        (
            "[Sales].[PaymentReceiptDetail_Get]"
            , new { DataPeriod = dataPeriod, PaymentReceiptNumber = number }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        )).ToList();

        return entity;
    }

    #endregion
    // Required for Auto Filling BY Advice no 
    #region GetAdviceInfoAsync

    public async Task<SalePaymentReceiptAdviceInfoDto?> GetAdviceInfoAsync(int adviceNumber)
    {
        using var multi = await _ctx.Connection.QueryMultipleAsync
        (
            "[Sales].[PaymentReceipt_AdviceInfo]"
            , new { AdviceNumber = adviceNumber }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );

        // Result set 1: header
        var info = await multi.ReadFirstOrDefaultAsync<SalePaymentReceiptAdviceInfoDto>();

        if (info == null)
            return null;

        // Result set 2: grade-wise details
        info.Details = (await multi.ReadAsync<SalePaymentReceiptAdviceDetailDto>()).ToList();

        return info;
    }

    #endregion

    #region Helper

    private static string ToDetailsJson(IEnumerable<SalePaymentReceiptDetail>? details)
     => JsonSerializer.Serialize((details ?? Enumerable.Empty<SalePaymentReceiptDetail>()).Select(d => new
     {
         d.BankCode,
         d.SerialNumber,
         d.PayNumber,
         d.PayDate,
         d.Amount,
         //d.CbsNumber,
        // d.CbsDataPeriod,
         d.VoucherDataPeriod,
         d.VoucherType,
         d.VoucherNumber,
         d.VoucherSerialNumber
     }));

    private async Task<CommonResponse> RunAsync(string procName, object param)
    {
        var res = new CommonResponse();

        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
            (
                procName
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


    #region AddAsync

    public async Task<CommonResponse> AddAsync(SalePaymentReceipt entity)
        => await RunAsync
        (
            "[Sales].[PaymentReceipt_Insert]"
            , new
            {
                DataPeriod = entity.DataPeriod,
                PaymentReceiptNumber = entity.PaymentReceiptNumber,
                PaymentReceiptDate = entity.PaymentReceiptDate,
                PartyCode = entity.PartyCode,
                //entity.ProductCode,
                //entity.SaleAdviceNumber,
                //entity.SaleAdviceDataPeriod,
                //entity.PoNumber,
                //entity.PoDate,
                TotalAmount = entity.TotalAmount,
                CashAmount = entity.CashAmount,
                //entity.ExtraAmount,
                AgentAmount = entity.AgentAmount,
                TdsAmount = entity.TdsAmount,
                CloserAmount = entity.CloserAmount,
                //entity.LoanAmount,
                //entity.LoanDate,
                //entity.BankCode,
                //entity.DepositBankCode,
                //entity.DepositDate,
                DetailsJson = ToDetailsJson(entity.Details)
            }
        );

    #endregion


    #region UpdateAsync
    public async Task<CommonResponse> UpdateAsync(SalePaymentReceipt entity)
        => await RunAsync
        (
            "[Sales].[PaymentReceipt_Update]"
            , new
            {
                DataPeriod = entity.DataPeriod,
                PaymentReceiptNumber = entity.PaymentReceiptNumber,
                PaymentReceiptDate = entity.PaymentReceiptDate,
                PartyCode = entity.PartyCode,
                //entity.ProductCode,
                //entity.SaleAdviceNumber,
                //entity.SaleAdviceDataPeriod,
                //entity.PoNumber,
                //entity.PoDate,
                TotalAmount  = entity.TotalAmount,
                CashAmount = entity.CashAmount,
                //entity.ExtraAmount,
                AgentAmount = entity.AgentAmount,
                TdsAmount = entity.TdsAmount,
                CloserAmount = entity.CloserAmount,
                //entity.LoanAmount,
                //entity.LoanDate,
                //entity.BankCode,
                //entity.DepositBankCode,
                //entity.DepositDate,
                DetailsJson = ToDetailsJson(entity.Details)
            }
        );

    #endregion


    #region DeleteAsync

    public async Task<CommonResponse> DeleteAsync(short dataPeriod, int number)
        => await RunAsync
        (
            "[Sales].[PaymentReceipt_Delete]"
            , new { DataPeriod = dataPeriod, PaymentReceiptNumber = number }
        );

    #endregion

    #region CheckVoucherDetailForPaymentReceipt
    public async Task<CheckVoucherDetailForPaymentReceipt> CheckVoucherDetailForPaymentReceipt(int VoucherDataPeriod, string VoucherType, int VoucherNumber, int VoucherSerialNumber)
    {
        var res = new CheckVoucherDetailForPaymentReceipt();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CheckVoucherDetailForPaymentReceipt>
            (
                "Sales.CheckVoucherDetailForPaymentReceipt"
                , param: new
                {
                    VoucherDataPeriod = VoucherDataPeriod,
                    VoucherType = VoucherType,
                    VoucherNumber = VoucherNumber,
                    VoucherSerialNumber = VoucherSerialNumber
                }
                , commandType: CommandType.StoredProcedure
                , transaction: _ctx.Transaction
            );

            if (resData != null)
            {
                res.VoucherDetailAmount = resData.VoucherDetailAmount;
                res.DebitOrCredit = resData.DebitOrCredit;
            }
        }
        catch (Exception ex)
        {
            res.VoucherDetailAmount = null;
            res.DebitOrCredit = null;
        }

        return res;
    }
    #endregion

}
