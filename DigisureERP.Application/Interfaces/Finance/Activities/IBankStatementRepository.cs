using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Activities;

namespace DigisureERP.Application.Interfaces.Finance.Activities;

// == Bank Statement Transaction (Finance / Activities)
public interface IBankStatementRepository
{
    Task<IEnumerable<BankStatement>> GetAllAsync();
    Task<BankStatement?> GetByIdAsync(int bsBank, DateTime bsDate, int bsSrNo);
    Task<CommonResponse> AddAsync(BankStatement entity);
    Task<CommonResponse> UpdateAsync(BankStatement entity);
    Task<CommonResponse> DeleteAsync(int bsBank, DateTime bsDate, int bsSrNo);
    Task<CommonResponse> BulkImportAsync(int bsBank, DateTime fromDate, DateTime toDate, IEnumerable<BankStatementImportRowDto> rows);
}
