using System.Data;
using Dapper;
using DigisureERP.Application.Interfaces.MATERIAL.Activity;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.MATERIAL.Activity;
using DigisureERP.Infrastructure.Persistence;        
//==============================Infrastructure@Repositories===================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 11 Aug 2026
//============================================================================
namespace DigisureERP.Infrastructure.Repositories.MATERIAL.Activity;
public class QualityRepository : IQualityRepository
{
    private readonly DapperContext _ctx;
    public QualityRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync
    public async Task<IEnumerable<Quality>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<Quality>
        (
            "[Material].[Material_Quality_GetAll]"
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    #endregion

    #region GetByIdAsync
    public async Task<Quality?> GetByIdAsync(string qcItem, int qcParam)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<Quality>
        (
            "[Material].[Material_Quality_Get]"
            , new { QcItem = qcItem, QcParam = qcParam }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    #endregion

    #region AddAsync

    public async Task<CommonResponse> AddAsync(Quality entity)
    {
        var response = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
            (
                "[Material].[Material_Quality_Insert]"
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
    public async Task<CommonResponse> UpdateAsync(Quality entity)
    {
        var response = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
            (
               "[Material].[Material_Quality_Update]"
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
    public async Task<CommonResponse> DeleteAsync(string qcItem, int qcParam)
    {
        var response = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
            (
               "[Material].[Material_Quality_Delete]"
                , new { QcItem = qcItem, QcParam = qcParam }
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