using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Gate.Master;


namespace DigisureERP.Application.Interfaces.Gate.Master
{
    public interface Gate_ISupplierRepository
    {
        Task<IEnumerable<Gate_Supplier>> GetAllAsync();
        Task<Gate_Supplier?> GetByIdAsync(string id);
        Task<CommonResponse> AddAsync(Gate_Supplier entity);
        Task<CommonResponse> UpdateAsync(Gate_Supplier entity);
        Task<CommonResponse> DeleteAsync(string id);

    }
}
