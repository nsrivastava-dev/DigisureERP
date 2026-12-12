using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Finance.Reports;

//==============================UI@Services===================================
//== AUTHOR NAME : Raja
//== CREATE DATE : 29 Oct 2026
//============================================================================
namespace DigisureERP.UI.Services.Finance.Master;

public partial class FinanceApiClient
{
    public async Task<BalanceSheetResultDto> GetBalanceSheetFaceAsync(DateTime asOnDate, DateTime? prevAsOnDate = null)
    {
        var url = $"api/finance/reports/balancesheet/GetFace?asOnDate={asOnDate:yyyy-MM-dd}";
        if (prevAsOnDate.HasValue)
            url += $"&prevAsOnDate={prevAsOnDate.Value:yyyy-MM-dd}";
        return await _http.GetFromJsonAsync<BalanceSheetResultDto>(url)
               ?? new BalanceSheetResultDto { Success = false, Message = "Empty response from API." };
    }
}
