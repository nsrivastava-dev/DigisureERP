using System.Data;
using Dapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.Interfaces.Finance.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;
using DigisureERP.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;

namespace DigisureERP.Infrastructure.Repositories.Finance.Master;


public class MainCostHeadRepository : IMainCostHeadRepository
{
    private readonly DapperContext _ctx;
    public MainCostHeadRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync

    public async Task<IEnumerable<MainCostHead>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<MainCostHead>(
            "[Finance].[MainCostHead_GetAll]",
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);
    #endregion

    #region GetByCodeAsync
    public async Task<MainCostHead?> GetByCodeAsync(string code)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<MainCostHead>(
            "[Finance].[MainCostHead_Get]",
            new { MainCostHeadCode = code },
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);

    #endregion

    #region AddAsync
    public async Task<CommonResponse> AddAsync(MainCostHead entity)
    {
        var res = new CommonResponse();
        try
        {
            var result = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[MainCostHead_Insert]",
                entity,
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);

            if (result != null)
            {
                res.Success = result.Success;
                res.Message = result.Message;
                res.Code = result.Code;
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
    public async Task<CommonResponse> UpdateAsync(MainCostHead entity)
    {
        var res = new CommonResponse();
        try
        {
            var result = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[MainCostHead_Update]",
                entity,
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);

            if (result != null)
            {
                res.Success = result.Success;
                res.Message = result.Message;
                res.Code = result.Code;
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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string code)
        => await _ctx.DeleteWithChildCheckAsync(
            "Finance.MAIN_COST_HEAD", "MainCostHeadCode", code,
            "[Finance].[MainCostHead_Delete]", new { MainCostHeadCode = code });
    #endregion
}

public class DetailCostHeadRepository : IDetailCostHeadRepository
{
    private readonly DapperContext _ctx;
    public DetailCostHeadRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync
    public async Task<IEnumerable<DetailCostHead>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<DetailCostHead>(
            "[Finance].[DetailCostHead_GetAll]",
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);

    #endregion

    #region GetByCodeAsync

    public async Task<DetailCostHead?> GetByCodeAsync(string code)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<DetailCostHead>(
            "[Finance].[DetailCostHead_Get]",
            new { DetailCostHeadCode = code },
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);

    #endregion

    #region AddAsync

    public async Task<CommonResponse> AddAsync(DetailCostHead entity)
    {
        var res = new CommonResponse();
        try
        {
            var result = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[DetailCostHead_Insert]",
                entity,
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);

            if (result != null)
            {
                res.Success = result.Success;
                res.Message = result.Message;
                res.Code = result.Code;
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
    public async Task<CommonResponse> UpdateAsync(DetailCostHead entity)
    {
        var res = new CommonResponse();
        try
        {
            var result = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[DetailCostHead_Update]",
                entity,
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);

            if (result != null)
            {
                res.Success = result.Success;
                res.Message = result.Message;
                res.Code = result.Code;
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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string code)
        => await _ctx.DeleteWithChildCheckAsync(
            "Finance.DETAIL_COST_HEAD", "DetailCostHeadCode", code,
            "[Finance].[DetailCostHead_Delete]", new { DetailCostHeadCode = code });
    #endregion
}

public class CostCentreRepository : ICostCentreRepository
{
    private readonly DapperContext _ctx;
    public CostCentreRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync
    public async Task<IEnumerable<CostCentre>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<CostCentre>(
            "[Finance].[CostCentre_GetAll]",
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);

    #endregion

    #region GetByKeyAsync

    public async Task<CostCentre?> GetByKeyAsync(string detailHead, short code)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<CostCentre>(
            "[Finance].[CostCentre_Get]",
            new { CostCentreDetailHead = detailHead, CostCentreCode = code },
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);

    #endregion

    #region AddAsync
    public async Task<CommonResponse> AddAsync(CostCentre entity)
    {
        var res = new CommonResponse();
        try
        {
            var result = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[CostCentre_Insert]",
                entity,
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);

            if (result != null)
            {
               res.Success = result.Success;
               res.Message = result.Message;
               res.Code = result.Code;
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
    public async Task<CommonResponse> UpdateAsync(CostCentre entity)
    {
        var res = new CommonResponse();
        try
        {
            var result = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[CostCentre_Update]",
                entity,
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);
          if (result != null)
          {
              res.Success = result.Success;
              res.Message = result.Message;
              res.Code = result.Code;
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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string detailHead, short code)
        => await _ctx.DeleteWithChildCheckAsync(
            "Finance.COST_CENTRE", "CC_DETAIL_HEAD|CC_CODE", $"{detailHead}|{code}",
            "[Finance].[CostCentre_Delete]",
            new { CostCentreDetailHead = detailHead, CostCentreCode = code });
    #endregion
}
internal static class ChildCheckDeleteHelper
{
    public static async Task<List<CheckChildRecordsResultDto>> DeleteWithChildCheckAsync(
        this DapperContext ctx, string parentTable, string pkColumn,
        string pkValue, string deleteSp, object deleteParams)
    {
        try
        {
            var validationResult = (await ctx.Connection.QueryAsync<CheckChildRecordsResultDto>(
                "dbo.CheckChildRecords",
                new { ParentTableName = parentTable, PrimaryKeyValue = pkValue },
                commandType: CommandType.StoredProcedure,
                transaction: ctx.Transaction)).ToList();

            if (!validationResult.Any())
                return Fail("Unable to validate child records.");

            if (validationResult.First().CanDelete != true)
                return validationResult;

            var deleteResult = await ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                deleteSp, deleteParams,
                commandType: CommandType.StoredProcedure,
                transaction: ctx.Transaction);

            return new List<CheckChildRecordsResultDto>
            {
                new()
                {
                    Success = deleteResult?.Success,
                    Message = deleteResult?.Message,
                    Code = deleteResult?.Code,
                    CanDelete = true,
                    ParentTable = parentTable,
                    PrimaryKeyColumn = pkColumn,
                    PrimaryKeyValue = pkValue
                }
            };
        }
        catch (Exception ex) { return Fail(ex.Message); }
    }

    private static List<CheckChildRecordsResultDto> Fail(string msg) => new()
    {
        new() { Success = false, Code = "999", Message = msg, CanDelete = false }
    };
}
