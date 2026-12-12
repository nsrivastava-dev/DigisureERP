using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Activities;

namespace DigisureERP.Application.Interfaces.Finance.Activities;

public interface IBankChequeRepository
{
    Task<IEnumerable<BankCheque>> GetAllAsync();
    Task<BankCheque?> GetByIdAsync(int bcBank, string bcCheque);
    Task<CommonResponse> AddAsync(BankCheque entity);
    Task<CommonResponse> UpdateAsync(int bcBank, string bcCheque, bool? bcPrinted);
    Task<CommonResponse> DeleteAsync(int bcBank, string bcCheque);
}
