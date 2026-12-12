using Dapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces.Finance.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;
using DigisureERP.Infrastructure.Persistence;
using System.Data;
//==============================Infrastructure@Repositories===================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.Infrastructure.Repositories.Finance.Master;
public class PartyTypeRepository_Finance : IPartyTypeRepository_Finance
{
    private readonly DapperContext _ctx;
    public PartyTypeRepository_Finance(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync
    public async Task<IEnumerable<PartyType_Finance>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<PartyType_Finance>
        (
            "[Finance].[PartyType_GetAll]"
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    #endregion

    #region GetByIdAsync
    public async Task<PartyType_Finance?> GetByIdAsync(string ptCode)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<PartyType_Finance>
        (
            "[Finance].[PartyType_Get]"
            , new { ptCode = ptCode }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    #endregion

    #region AddAsync

    public async Task<CommonResponse> AddAsync(PartyType_Finance entity)
    {
        var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
        (
            "[Finance].[PartyType_Insert]"
            , entity
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );

        // The stored procedure has already committed the INSERT before this row
        // is read back — do NOT let a mapping problem here turn a completed
        // write into a reported failure. Real SQL errors are still surfaced by
        // the caller's own catch block (see PartyTypeService_Finance.CreateAsync).
        return resData ?? new CommonResponse
        {
            Success = false,
            Message = "No response returned from database.",
            Code = "500"
        };
    }

    #endregion

    #region UpdateAsync
    public async Task<CommonResponse> UpdateAsync(PartyType_Finance entity)
    {
        var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
        (
           "[Finance].[PartyType_Update]"
           , entity
           , commandType: CommandType.StoredProcedure,
           transaction: _ctx.Transaction
        );

        return resData ?? new CommonResponse
        {
            Success = false,
            Message = "No response returned from database.",
            Code = "500"
        };
    }
    #endregion

    #region DeleteAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string ptCode)
    {
        try
        {
            // 1. Check child records first
            var validationResult = (
                await _ctx.Connection.QueryAsync<CheckChildRecordsResultDto>(
                    "dbo.CheckChildRecords",
                    new
                    {
                        ParentTableName = "Finance.PARTY_TYPE",
                        PrimaryKeyValue = ptCode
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
                "[Finance].[PartyType_Delete]",
            new
            {
                ptCode = ptCode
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
                ParentTable = "Finance.PARTY_TYPE",
                PrimaryKeyColumn = "ptCode",
                PrimaryKeyValue = ptCode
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
}