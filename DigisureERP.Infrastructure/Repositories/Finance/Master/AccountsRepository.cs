using System.Data;
using Dapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces.Finance.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;
using DigisureERP.Infrastructure.Persistence;
//==============================Infrastructure@Repositories===================
//== AUTHOR NAME :Jaya Srivastava
//== CREATE DATE : 09 Jul 2026
//============================================================================
namespace DigisureERP.Infrastructure.Repositories.Finance.Master;
public class AccountsRepository : IAccountsRepository
{
    private readonly DapperContext _ctx;
    public AccountsRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync
    public async Task<IEnumerable<Accounts>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<Accounts>
        (
            "[Finance].[Accounts_GetAll]"
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    #endregion

    #region GetAccountGroupLookupAsync
    public async Task<IEnumerable<DigisureERP.Application.DTOs.Finance.Master.Finance_AccountGroupLookupDto>> GetAccountGroupLookupAsync()
        => await _ctx.Connection.QueryAsync<DigisureERP.Application.DTOs.Finance.Master.Finance_AccountGroupLookupDto>
        (
            "[dbo].[AccountGroupLookup]"
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    #endregion

    #region GetByIdAsync
    public async Task<Accounts?> GetByIdAsync(string aCode)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<Accounts>
        (
            "[Finance].[Accounts_Get]"
            , new { aCode = aCode }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    #endregion

    #region AddAsync
    public async Task<CommonResponse> AddAsync(Accounts entity)
    {
        var response = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
            (
                "[Finance].[Accounts_Insert]"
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
    public async Task<CommonResponse> UpdateAsync(Accounts entity)
    {
        var response = new CommonResponse();
        try
        {
            // NOTE: entity.AName still carries the EXISTING name (fetched
            // from the DB before this update, never cleared) — Dapper would
            // otherwise auto-generate an @AName parameter from that value
            // and send it regardless. Finance_Accounts_Update hard-rejects
            // any call where @AName is supplied ("ACCOUNTS NAME UPDATION NOT
            // ALLOWED"), so it must be explicitly nulled out here, not just
            // left un-reassigned in the Service layer.
            var parameters = new DynamicParameters(entity);
            parameters.Add("AName", null);

            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
            (
               "[Finance].[Accounts_Update]"
               , parameters
               , commandType: CommandType.StoredProcedure,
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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string aCode)
    {
        try
        {
            // 1. Check child records first
            var validationResult = (
                await _ctx.Connection.QueryAsync<CheckChildRecordsResultDto>(
                    "dbo.CheckChildRecords",
                    new
                    {
                        ParentTableName = "Finance.ACCOUNTS",
                        PrimaryKeyValue = aCode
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
                "[Finance].[Accounts_Delete]",
            new
            {
                aCode = aCode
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
                ParentTable = "Finance.ACCOUNTS",
                PrimaryKeyColumn = "aCode",
                PrimaryKeyValue = aCode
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

    #region GetInvalidLedgerAccountsAsync
    public async Task<IEnumerable<DigisureERP.Application.DTOs.Finance.Master.Finance_InvalidLedgerAccountDto>> GetInvalidLedgerAccountsAsync()
        => await _ctx.Connection.QueryAsync<DigisureERP.Application.DTOs.Finance.Master.Finance_InvalidLedgerAccountDto>
        (
            "[Finance].[Accounts_GetInvalidLedger]"
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    #endregion

    #region FixInvalidLedgerAccountsAsync
    public async Task<DigisureERP.Application.DTOs.Finance.Master.Finance_FixInvalidLedgerResultDto> FixInvalidLedgerAccountsAsync()
        => await _ctx.Connection.QueryFirstOrDefaultAsync<DigisureERP.Application.DTOs.Finance.Master.Finance_FixInvalidLedgerResultDto>
        (
            "[Finance].[Accounts_FixInvalidLedger]"
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        ) ?? new DigisureERP.Application.DTOs.Finance.Master.Finance_FixInvalidLedgerResultDto
        {
            Success = false,
            AffectedRows = 0,
            Message = "No response from stored procedure."
        };
    #endregion
}