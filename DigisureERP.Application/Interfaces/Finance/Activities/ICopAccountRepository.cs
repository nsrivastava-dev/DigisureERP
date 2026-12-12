using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Activities;

namespace DigisureERP.Application.Interfaces.Finance.Activities;

public interface ICopAccountRepository
{
    Task<IEnumerable<CopAccount>> GetAllAsync();
    Task<CopAccount?> GetByIdAsync(short caCop, string caAcCode);
    Task<CommonResponse> AddAsync(CopAccount entity);
    Task<CommonResponse> UpdateAsync(short oldCaCop, string oldCaAcCode, short newCaCop, string newCaAcCode);
    Task<CommonResponse> DeleteAsync(short caCop, string caAcCode);
}
