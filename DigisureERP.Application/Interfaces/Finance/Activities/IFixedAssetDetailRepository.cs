using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Activities;

namespace DigisureERP.Application.Interfaces.Finance.Activities;

// == Fixed Asset Detail (Finance / Activities)
public interface IFixedAssetDetailRepository
{
    Task<IEnumerable<FixedAssetDetail>> GetAllAsync();
    Task<FixedAssetDetail?> GetByIdAsync(int fdCode, DateTime fdDate);
    Task<CommonResponse> AddAsync(FixedAssetDetail entity);
    Task<CommonResponse> UpdateAsync(FixedAssetDetail entity);
    Task<CommonResponse> DeleteAsync(int fdCode, DateTime fdDate);
}
