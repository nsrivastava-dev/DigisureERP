using System.Data;
using Dapper;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Activities;
using DigisureERP.Infrastructure.Persistence;

namespace DigisureERP.Infrastructure.Repositories.Finance.Activities;

public class CopAccountRepository : ICopAccountRepository
{
    private readonly DapperContext _ctx;
    public CopAccountRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync
    public async Task<IEnumerable<CopAccount>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<CopAccount>(
               "[Finance].[CopAccounts_GetAll]", commandType: CommandType.StoredProcedure,
               transaction: _ctx.Transaction);
    #endregion

    #region GetByIdAsync
    public async Task<CopAccount?> GetByIdAsync(short caCop, string caAcCode)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<CopAccount>(
               "[Finance].[CopAccounts_Get]",
               new { CaCop = caCop, CaAcCode = caAcCode },
               commandType: CommandType.StoredProcedure, transaction: _ctx.Transaction);
    #endregion

    #region AddAsync
    public async Task<CommonResponse> AddAsync(CopAccount entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[CopAccounts_Insert]", entity, commandType: CommandType.StoredProcedure,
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
    public async Task<CommonResponse> UpdateAsync(short oldCaCop, string oldCaAcCode, short newCaCop, string newCaAcCode)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[CopAccounts_Update]",
                new 
                { 
                    OldCaCop = oldCaCop, 
                    OldCaAcCode = oldCaAcCode,
                    NewCaCop = newCaCop,
                    NewCaAcCode = newCaAcCode 
                },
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

    #region DeleteAsync
    public async Task<CommonResponse> DeleteAsync(short caCop, string caAcCode)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[CopAccounts_Delete]",
                new {
                    CaCop = caCop, 
                    CaAcCode = caAcCode 
                },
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
