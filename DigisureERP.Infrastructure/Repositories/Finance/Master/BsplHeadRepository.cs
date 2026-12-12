using System.Data;
using Dapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces.Finance.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;
using DigisureERP.Infrastructure.Persistence;

namespace DigisureERP.Infrastructure.Repositories.Finance.Master;

// == Added By Jaya on 08.07.2026 BSPL Heads
public class BsplHeadRepository : IBsplHeadRepository
{
    private readonly DapperContext _ctx;
    public BsplHeadRepository(DapperContext ctx) => _ctx = ctx;

    #region GetAllAsync
    public async Task<IEnumerable<BsplHead>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<BsplHead>(
            "[Finance].[BsplHeads_GetAll]", 
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);

    #endregion

    #region GetByCodeAsync
    public async Task<BsplHead?> GetByCodeAsync(decimal code)
        => await _ctx.Connection.QueryFirstOrDefaultAsync<BsplHead>(
            "[Finance].[BsplHeads_Get]",
            new { BsplHeadCode = code },
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);


#endregion

    #region AddAsync
    public async Task<CommonResponse> AddAsync(BsplHead entity)
    {
        var res = new CommonResponse();
        try
        {
            var result = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[BsplHeads_Insert]",
                entity,
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);

            if (result != null)
            {
                res.Success = result.Success;
                res.Message = result.Message;
                res.Code = result.Code;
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

    #region Update Async
    public async Task<CommonResponse> UpdateAsync(BsplHead entity)
    {
        var res = new CommonResponse();
        try
        {
            var result = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[BsplHeads_Update]",
                entity,
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction);

            if (result != null)
            {
                res.Success = result.Success;
                res.Message = result.Message;
                res.Code = result.Code;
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

    #region Delete Async
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(decimal code)
    {
        try
        {
            // 1. Check child records first
            var validationResult = (
                await _ctx.Connection.QueryAsync<CheckChildRecordsResultDto>(
                    "dbo.CheckChildRecords",
                    new
                    {
                        ParentTableName = "Finance.BSPL_HEADS",
                        PrimaryKeyValue = Convert.ToString(code)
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
            // 2.1 Self-reference check (Parent Code) - Beacause not FK
            var allHeads = await GetAllAsync();
            var childHeads = allHeads.Where(x => x.BsplHeadParentCode == code).ToList();
            if (childHeads.Any())
              {
                    return new List<CheckChildRecordsResultDto>
              {
                  new CheckChildRecordsResultDto
                  {
                      Success = false,
                      Code = "407",
                      CanDelete = false,
                      Message = "ALERT : Finance.BSPL_HEADS Table Have Child Records, You Can't Delete.",
                      ParentTable = "Finance.BSPL_HEADS",
                      PrimaryKeyColumn = "BS_CODE",
                      PrimaryKeyValue = Convert.ToString(code),
                      ChildSchema = "Finance",
                      ChildTable = "BSPL_HEADS",
                      ForeignKeyName = "Parent Code (self reference)",
                      ForeignKeyColumn = "BS_PARENT_CODE",
                     RecordCount = childHeads.Count
                 }
             };
            }
            // 3. No child records -> perform actual delete
            var deleteResult = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                "[Finance].[BsplHeads_Delete]",
            new
            {
                BsplHeadCode = code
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
                ParentTable = "Finance.BSPL_HEADS",
                PrimaryKeyColumn = "BsplHeadCode",
                PrimaryKeyValue = Convert.ToString(code)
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
