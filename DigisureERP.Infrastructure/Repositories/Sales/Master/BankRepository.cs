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

public class BankRepository : IBankRepository
{
    private readonly DapperContext _ctx;

    public BankRepository(DapperContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<IEnumerable<Bank>> GetAllAsync()
    {
        try
        {
            return await _ctx.Connection.QueryAsync<Bank>(
                "[Sales].[Bank_GetAll]",
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);
        }
        catch
        {
            throw;
        }
    }

    public async Task<Bank?> GetByIdAsync(int id)
    {
        try
        {
            return await _ctx.Connection.QueryFirstOrDefaultAsync<Bank>(
                "[Sales].[Bank_Get]",
                new { BankCode = id },
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);
        }
        catch
        {
            throw;
        }
    }

    public async Task<CommonResponse> AddAsync(Bank entity)
    {
        try
        {
            var result = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Sales].[Bank_Insert]",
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

    public async Task<CommonResponse> UpdateAsync(Bank entity)
    {
        try
        {
            var result = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Sales].[Bank_Update]",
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
                        ParentTableName = "Sales.Bank",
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
                "[Sales].[Bank_Delete]",
                new
                {
                    BankCode = id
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
                ParentTable = "Sales.Bank",
                PrimaryKeyColumn = "BankCode",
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
    }
}