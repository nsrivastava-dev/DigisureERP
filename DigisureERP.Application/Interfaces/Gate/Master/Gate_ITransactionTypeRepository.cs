using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Gate.Master;


namespace DigisureERP.Application.Interfaces.Gate.Master
{
    public interface Gate_ITransactionTypeRepository
    {
        Task<IEnumerable<Gate_TransactionType>> GetAllAsync();
        Task<Gate_TransactionType?> GetByIdAsync(string id);
        Task<CommonResponse> AddAsync(Gate_TransactionType entity);
        Task<CommonResponse> UpdateAsync(Gate_TransactionType entity);
        Task<CommonResponse> DeleteAsync(string id);

    }
}
