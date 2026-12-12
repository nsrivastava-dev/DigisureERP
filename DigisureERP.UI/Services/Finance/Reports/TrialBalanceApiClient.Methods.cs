using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Finance.Reports;

//==============================UI@Services===================================
//== AUTHOR NAME : Raja
//== CREATE DATE : 24 Sep 2026
//============================================================================
namespace DigisureERP.UI.Services.Finance.Master;
public partial class FinanceApiClient
{
    #region GetTrialBalanceAsync
    public async Task<Finance_TrialBalanceApiResponse> GetTrialBalanceAsync(DateTime fromDate, DateTime toDate, bool showZeroBalances)
    {
        var url = $"api/finance/reports/trialbalance/GetData?fromDate={fromDate:yyyy-MM-dd}&toDate={toDate:yyyy-MM-dd}&showZeroBalances={showZeroBalances}";
        return await _http.GetFromJsonAsync<Finance_TrialBalanceApiResponse>(url) ?? new Finance_TrialBalanceApiResponse { Success = false, Message = "Empty response from API." };
    }
    #endregion

    #region GetTrialGroupLeafGroupsAsync
    public async Task<object> GetTrialGroupLeafGroupsAsync()
    {
        return await _http.GetFromJsonAsync<object>("api/finance/reports/trialbalance/GetLeafGroups") ?? new { success = false, data = Array.Empty<object>() };
    }
    #endregion

    #region GetAccountMappingListAsync
    public async Task<object> GetAccountMappingListAsync(DateTime fromDate, DateTime toDate, bool unassignedOnly)
    {
        var url = $"api/finance/reports/trialbalance/GetAccounts?fromDate={fromDate:yyyy-MM-dd}&toDate={toDate:yyyy-MM-dd}&unassignedOnly={unassignedOnly}";
        return await _http.GetFromJsonAsync<object>(url) ?? new { success = false, data = Array.Empty<object>() };
    }
    #endregion

    #region AssignTrialGroupAsync
    public async Task<Finance_AssignGroupResponse> AssignTrialGroupAsync(Finance_AssignGroupRequest request)
    {
        var res = await _http.PostAsJsonAsync("api/finance/reports/trialbalance/AssignGroup", request);
        if (!res.IsSuccessStatusCode)
        {
            var err = await res.Content.ReadAsStringAsync();
            throw new HttpRequestException($"AssignGroup failed ({(int)res.StatusCode}): {err}");
        }
        return await res.Content.ReadFromJsonAsync<Finance_AssignGroupResponse>()
               ?? new Finance_AssignGroupResponse { Success = false, Message = "Empty response from API." };
    }
    #endregion
}
