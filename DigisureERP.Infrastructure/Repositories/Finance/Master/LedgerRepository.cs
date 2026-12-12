using Dapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces.Finance.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;
using DigisureERP.Infrastructure.Persistence;
using System.Data;

namespace DigisureERP.Infrastructure.Repositories.Finance.Master;
// == Added By Jaya on 09.07.2026
public class LedgerRepository : ILedgerRepository
{
    private readonly DapperContext _ctx;
    public LedgerRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync
    public async Task<IEnumerable<Ledger>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<Ledger>(
               "[Finance].[Ledger_GetAll]", commandType: CommandType.StoredProcedure,
               transaction: _ctx.Transaction);
    #endregion

    #region GetByIdAsync
    public async Task<Ledger?> GetByIdAsync(string id)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<Ledger>(
               "[Finance].[Ledger_Get]", new { LedgerCode = id }, commandType: CommandType.StoredProcedure,
               transaction: _ctx.Transaction);
    #endregion

    #region AddAsync
    public async Task<CommonResponse> AddAsync(Ledger entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
           "[Finance].[Ledger_Insert]",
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
    public async Task<CommonResponse> UpdateAsync(Ledger entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
               "[Finance].[Ledger_Update]", entity, commandType: CommandType.StoredProcedure,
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
                        ParentTableName = "Finance.LEDGER",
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
                "[Finance].[Ledger_Delete]",
            new
            {
                LedgerCode = id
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
                ParentTable = "Finance.LEDGER",
                PrimaryKeyColumn = "LedgerCode",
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
    #endregion

    #region GetAccountsLookupAsync
    public async Task<IEnumerable<AccountLookup>> GetAccountsLookupAsync()
        => await _ctx.Connection.QueryAsync<AccountLookup>(
               "[Finance].[Ledger_AccountsLookup]", commandType: CommandType.StoredProcedure,
               transaction: _ctx.Transaction);
    #endregion

}
