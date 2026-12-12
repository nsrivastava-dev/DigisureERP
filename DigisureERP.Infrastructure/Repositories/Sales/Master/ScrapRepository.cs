using Dapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces.Sales.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Master;
using DigisureERP.Infrastructure.Persistence;        
using System.Data;
//==============================Infrastructure@Repositories===================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Infrastructure.Repositories.Sales.Master;
public class ScrapRepository : IScrapRepository
{
    private readonly DapperContext _ctx;
    public ScrapRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync
    public async Task<IEnumerable<Scrap>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<Scrap>
        (
            "[Sales].[Scrap_GetAll]"
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    #endregion

    #region GetByIdAsync
    public async Task<Scrap?> GetByIdAsync(string scCode)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<Scrap>
        (
            "[Sales].[Scrap_Get]"
            , new { scCode = scCode }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    #endregion

    #region AddAsync

    public async Task<CommonResponse> AddAsync(Scrap entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
            (
                "[Sales].[Scrap_Insert]"
                , entity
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

    #region UpdateAsync
    public async Task<CommonResponse> UpdateAsync(Scrap entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
            (
                "[Sales].[Scrap_Update]"
                , entity, commandType: CommandType.StoredProcedure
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

    #region DeleteAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string scCode)
    {
        try
        {
            // 1. Check child records first
            var validationResult = (
                await _ctx.Connection.QueryAsync<CheckChildRecordsResultDto>(
                    "dbo.CheckChildRecords",
                    new
                    {
                        ParentTableName = "Sales.SCRAP",
                        PrimaryKeyValue = scCode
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
                "[Sales].[Scrap_Delete]",
                new
                {
                    scCode = scCode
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
                ParentTable = "Sales.SCRAP",
                PrimaryKeyColumn = "scCode",
                PrimaryKeyValue = scCode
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