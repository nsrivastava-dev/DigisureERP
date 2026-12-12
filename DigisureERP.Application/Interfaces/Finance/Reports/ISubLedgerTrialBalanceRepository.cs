using DigisureERP.Application.DTOs.Finance.Reports;

namespace DigisureERP.Application.Interfaces.Finance.Reports;

public interface ISubLedgerTrialBalanceRepository
{
    Task<Finance_SubLedgerTrialBalanceApiResponse> GetSubLedgerTrialBalanceAsync(string ledgerCode, DateTime fromDate, DateTime toDate, bool showZeroBalances);
    Task<List<Finance_LedgerLookupDto>> GetAvailableLedgersAsync();
}
