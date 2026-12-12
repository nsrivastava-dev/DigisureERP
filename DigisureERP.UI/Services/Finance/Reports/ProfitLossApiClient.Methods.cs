using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Finance.Reports;

//==============================UI@Services===================================
//== AUTHOR NAME : Raja
//== CREATE DATE : 29 Oct 2026
//============================================================================
namespace DigisureERP.UI.Services.Finance.Master;

public partial class FinanceApiClient
{
    public async Task<ProfitLossResultDto> GetProfitLossFaceAsync(
        DateTime fromDate, DateTime toDate,
        DateTime? prevFromDate = null, DateTime? prevToDate = null)
    {
        var url = $"api/finance/reports/profitloss/GetFace?fromDate={fromDate:yyyy-MM-dd}&toDate={toDate:yyyy-MM-dd}";
        if (prevFromDate.HasValue) url += $"&prevFromDate={prevFromDate.Value:yyyy-MM-dd}";
        if (prevToDate.HasValue)   url += $"&prevToDate={prevToDate.Value:yyyy-MM-dd}";
        return await _http.GetFromJsonAsync<ProfitLossResultDto>(url)
               ?? new ProfitLossResultDto { Success = false, Message = "Empty response from API." };
    }
}
