using System.Data;
using Dapper;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Activities;
using DigisureERP.Infrastructure.Persistence;

namespace DigisureERP.Infrastructure.Repositories.Finance.Activities;

// == TDS Register Transaction (Finance / Activities)
public class TdsRegisterRepository : ITdsRegisterRepository
{
    private readonly DapperContext _ctx;
    public TdsRegisterRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync
    public async Task<IEnumerable<TdsRegister>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<TdsRegister>(
               "[Finance].[TdsRegister_GetAll]", commandType: CommandType.StoredProcedure,
               transaction: _ctx.Transaction);
    #endregion

    #region GetByIdAsync
    public async Task<TdsRegister?> GetByIdAsync(DateTime trDate, int trSrNo)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<TdsRegister>(
               "[Finance].[TdsRegister_Get]",
               new { TrDate = trDate, TrSrNo = trSrNo },
               commandType: CommandType.StoredProcedure, transaction: _ctx.Transaction);
    #endregion

    #region AddAsync
    public async Task<CommonResponse> AddAsync(TdsRegister entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[TdsRegister_Insert]", entity, commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);
            if (resData != null)
            {
                res.Code = resData.Code;
                res.Success = resData.Success;
                res.Message = resData.Message;
            }
        }
        catch (Exception ex)
        {
            res.Code = "999";
            res.Success = false;
            res.Message = ex.Message;
        }
        return res;
    }
    #endregion

    #region UpdateAsync
    public async Task<CommonResponse> UpdateAsync(TdsRegister entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[TdsRegister_Update]", entity, commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);
            if (resData != null)
            {
                res.Code = resData.Code;
                res.Success = resData.Success;
                res.Message = resData.Message;
            }
        }
        catch (Exception ex)
        {
            res.Code = "999";
            res.Success = false;
            res.Message = ex.Message;
        }
        return res;
    }
    #endregion

    #region DeleteAsync
    public async Task<CommonResponse> DeleteAsync(DateTime trDate, int trSrNo)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[TdsRegister_Delete]",
                new { TrDate = trDate, TrSrNo = trSrNo },
                commandType: CommandType.StoredProcedure, transaction: _ctx.Transaction);
            if (resData != null)
            {
                res.Code = resData.Code;
                res.Success = resData.Success;
                res.Message = resData.Message;
            }
        }
        catch (Exception ex)
        {
            res.Code = "999";
            res.Success = false;
            res.Message = ex.Message;
        }
        return res;
    }
    #endregion
}
