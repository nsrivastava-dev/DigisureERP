using Dapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces.Finance.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;
using DigisureERP.Infrastructure.Persistence;
using System.Data;

namespace DigisureERP.Infrastructure.Repositories.Finance.Master;

public class TrialGroupsRepository : ITrialGroupsRepository
{
    private readonly DapperContext _ctx;
    public TrialGroupsRepository(DapperContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<TrialGroups>> GetAllAsync()
        => await _ctx.Connection.QueryAsync<TrialGroups>(
               "[Finance].[TrialGroups_GetAll]",
               commandType: CommandType.StoredProcedure,
               transaction: _ctx.Transaction);

    public async Task<CommonResponse> AddAsync(TrialGroups entity)
        => await Exec("[Finance].[TrialGroups_Insert]", new
        {
            entity.GroupCode,
            entity.GroupName,
            entity.ParentGroupCode,
            entity.IsLastLevel,
            entity.DisplayOrder
        });

    public async Task<CommonResponse> UpdateAsync(TrialGroups entity)
        => await Exec("[Finance].[TrialGroups_Update]", new
        {
            entity.GroupCode,
            entity.GroupName,
            entity.DisplayOrder,
            entity.BsplHeadCode
        });

    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string groupCode)
    {
        try
        {
            // 1. Check child records first
            var validationResult = (
                await _ctx.Connection.QueryAsync<CheckChildRecordsResultDto>(
                    "dbo.CheckChildRecords",
                    new
                    {
                        ParentTableName = "Finance.TrialGroups",
                        PrimaryKeyValue = groupCode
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
                "[Finance].[TrialGroups_Delete]",
            new
            {
                groupCode = groupCode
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
                ParentTable = "Finance.TrialGroups",
                PrimaryKeyColumn = "groupCode",
                PrimaryKeyValue = groupCode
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

    private async Task<CommonResponse> Exec(string sp, object param)
    {
        try
        {
            var res = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                sp, param, commandType: CommandType.StoredProcedure, transaction: _ctx.Transaction);
            return res ?? new CommonResponse { Success = false, Message = "No response from database.", Code = "500" };
        }
        catch (Exception ex)
        {
            return new CommonResponse { Success = false, Message = ex.Message, Code = "999" };
        }
    }
}
