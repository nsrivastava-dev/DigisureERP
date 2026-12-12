using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Finance.Reports;

//==============================UI@Services===================================
//== AUTHOR NAME : Raja
//== CREATE DATE : 24 Sep 2026
//============================================================================
namespace DigisureERP.UI.Services.Finance.Master;
public partial class FinanceApiClient
{
    #region GetAccountStatementAsync
    public async Task<Finance_AccountStatementApiResponse> GetAccountStatementAsync(
        string accountCode, DateTime fromDate, DateTime toDate, bool onlyPosted, bool showContra)
    {
        var url = $"api/finance/reports/accountstatement/GetData?accountCode={Uri.EscapeDataString(accountCode)}&fromDate={fromDate:yyyy-MM-dd}&toDate={toDate:yyyy-MM-dd}&onlyPosted={onlyPosted}&showContra={showContra}";
        return await _http.GetFromJsonAsync<Finance_AccountStatementApiResponse>(url)
               ?? new Finance_AccountStatementApiResponse { Success = false, Message = "Empty response from API." };
    }
    #endregion

    #region GetAccountsListAsync
    public async Task<object> GetAccountsListAsync(string? searchTerm = null)
    {
        var url = string.IsNullOrWhiteSpace(searchTerm)
            ? "api/finance/reports/accountstatement/GetAccounts"
            : $"api/finance/reports/accountstatement/GetAccounts?searchTerm={Uri.EscapeDataString(searchTerm)}";
        return await _http.GetFromJsonAsync<object>(url) ?? new { success = false, data = Array.Empty<object>() };
    }
    #endregion
}
