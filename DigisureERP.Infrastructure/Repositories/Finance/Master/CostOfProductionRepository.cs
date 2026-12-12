using Dapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces.Finance.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;
using DigisureERP.Infrastructure.Persistence;
using System.Data;

namespace DigisureERP.Infrastructure.Repositories.Finance.Master;
// == Added By Jaya on 09.07.2026
public class CostOfProductionRepository : ICostOfProductionRepository
{
    private readonly DapperContext _ctx;
    public CostOfProductionRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync
    public async Task<IEnumerable<CostOfProduction>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<CostOfProduction>(
               "[Finance].[CostOfProduction_GetAll]", commandType: CommandType.StoredProcedure,
               transaction: _ctx.Transaction);
    #endregion

    #region GetByIdAsync
    public async Task<CostOfProduction?> GetByIdAsync(short id)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<CostOfProduction>(
               "[Finance].[CostOfProduction_Get]", new { CostOfProductionCode = id }, commandType: CommandType.StoredProcedure,
               transaction: _ctx.Transaction);
    #endregion

    #region AddAsync
    public async Task<CommonResponse> AddAsync(CostOfProduction entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
           "[Finance].[CostOfProduction_Insert]",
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
        catch(Exception ex)
        {
            res.Success = false;
            res.Message = ex.Message;
            res.Code = "999";
        }
       

        return res;
    }
    #endregion

    #region UpdateAsync
    public async Task<CommonResponse> UpdateAsync(CostOfProduction entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
               "[Finance].[CostOfProduction_Update]", entity, commandType: CommandType.StoredProcedure,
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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(short id)
    {
        try
        {
            // 1. Check child records first
            var validationResult = (
                await _ctx.Connection.QueryAsync<CheckChildRecordsResultDto>(
                    "dbo.CheckChildRecords",
                    new
                    {
                        ParentTableName = "Finance.COST_OF_PRODUCTION",
                        PrimaryKeyValue = Convert.ToString(id)
                    },
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction
                )
            ).ToList();

            if (!validationResult.Any())
            {
                return new List<CheckChildRecordsResultDto>
            {
                new CheckChildRecordsResultDto
                {
                    Success = false,
                    Code = "999",
                    Message = "Unable to validate child records.",
                    CanDelete = false
                }
            };
            }

            // 2. If child records exist, return the WHOLE result set
            var validation = validationResult.First();

            if (validation.CanDelete == false)
            {
                return validationResult;
            }

            // 3. No child records -> perform actual delete
            var deleteResult = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[CostOfProduction_Delete]",
            new
            {
                CostOfProductionCode = id
            },
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction
            );

            return new List<CheckChildRecordsResultDto>
        {
            new CheckChildRecordsResultDto
            {
                Success = deleteResult?.Success,
                Message = deleteResult?.Message,
                Code = deleteResult?.Code,
                CanDelete = true,
                ParentTable = "Finance.COST_OF_PRODUCTION",
                PrimaryKeyColumn = "CostOfProductionCode",
                PrimaryKeyValue = Convert.ToString(id)
            }
        };
        }
        catch (Exception ex)
        {
            return new List<CheckChildRecordsResultDto>
        {
            new CheckChildRecordsResultDto
            {
                Success = false,
                Message = ex.Message,
                Code = "999",
                CanDelete = false
            }
        };
        }

        //var res = new CommonResponse();
        //try
        //{
        //    var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
        //       "[Finance].[CostOfProduction_Delete]", new { CostOfProductionCode = id }, commandType: CommandType.StoredProcedure,
        //       transaction: _ctx.Transaction);
        //    if (resData != null)
        //    {
        //        res.Success = resData.Success;
        //        res.Message = resData.Message;
        //        res.Code = resData.Code;
        //    }
        //}
        //catch (Exception ex)
        //{
        //    res.Success = false;
        //    res.Message = ex.Message;
        //    res.Code = "999";
        //}

        //return res;
    }
    #endregion

}
