using System.Data;
using Dapper;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Activities;
using DigisureERP.Infrastructure.Persistence;

namespace DigisureERP.Infrastructure.Repositories.Finance.Activities;

// == Fixed Asset Addition (Finance / Activities)
public class FixedAssetAdditionRepository : IFixedAssetAdditionRepository
{
    private readonly DapperContext _ctx;
    public FixedAssetAdditionRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync
    public async Task<IEnumerable<FixedAssetAddition>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<FixedAssetAddition>(
               "[Finance].[FixedAssetAddition_GetAll]", commandType: CommandType.StoredProcedure,
               transaction: _ctx.Transaction);
    #endregion

    #region GetByIdAsync
    public async Task<FixedAssetAddition?> GetByIdAsync(int ftCode, DateTime ftDate)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<FixedAssetAddition>(
               "[Finance].[FixedAssetAddition_Get]",
               new { FtCode = ftCode, FtDate = ftDate },
               commandType: CommandType.StoredProcedure, transaction: _ctx.Transaction);
    #endregion

    #region AddAsync
    public async Task<CommonResponse> AddAsync(FixedAssetAddition entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[FixedAssetAddition_Insert]", entity, commandType: CommandType.StoredProcedure,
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
    public async Task<CommonResponse> UpdateAsync(FixedAssetAddition entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[FixedAssetAddition_Update]", entity, commandType: CommandType.StoredProcedure,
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
    public async Task<CommonResponse> DeleteAsync(int ftCode, DateTime ftDate)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[FixedAssetAddition_Delete]",
                new { FtCode = ftCode, FtDate = ftDate },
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
