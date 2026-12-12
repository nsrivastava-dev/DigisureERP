using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;

namespace DigisureERP.Application.Interfaces.Finance.Master;

public interface ITrialGroupsRepository
{
    Task<IEnumerable<TrialGroups>> GetAllAsync();
    Task<CommonResponse> AddAsync(TrialGroups entity);
    Task<CommonResponse> UpdateAsync(TrialGroups entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string groupCode);
}
