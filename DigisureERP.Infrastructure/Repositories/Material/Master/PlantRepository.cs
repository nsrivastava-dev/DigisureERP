using Dapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces.Material.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;
using DigisureERP.Infrastructure.Persistence;
using System.Data;
using System.Reflection.Emit;

namespace DigisureERP.Infrastructure.Repositories.Material.Master;
// == Added By Nitesh on 24.06.2026
public class PlantRepository : IPlantRepository
{
    private readonly DapperContext _ctx;
    public PlantRepository(DapperContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<Plant>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<Plant>(
               "[Material].[Plant_GetAll]", commandType: CommandType.StoredProcedure,
               transaction: _ctx.Transaction);

    public async Task<Plant?> GetByIdAsync(int id)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<Plant>(
               "[Material].[Plant_Get]", new { PlantCode = id }, commandType: CommandType.StoredProcedure,
               transaction: _ctx.Transaction);


    public async Task<CommonResponse> AddAsync(Plant entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
           "[Material].[Plant_Insert]",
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

    public async Task<CommonResponse> UpdateAsync(Plant entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
               "[Material].[Plant_Update]", entity, commandType: CommandType.StoredProcedure,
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

    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(int id)
    {
        try
        {
            // 1. Check child records first
            var validationResult = (
                await _ctx.Connection.QueryAsync<CheckChildRecordsResultDto>(
                    "dbo.CheckChildRecords",
                    new
                    {
                        ParentTableName = "Material.Plant",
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
                "[Material].[Plant_Delete]",
                new
                {
                    PlantCode = id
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
                ParentTable = "Material.Plant",
                PrimaryKeyColumn = "PlantCode",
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
        //       "[Material].[Plant_Delete]", new { PlantCode = id }, commandType: CommandType.StoredProcedure,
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
      

}