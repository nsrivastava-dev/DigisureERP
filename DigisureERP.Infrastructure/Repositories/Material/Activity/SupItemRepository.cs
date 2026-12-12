using System.Data;
using Dapper;
using DigisureERP.Application.Interfaces.MATERIAL.Activity;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.MATERIAL.Activity;
using DigisureERP.Infrastructure.Persistence;        
//==============================Infrastructure@Repositories===================
//== AUTHOR NAME : Nitesh Srivastava
//== CREATE DATE : 10 Aug 2026
//============================================================================
namespace DigisureERP.Infrastructure.Repositories.MATERIAL.Activity;
public class SupItemRepository : ISupItemRepository
{
    private readonly DapperContext _ctx;
    public SupItemRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync
    public async Task<IEnumerable<SupItem>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<SupItem>
        (
            "[Material].[Material_SupItem_GetAll]"
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    #endregion

    #region GetByIdAsync
    public async Task<SupItem?> GetByIdAsync(string siSupp, string siItem)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<SupItem>
        (
            "[Material].[Material_SupItem_Get]"
            , new { SiSupp = siSupp, SiItem = siItem }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    #endregion

    #region AddAsync

    public async Task<CommonResponse> AddAsync(SupItem entity)
    {
        var response = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
            (
                "[Material].[Material_SupItem_Insert]"
                , entity
                , commandType: CommandType.StoredProcedure
                , transaction: _ctx.Transaction
            );
            if (resData != null)
            {
                response.Code = resData.Code;
                response.Success = resData.Success;
                response.Message = resData.Message;
            }
        }
        catch (Exception ex)
        {
            response.Code = "999";
            response.Success = false;
            response.Message = ex.Message;
        }
        return response;
    }                

    #endregion

    #region UpdateAsync
    public async Task<CommonResponse> UpdateAsync(SupItem entity)
    {
        var response = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
            (
               "[Material].[Material_SupItem_Update]"
               , entity
               , commandType: CommandType.StoredProcedure,
               transaction: _ctx.Transaction
            );
            if (resData != null)
            {
                response.Code = resData.Code;
                response.Success = resData.Success;
                response.Message = resData.Message;
            }
        }
        catch (Exception ex)
        {
            response.Code = "999";
            response.Success = false;
            response.Message = ex.Message;
        }
        return response;
    }
    #endregion

    #region DeleteAsync
    public async Task<CommonResponse> DeleteAsync(string siSupp, string siItem)
    {
        var response = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
            (
               "[Material].[Material_SupItem_Delete]"
                , new { SiSupp = siSupp, SiItem = siItem }
                , commandType: CommandType.StoredProcedure
                , transaction: _ctx.Transaction
            );
            if (resData != null)
            {
                response.Code = resData.Code;
                response.Success = resData.Success;
                response.Message = resData.Message;
            }
        }
        catch (Exception ex)
        {
            response.Code = "999";
            response.Success = false;
            response.Message = ex.Message;
        }
        return response;
    }
    #endregion

    
}