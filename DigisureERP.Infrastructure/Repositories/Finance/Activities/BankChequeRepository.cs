using System.Data;
using Dapper;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Activities;
using DigisureERP.Infrastructure.Persistence;

namespace DigisureERP.Infrastructure.Repositories.Finance.Activities;

public class BankChequeRepository : IBankChequeRepository
{
    private readonly DapperContext _ctx;
    public BankChequeRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync
    public async Task<IEnumerable<BankCheque>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<BankCheque>(
               "[Finance].[BankCheque_GetAll]", commandType: CommandType.StoredProcedure,
               transaction: _ctx.Transaction);
    #endregion

    #region GetByIdAsync
    public async Task<BankCheque?> GetByIdAsync(int bcBank, string bcCheque)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<BankCheque>(
               "[Finance].[BankCheque_Get]",
               new
               { 
                   BcBank = bcBank,
                   BcCheque = bcCheque
               },
               commandType: CommandType.StoredProcedure, transaction: _ctx.Transaction);
    #endregion

    #region AddAsync
    public async Task<CommonResponse> AddAsync(BankCheque entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[BankCheque_Insert]", entity, commandType: CommandType.StoredProcedure,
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
    public async Task<CommonResponse> UpdateAsync(int bcBank, string bcCheque, bool? bcPrinted)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[BankCheque_Update]",
                new 
                { 
                    BcBank = bcBank, 
                    BcCheque = bcCheque,
                    BcPrinted = bcPrinted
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
    public async Task<CommonResponse> DeleteAsync(int bcBank, string bcCheque)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[BankCheque_Delete]",
                new 
                {
                    BcBank = bcBank, 
                    BcCheque = bcCheque 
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
