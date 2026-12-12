using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Finance.Reports;

//==============================UI@Services===================================
//== AUTHOR NAME : Raja
//== CREATE DATE : 24 Sep 2026
//============================================================================
namespace DigisureERP.UI.Services.Finance.Master;
public partial class FinanceApiClient
{
    #region GetSubLedgerTrialBalanceAsync
    public async Task<Finance_SubLedgerTrialBalanceApiResponse> GetSubLedgerTrialBalanceAsync(
        string ledgerCode, DateTime fromDate, DateTime toDate, bool showZeroBalances)
    {
        var url = $"api/finance/reports/subledger/GetData?ledgerCode={Uri.EscapeDataString(ledgerCode)}&fromDate={fromDate:yyyy-MM-dd}&toDate={toDate:yyyy-MM-dd}&showZeroBalances={showZeroBalances}";
        return await _http.GetFromJsonAsync<Finance_SubLedgerTrialBalanceApiResponse>(url)
               ?? new Finance_SubLedgerTrialBalanceApiResponse { Success = false, Message = "Empty response from API." };
    }
    #endregion

    #region GetAvailableLedgersAsync
    public async Task<object> GetAvailableLedgersAsync()
    {
        return await _http.GetFromJsonAsync<object>("api/finance/reports/subledger/GetLedgers")
               ?? new { success = false, data = Array.Empty<object>() };
    }
    #endregion
}
