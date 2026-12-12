using System.Data;
using Dapper;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Activities;
using DigisureERP.Infrastructure.Persistence;

namespace DigisureERP.Infrastructure.Repositories.Finance.Activities;

// == Fixed Asset Detail (Finance / Activities)
public class FixedAssetDetailRepository : IFixedAssetDetailRepository
{
    private readonly DapperContext _ctx;
    public FixedAssetDetailRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync
    public async Task<IEnumerable<FixedAssetDetail>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<FixedAssetDetail>(
               "[Finance].[FixedAssetDetail_GetAll]", commandType: CommandType.StoredProcedure,
               transaction: _ctx.Transaction);
    #endregion

    #region GetByIdAsync
    public async Task<FixedAssetDetail?> GetByIdAsync(int fdCode, DateTime fdDate)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<FixedAssetDetail>(
               "[Finance].[FixedAssetDetail_Get]",
               new { FdCode = fdCode, FdDate = fdDate },
               commandType: CommandType.StoredProcedure, transaction: _ctx.Transaction);
    #endregion

    #region AddAsync
    public async Task<CommonResponse> AddAsync(FixedAssetDetail entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[FixedAssetDetail_Insert]", entity, commandType: CommandType.StoredProcedure,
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
    public async Task<CommonResponse> UpdateAsync(FixedAssetDetail entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[FixedAssetDetail_Update]", entity, commandType: CommandType.StoredProcedure,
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
    public async Task<CommonResponse> DeleteAsync(int fdCode, DateTime fdDate)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[FixedAssetDetail_Delete]",
                new { FdCode = fdCode, FdDate = fdDate },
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
