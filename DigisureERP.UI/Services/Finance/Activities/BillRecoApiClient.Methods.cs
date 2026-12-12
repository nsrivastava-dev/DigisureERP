using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.DTOs.Finance.Reports;

//==============================UI@Services@ApiClient=========================
//== AUTHOR NAME : Raja
//== CREATE DATE : 30 Sep 2026
//== Finance Bill Reconciliation API Client Methods
//============================================================================
namespace DigisureERP.UI.Services;

public partial class DigisureERPApiClient
{
    private const string BillRecoBase = "api/Finance/Activities/BillReco";

    public async Task<object> BillRecoSearchAccountsAsync(string? query)
        => await _http.GetFromJsonAsync<object>($"{BillRecoBase}/SearchAccounts?query={Uri.EscapeDataString(query ?? "")}") ?? new { success = false };

    public async Task<BillRecoDataResultDto> BillRecoGetDataAsync(
        string accountCode, DateTime? fromDate, DateTime? toDate, bool onlyBalance, string? refFilter, decimal? amountFilter)
    {
        var url = $"{BillRecoBase}/GetData?accountCode={Uri.EscapeDataString(accountCode)}&onlyBalance={onlyBalance}";
        if (fromDate.HasValue) url += $"&fromDate={fromDate.Value:yyyy-MM-dd}";
        if (toDate.HasValue) url += $"&toDate={toDate.Value:yyyy-MM-dd}";
        if (!string.IsNullOrWhiteSpace(refFilter)) url += $"&refFilter={Uri.EscapeDataString(refFilter)}";
        if (amountFilter.HasValue) url += $"&amountFilter={amountFilter}";
        return await _http.GetFromJsonAsync<BillRecoDataResultDto>(url) ?? new BillRecoDataResultDto { Success = false };
    }

    public async Task<BillRecoOperationResultDto> BillRecoTagAsync(BillRecoTagRequestDto dto)
    {
        var resp = await _http.PostAsJsonAsync($"{BillRecoBase}/Tag", dto);
        return await resp.Content.ReadFromJsonAsync<BillRecoOperationResultDto>() ?? new() { Success = false };
    }

    public async Task<BillRecoOperationResultDto> BillRecoTagOpeningAsync(BillRecoTagOpeningRequestDto dto)
    {
        var resp = await _http.PostAsJsonAsync($"{BillRecoBase}/TagOpening", dto);
        return await resp.Content.ReadFromJsonAsync<BillRecoOperationResultDto>() ?? new() { Success = false };
    }

    public async Task<BillRecoOperationResultDto> BillRecoUntagAsync(BillRecoUntagRequestDto dto)
    {
        var resp = await _http.PostAsJsonAsync($"{BillRecoBase}/Untag", dto);
        return await resp.Content.ReadFromJsonAsync<BillRecoOperationResultDto>() ?? new() { Success = false };
    }

    public async Task<BillRecoOperationResultDto> BillRecoUntagAllAsync(BillRecoUntagAllRequestDto dto)
    {
        var resp = await _http.PostAsJsonAsync($"{BillRecoBase}/UntagAll", dto);
        return await resp.Content.ReadFromJsonAsync<BillRecoOperationResultDto>() ?? new() { Success = false };
    }

    public async Task<BillRecoOperationResultDto> BillRecoAutoTagFifoAsync(BillRecoAutoTagRequestDto dto)
    {
        var resp = await _http.PostAsJsonAsync($"{BillRecoBase}/AutoTagFifo", dto);
        return await resp.Content.ReadFromJsonAsync<BillRecoOperationResultDto>() ?? new() { Success = false };
    }
}
