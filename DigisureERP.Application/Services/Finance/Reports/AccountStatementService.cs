using DigisureERP.Application.DTOs.Finance.Reports;
using DigisureERP.Application.Interfaces.Finance.Reports;

namespace DigisureERP.Application.Services.Finance.Reports;

public class AccountStatementService(IAccountStatementRepository repo)
{
    public Task<Finance_AccountStatementApiResponse> GetAccountStatementAsync(string accountCode, DateTime fromDate, DateTime toDate, bool onlyPosted, bool showContra)
        => repo.GetAccountStatementAsync(accountCode, fromDate, toDate, onlyPosted, showContra);

    public Task<List<Finance_AccountLookupDto>> GetAccountsListAsync(string? searchTerm = null)
        => repo.GetAccountsListAsync(searchTerm);
}
