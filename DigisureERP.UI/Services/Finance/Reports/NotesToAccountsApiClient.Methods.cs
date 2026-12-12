using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Finance.Reports;

//==============================UI@Services===================================
//== AUTHOR NAME : Raja
//== CREATE DATE : 29 Oct 2026
//============================================================================
namespace DigisureERP.UI.Services.Finance.Master;

public partial class FinanceApiClient
{
    public async Task<NotesToAccountsResultDto> GetNotesToAccountsAsync(
        DateTime asOnDate, DateTime? fromDate = null, DateTime? toDate = null,
        DateTime? prevAsOnDate = null, DateTime? prevFromDate = null, DateTime? prevToDate = null)
    {
        var url = $"api/finance/reports/notestoaccounts/GetReport?asOnDate={asOnDate:yyyy-MM-dd}";
        if (fromDate.HasValue)     url += $"&fromDate={fromDate.Value:yyyy-MM-dd}";
        if (toDate.HasValue)       url += $"&toDate={toDate.Value:yyyy-MM-dd}";
        if (prevAsOnDate.HasValue) url += $"&prevAsOnDate={prevAsOnDate.Value:yyyy-MM-dd}";
        if (prevFromDate.HasValue) url += $"&prevFromDate={prevFromDate.Value:yyyy-MM-dd}";
        if (prevToDate.HasValue)   url += $"&prevToDate={prevToDate.Value:yyyy-MM-dd}";
        return await _http.GetFromJsonAsync<NotesToAccountsResultDto>(url)
               ?? new NotesToAccountsResultDto { Success = false, Message = "Empty response from API." };
    }
}
