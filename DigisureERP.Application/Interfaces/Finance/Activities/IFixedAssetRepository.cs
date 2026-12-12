using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Activities;

namespace DigisureERP.Application.Interfaces.Finance.Activities;

// == Fixed Assets (Finance / Activities)
public interface IFixedAssetRepository
{
    Task<IEnumerable<FixedAsset>> GetAllAsync();
    Task<FixedAsset?> GetByIdAsync(int faCode);
    Task<CommonResponse> AddAsync(FixedAsset entity);
    Task<CommonResponse> UpdateAsync(FixedAsset entity);
    Task<CommonResponse> DeleteAsync(int faCode);
}
