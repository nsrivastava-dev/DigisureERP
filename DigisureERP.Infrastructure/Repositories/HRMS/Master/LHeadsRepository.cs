using Dapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces.HRMS.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Master;
using DigisureERP.Infrastructure.Persistence;        
using System.Data;
//==============================Infrastructure@Repositories===================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Infrastructure.Repositories.HRMS.Master;
public class LHeadsRepository : ILHeadsRepository
{
    private readonly DapperContext _ctx;
    public LHeadsRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync
    public async Task<IEnumerable<LHeads>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<LHeads>
        (
            "[HRMS].[LHeads_GetAll]"
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    #endregion

    #region GetByIdAsync
    public async Task<LHeads?> GetByIdAsync(string lhCode)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<LHeads>
        (
            "[HRMS].[LHeads_Get]"
            , new { lhCode = lhCode }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    #endregion

    #region AddAsync
    public async Task<CommonResponse> AddAsync(LHeads entity)
    {
        var response = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
            (
            "[HRMS].[LHeads_Insert]"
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
    public async Task<CommonResponse> UpdateAsync(LHeads entity)
    {
        var response = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
            (
            "[HRMS].[LHeads_Update]"
            , entity, commandType: CommandType.StoredProcedure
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

    #region DeleteAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string lhCode)
    {
        try
        {
            // 1. Check child records first
            var validationResult = (
                await _ctx.Connection.QueryAsync<CheckChildRecordsResultDto>(
                    "dbo.CheckChildRecords",
                    new
                    {
                        ParentTableName = "HRMS.L_HEADS",
                        PrimaryKeyValue = lhCode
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
                "[HRMS].[LHeads_Delete]",
                new
                {
                    lhCode = lhCode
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
                ParentTable = "HRMS.L_HEADS",
                PrimaryKeyColumn = "lhCode",
                PrimaryKeyValue = lhCode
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
    }
    #endregion

    #region GetDetailsAsync
    
    #endregion
}