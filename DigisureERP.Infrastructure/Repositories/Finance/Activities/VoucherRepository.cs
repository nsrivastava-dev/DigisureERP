using System.Data;
using Dapper;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Activities;
using DigisureERP.Infrastructure.Persistence;

namespace DigisureERP.Infrastructure.Repositories.Finance.Activities;

public class VoucherRepository : IVoucherRepository
{
    private readonly DapperContext _ctx;
    public VoucherRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync

    public async Task<IEnumerable<Voucher>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<Voucher>(
               "[Finance].[Voucher_GetAll]", commandType: CommandType.StoredProcedure,
               transaction: _ctx.Transaction);

    #endregion

    #region GetByIdAsync

    public async Task<Voucher?> GetByIdAsync(short dataPeriod, string type, int number)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<Voucher>(
               "[Finance].[Voucher_Get]",
               new { DataPeriod = dataPeriod, Type = type, Number = number },
               commandType: CommandType.StoredProcedure, transaction: _ctx.Transaction);

    #endregion

    #region AddAsync

    public async Task<CommonResponse> AddAsync(Voucher entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[Voucher_Insert]", entity, commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);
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
    public async Task<CommonResponse> UpdateAsync(Voucher entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[Voucher_Update]", entity, commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);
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

    public async Task<CommonResponse> DeleteAsync(short dataPeriod, string type, int number)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[Voucher_Delete]",
                new { DataPeriod = dataPeriod, Type = type, Number = number },
                commandType: CommandType.StoredProcedure, transaction: _ctx.Transaction);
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

}
public class VoucherDetailRepository : IVoucherDetailRepository
{
    private readonly DapperContext _ctx;
    public VoucherDetailRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync
    public async Task<IEnumerable<VoucherDetail>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<VoucherDetail>(
               "[Finance].[VoucherDetail_GetAll]", commandType: CommandType.StoredProcedure,
               transaction: _ctx.Transaction);

    #endregion

    #region GetByIdAsync
    public async Task<VoucherDetail?> GetByIdAsync(short dataPeriod, string type, int number, int srNo)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<VoucherDetail>(
               "[Finance].[VoucherDetail_Get]",
               new { DataPeriod = dataPeriod, Type = type, Number = number, SrNo = srNo },
               commandType: CommandType.StoredProcedure, transaction: _ctx.Transaction);


    #endregion

    #region AddAsync

    public async Task<CommonResponse> AddAsync(VoucherDetail entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[VoucherDetail_Insert]", entity, commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);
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
    public async Task<CommonResponse> UpdateAsync(VoucherDetail entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[VoucherDetail_Update]", entity, commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);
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

    public async Task<CommonResponse> DeleteAsync(short dataPeriod, string type, int number, int srNo)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[VoucherDetail_Delete]",
                new { DataPeriod = dataPeriod, Type = type, Number = number, SrNo = srNo },
                commandType: CommandType.StoredProcedure, transaction: _ctx.Transaction);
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

}
