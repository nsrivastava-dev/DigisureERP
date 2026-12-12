using DigisureERP.Application.DTOs.Finance.Reports;

namespace DigisureERP.Application.Interfaces.Finance.Reports;

public interface IAccountStatementRepository
{
    Task<Finance_AccountStatementApiResponse> GetAccountStatementAsync(string accountCode, DateTime fromDate, DateTime toDate, bool onlyPosted, bool showContra);
    Task<List<Finance_AccountLookupDto>> GetAccountsListAsync(string? searchTerm = null);
}
