using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Activities;

namespace DigisureERP.Application.Interfaces.Finance.Activities;

// == Fixed Asset Addition (Finance / Activities)
public interface IFixedAssetAdditionRepository
{
    Task<IEnumerable<FixedAssetAddition>> GetAllAsync();
    Task<FixedAssetAddition?> GetByIdAsync(int ftCode, DateTime ftDate);
    Task<CommonResponse> AddAsync(FixedAssetAddition entity);
    Task<CommonResponse> UpdateAsync(FixedAssetAddition entity);
    Task<CommonResponse> DeleteAsync(int ftCode, DateTime ftDate);
}
