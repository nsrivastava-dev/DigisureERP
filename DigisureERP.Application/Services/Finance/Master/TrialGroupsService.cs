using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.Interfaces.Finance.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;

namespace DigisureERP.Application.Services.Finance.Master;

public class TrialGroupsService
{
    private readonly ITrialGroupsRepository _repo;
    public TrialGroupsService(ITrialGroupsRepository repo) => _repo = repo;

    public async Task<IEnumerable<TrialGroupDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);

    public async Task<CommonResponse> CreateAsync(CreateTrialGroupDto dto)
    {
        try
        {
            var entity = new TrialGroups
            {
                GroupCode       = dto.GroupCode.Trim().ToUpper(),
                GroupName       = dto.GroupName,
                ParentGroupCode = dto.ParentGroupCode,
                IsLastLevel     = dto.IsLastLevel,
                DisplayOrder    = dto.DisplayOrder
            };
            return await _repo.AddAsync(entity);
        }
        catch (Exception ex) { return Fail(ex.Message); }
    }

    public async Task<CommonResponse> UpdateAsync(string code, UpdateTrialGroupDto dto)
    {
        try
        {
            var entity = new TrialGroups
            {
                GroupCode    = code,
                GroupName    = dto.GroupName,
                DisplayOrder = dto.DisplayOrder,
                BsplHeadCode = dto.BsplHeadCode
            };
            return await _repo.UpdateAsync(entity);
        }
        catch (Exception ex) { return Fail(ex.Message); }
    }

    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string code)
    {
        try
        {
            var resData = await _repo.DeleteAsync(code);
            if (resData != null && resData.Any())
            {
                return resData;
            }

            return new List<CheckChildRecordsResultDto>
        {
            new CheckChildRecordsResultDto
            {
                Code = "999",
                Success = false,
                Message = "No response received from repository.",
                CanDelete = false
            }
        };
        }
        catch (Exception ex)
        {
            return new List<CheckChildRecordsResultDto>
        {
            new CheckChildRecordsResultDto
            {
                Code = "999",
                Success = false,
                Message = ex.Message,
                CanDelete = false
            }
        };
        }
    }

    private static TrialGroupDto MapToDto(TrialGroups e) => new()
    {
        GroupCode       = e.GroupCode,
        GroupName       = e.GroupName,
        GroupLevel      = e.GroupLevel ?? 0,
        ParentGroupCode = e.ParentGroupCode,
        IsLastLevel     = e.IsLastLevel ?? false,
        StatementType   = e.StatementType,
        DisplayOrder    = e.DisplayOrder,
        AccountCount    = e.AccountCount,
        BsplHeadCode    = e.BsplHeadCode
    };

    private static CommonResponse Fail(string msg) => new() { Success = false, Message = msg, Code = "999" };
}
