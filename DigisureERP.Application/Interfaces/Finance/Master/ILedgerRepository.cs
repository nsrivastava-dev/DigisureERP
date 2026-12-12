using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Finance.Master;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.Interfaces.Finance.Master
{
    // == Added By Jaya on 09.07.2026
    public interface ILedgerRepository
    {
        #region Methods

        Task<IEnumerable<Ledger>> GetAllAsync();
        Task<Ledger?> GetByIdAsync(string id);
        Task<CommonResponse> AddAsync(Ledger entity);
        Task<CommonResponse> UpdateAsync(Ledger entity);
        Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id);

        // Lookup source for the "GL A/c" dropdown — see AccountLookup note.
        Task<IEnumerable<AccountLookup>> GetAccountsLookupAsync();

        #endregion
    }
}
