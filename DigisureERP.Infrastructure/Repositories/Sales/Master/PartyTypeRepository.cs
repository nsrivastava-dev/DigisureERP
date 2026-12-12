using Dapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces.Sales.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Sales.Master;
using DigisureERP.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Reflection.Emit;

namespace DigisureERP.Infrastructure.Repositories.Sales.Master;

public class PartyTypeRepository : IPartyTypeRepository
{
    private readonly DapperContext _ctx;

    public PartyTypeRepository(DapperContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<IEnumerable<PartyType>> GetAllAsync()
    {
        try
        {
            return await _ctx.Connection.QueryAsync<PartyType>(
                "[Sales].[PartyType_GetAll]",
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);
        }
        catch
        {
            throw;
        }
    }

    public async Task<PartyType?> GetByIdAsync(string id)
    {
        try
        {
            return await _ctx.Connection.QueryFirstOrDefaultAsync<PartyType>(
                "[Sales].[PartyType_Get]",
                new { PartyTypeCode = id },
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);
        }
        catch
        {
            throw;
        }
    }

    public async Task<CommonResponse> AddAsync(PartyType entity)
    {
        try
        {
            var result = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Sales].[PartyType_Insert]",
                entity,
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);

            return result ?? new CommonResponse
            {
                Success = false,
                Message = "No response returned from database.",
                Code = "500"
            };
        }
        catch (SqlException ex)
        {
            return new CommonResponse
            {
                Success = false,
                Message = ex.Message,
                Code = "DB001"
            };
        }
        catch (Exception ex)
        {
            return new CommonResponse
            {
                Success = false,
                Message = ex.Message,
                Code = "ERR001"
            };
        }
    }

    public async Task<CommonResponse> UpdateAsync(PartyType entity)
    {
        try
        {
            var result = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Sales].[PartyType_Update]",
                entity,
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);

            return result ?? new CommonResponse
            {
                Success = false,
                Message = "No response returned from database.",
                Code = "500"
            };
        }
        catch (SqlException ex)
        {
            return new CommonResponse
            {
                Success = false,
                Message = "Database error occurred.",
                Code = "DB002"
            };
        }
        catch (Exception ex)
        {
            return new CommonResponse
            {
                Success = false,
                Message = ex.Message,
                Code = "ERR002"
            };
        }
    }

    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id)
    {
        try
        {
            // 1. Check child records first
            var validationResult = (
                await _ctx.Connection.QueryAsync<CheckChildRecordsResultDto>(
                    "dbo.CheckChildRecords",
                    new
                        {
                               ParentTableName = "Sales.PARTY_TYPE",
                               PrimaryKeyValue = id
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
                "[Sales].[PartyType_Delete]",
                new
                {
                    PartyTypeCode = id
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
                ParentTable = "Sales.PARTY_TYPE",
                PrimaryKeyColumn = "PartyTypeCode",
                PrimaryKeyValue = id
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

}