using DigisureERP.Application.DTOs.Finance.Reports;
using DigisureERP.Application.Interfaces.Finance.Reports;

namespace DigisureERP.Application.Services.Finance.Reports;

public class SubLedgerTrialBalanceService(ISubLedgerTrialBalanceRepository repo)
{
    public Task<Finance_SubLedgerTrialBalanceApiResponse> GetSubLedgerTrialBalanceAsync(string ledgerCode, DateTime fromDate, DateTime toDate, bool showZeroBalances)
        => repo.GetSubLedgerTrialBalanceAsync(ledgerCode, fromDate, toDate, showZeroBalances);

    public Task<List<Finance_LedgerLookupDto>> GetAvailableLedgersAsync()
        => repo.GetAvailableLedgersAsync();
}
