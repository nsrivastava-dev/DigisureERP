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
public class TransferTypeRepository : ITransferTypeRepository
{
    private readonly DapperContext _ctx;
    public TransferTypeRepository(DapperContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<TransferType>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<TransferType>(
               "[Material].[TransferType_GetAll]", commandType: CommandType.StoredProcedure,
               transaction: _ctx.Transaction);

    public async Task<TransferType?> GetByIdAsync(string id)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<TransferType>(
               "[Material].[TransferType_Get]", new { TransferTypeCode = id }, commandType: CommandType.StoredProcedure,
               transaction: _ctx.Transaction);


    public async Task<CommonResponse> AddAsync(TransferType entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
           "[Material].[TransferType_Insert]",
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

    public async Task<CommonResponse> UpdateAsync(TransferType entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
               "[Material].[TransferType_Update]", entity, commandType: CommandType.StoredProcedure,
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
                        ParentTableName = "Material.Tran_Type",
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
                "[Material].[TransferType_Delete]",
                new
                {
                    TransferType = id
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
                ParentTable = "Material.Tran_Type",
                PrimaryKeyColumn = "TransferTypeCode",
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