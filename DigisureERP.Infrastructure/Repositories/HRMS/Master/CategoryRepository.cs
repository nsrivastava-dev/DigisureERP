using Dapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces.HRMS.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Master;
using DigisureERP.Infrastructure.Persistence;        
using System.Data;
//==============================Infrastructure@Repositories===================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 27 Jun 2026
//============================================================================
namespace DigisureERP.Infrastructure.Repositories.HRMS.Master;
public class CategoryRepository : ICategoryRepository
{
    private readonly DapperContext _ctx;
    public CategoryRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync
    public async Task<IEnumerable<Category>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<Category>
        (
            "[HRMS].[Category_GetAll]"
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    #endregion

    #region GetByIdAsync
    public async Task<Category?> GetByIdAsync(string CCode)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<Category>
        (
            "[HRMS].[Category_Get]"
            , new { CCode = CCode }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    #endregion

    #region AddAsync
    public async Task<CommonResponse> AddAsync(Category entity)
    {
        var response = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
            (
                "[HRMS].[Category_Insert]"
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
    public async Task<CommonResponse> UpdateAsync(Category entity)
    {
        var response = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
            (
               "[HRMS].[Category_Update]"
               , entity, commandType: CommandType.StoredProcedure,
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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string CCode)
    {
        try
        {
            // 1. Check child records first
            var validationResult = (
                await _ctx.Connection.QueryAsync<CheckChildRecordsResultDto>(
                    "dbo.CheckChildRecords",
                    new
                    {
                        ParentTableName = "HRMS.CATEGORY",
                        PrimaryKeyValue = CCode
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
                "[HRMS].[Category_Delete]",
                new
                {
                    CCode = CCode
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
                ParentTable = "HRMS.CATEGORY",
                PrimaryKeyColumn = "CCode",
                PrimaryKeyValue = CCode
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