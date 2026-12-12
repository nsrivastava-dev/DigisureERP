using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;     

//==============================Application@Interfaces========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 09 Jul 2026
//============================================================================
namespace DigisureERP.Application.Interfaces.Finance.Master;
public interface IAccountsRepository
{
    Task<IEnumerable<Accounts>> GetAllAsync();
    Task<Accounts?> GetByIdAsync(string id);
    Task<CommonResponse> AddAsync(Accounts entity);
    Task<CommonResponse> UpdateAsync(Accounts entity);
    Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);

    // Lookup source for the AAcGroup dropdown — see AccountGroupLookup.sql.
    Task<IEnumerable<DigisureERP.Application.DTOs.Finance.Master.Finance_AccountGroupLookupDto>> GetAccountGroupLookupAsync();

    Task<IEnumerable<DigisureERP.Application.DTOs.Finance.Master.Finance_InvalidLedgerAccountDto>> GetInvalidLedgerAccountsAsync();
    Task<DigisureERP.Application.DTOs.Finance.Master.Finance_FixInvalidLedgerResultDto> FixInvalidLedgerAccountsAsync();
}