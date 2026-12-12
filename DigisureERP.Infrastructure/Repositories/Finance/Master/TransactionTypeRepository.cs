using Dapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces.Finance.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;
using DigisureERP.Infrastructure.Persistence;        
using System.Data;
//==============================Infrastructure@Repositories===================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.Infrastructure.Repositories.Finance.Master;
public class TransactionTypeRepository_Finance : ITransactionTypeRepository_Finance
{
    private readonly DapperContext _ctx;
    public TransactionTypeRepository_Finance(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync
    public async Task<IEnumerable<TransactionType_Finance>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<TransactionType_Finance>
        (
            "[Finance].[TransactionType_GetAll]"
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    #endregion

    #region GetByIdAsync
    public async Task<TransactionType_Finance?> GetByIdAsync(int ttCode)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<TransactionType_Finance>
        (
            "[Finance].[TransactionType_Get]"
            , new { ttCode = ttCode }
            , commandType: CommandType.StoredProcedure
            , transaction: _ctx.Transaction
        );
    #endregion

    #region AddAsync

    public async Task<CommonResponse> AddAsync(TransactionType_Finance entity)
    {               
        var response = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
            (
                "[Finance].[TransactionType_Insert]"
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
    public async Task<CommonResponse> UpdateAsync(TransactionType_Finance entity)
    {
        var response = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>
            (
               "[Finance].[TransactionType_Update]"
               , entity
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
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(int ttCode)
    {
        try
        {
            // 1. Check child records first
            var validationResult = (
                await _ctx.Connection.QueryAsync<CheckChildRecordsResultDto>(
                    "dbo.CheckChildRecords",
                    new
                    {
                        ParentTableName = "Finance.TRANSACTION_TYPE",
                        PrimaryKeyValue = Convert.ToString(ttCode)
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
                "[Finance].[TransactionType_Delete]",
            new
            {
                ttCode = ttCode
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
                ParentTable = "Finance.TRANSACTION_TYPE",
                PrimaryKeyColumn = "ttCode",
                PrimaryKeyValue = Convert.ToString(ttCode)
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