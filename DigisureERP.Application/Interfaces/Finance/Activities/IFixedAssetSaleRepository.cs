using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Activities;

namespace DigisureERP.Application.Interfaces.Finance.Activities;

// == Fixed Asset Sale (Finance / Activities)
public interface IFixedAssetSaleRepository
{
    Task<IEnumerable<FixedAssetSale>> GetAllAsync();
    Task<FixedAssetSale?> GetByIdAsync(int fsCode, DateTime fsDate);
    Task<CommonResponse> AddAsync(FixedAssetSale entity);
    Task<CommonResponse> UpdateAsync(FixedAssetSale entity);
    Task<CommonResponse> DeleteAsync(int fsCode, DateTime fsDate);
}
