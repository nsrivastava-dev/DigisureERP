using System.Net.Http.Json;
using DigisureERP.Application.DTOs.MATERIAL.Activity;

namespace DigisureERP.UI.Services.Material.Master;

public partial class MaterialApiClient
{
    public async Task<List<QuotationListDto>> QuotationGetListAsync(QuotationFilterDto filter)
    {
        var res = await _http.PostAsJsonAsync("api/MATERIAL/Activity/Quotation/list", filter);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<List<QuotationListDto>>() ?? new();
    }

    public async Task<QuotationDto?> QuotationGetAsync(short dataPeriod, string suppCode, string quotNo)
    {
        return await _http.GetFromJsonAsync<QuotationDto>(
            $"api/MATERIAL/Activity/Quotation?dataPeriod={dataPeriod}&suppCode={Uri.EscapeDataString(suppCode)}&quotNo={Uri.EscapeDataString(quotNo)}");
    }

    public async Task<bool> QuotationSaveAsync(QuotationSaveDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/MATERIAL/Activity/Quotation", dto);
        res.EnsureSuccessStatusCode();
        return true;
    }

    public async Task<bool> QuotationUpdateAsync(QuotationSaveDto dto)
    {
        var res = await _http.PutAsJsonAsync("api/MATERIAL/Activity/Quotation", dto);
        res.EnsureSuccessStatusCode();
        return true;
    }

    public async Task<bool> QuotationDeleteAsync(short dataPeriod, string suppCode, string quotNo)
    {
        var res = await _http.DeleteAsync(
            $"api/MATERIAL/Activity/Quotation?dataPeriod={dataPeriod}&suppCode={Uri.EscapeDataString(suppCode)}&quotNo={Uri.EscapeDataString(quotNo)}");
        res.EnsureSuccessStatusCode();
        return true;
    }
}
