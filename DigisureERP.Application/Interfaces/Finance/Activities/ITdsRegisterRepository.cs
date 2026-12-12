using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Activities;

namespace DigisureERP.Application.Interfaces.Finance.Activities;

// == TDS Register Transaction (Finance / Activities)
public interface ITdsRegisterRepository
{
    Task<IEnumerable<TdsRegister>> GetAllAsync();
    Task<TdsRegister?> GetByIdAsync(DateTime trDate, int trSrNo);
    Task<CommonResponse> AddAsync(TdsRegister entity);
    Task<CommonResponse> UpdateAsync(TdsRegister entity);
    Task<CommonResponse> DeleteAsync(DateTime trDate, int trSrNo);
}
