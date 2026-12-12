using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Gate.Master;


namespace DigisureERP.Application.Interfaces.Gate.Master
{
    public interface Gate_IItemRepository
    {
        Task<IEnumerable<Gate_Item>> GetAllAsync();
        Task<Gate_Item?> GetByIdAsync(string id);
        Task<CommonResponse> AddAsync(Gate_Item entity);
        Task<CommonResponse> UpdateAsync(Gate_Item entity);
        Task<CommonResponse> DeleteAsync(string id);

    }
}
