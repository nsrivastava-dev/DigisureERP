using System.Data;
using Dapper;
using DigisureERP.Application.Interfaces.Material.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;
using DigisureERP.Infrastructure.Persistence;
//==============================Infrastructure@Repositories===================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.Infrastructure.Repositories.Material.Master;
public class DepartmentBudgetRepository : IDepartmentBudgetRepository
{
    private readonly DapperContext _ctx;
    public DepartmentBudgetRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync
    public async Task<IEnumerable<DepartmentBudget>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<DepartmentBudget>
        (
            "[Material].[DepartmentBudget_GetAll]"
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    #endregion

    #region GetByIdAsync
    public async Task<DepartmentBudget?> GetByIdAsync(short bDataperiod, string bDepartment, int bBudgetCode)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<DepartmentBudget>
        (
            "[Material].[DepartmentBudget_Get]"
            , new { BDataperiod = bDataperiod, BDepartment = bDepartment, BBudgetCode = bBudgetCode }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    #endregion

    #region AddAsync

    public async Task<CommonResponse> AddAsync(DepartmentBudget entity)
    {

        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
           "[Material].[DepartmentBudget_Insert]",
           entity,
           commandType: CommandType.StoredProcedure,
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
    public async Task<CommonResponse> UpdateAsync(DepartmentBudget entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
           "[Material].[DepartmentBudget_Update]",
           entity,
           commandType: CommandType.StoredProcedure,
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
    public async Task<CommonResponse> DeleteAsync(short bDataperiod, string bDepartment, int bBudgetCode)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
            "[Material].[DepartmentBudget_Delete]"
            , new { BDataperiod = bDataperiod, BDepartment = bDepartment, BBudgetCode = bBudgetCode }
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

    #region GetDetailsAsync
    
    #endregion
}