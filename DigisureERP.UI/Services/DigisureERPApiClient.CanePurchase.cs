using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Finance.Activities;

namespace DigisureERP.UI.Services;

public partial class DigisureERPApiClient
{
    public async Task<CanePurchaseFetchResultDto?> CanePurchaseFetchAsync(CanePurchaseFetchRequestDto dto)
    {
        var r = await _http.PostAsJsonAsync("api/Finance/Activities/CanePurchaseImport/Fetch", dto);
        if (!r.IsSuccessStatusCode) throw await ApiException(r);
        return await r.Content.ReadFromJsonAsync<CanePurchaseFetchResultDto>();
    }

    public async Task<CanePurchasePostResultDto?> CanePurchasePostAsync(CanePurchasePostRequestDto dto)
    {
        var r = await _http.PostAsJsonAsync("api/Finance/Activities/CanePurchaseImport/Post", dto);
        if (!r.IsSuccessStatusCode)
        {
            // Return the error DTO (BadRequest body) instead of throwing
            return await r.Content.ReadFromJsonAsync<CanePurchasePostResultDto>();
        }
        return await r.Content.ReadFromJsonAsync<CanePurchasePostResultDto>();
    }

    // ── Society Commission ────────────────────────────────────────────────
    public async Task<CaneSocietyCommissionFetchResultDto?> CaneSocComFetchAsync(CaneSocietyCommissionFetchRequestDto dto)
    {
        var r = await _http.PostAsJsonAsync("api/Finance/Activities/CaneSocietyCommission/Fetch", dto);
        if (!r.IsSuccessStatusCode) throw await ApiException(r);
        return await r.Content.ReadFromJsonAsync<CaneSocietyCommissionFetchResultDto>();
    }

    public async Task<CanePurchasePostResultDto?> CaneSocComPostAsync(CaneSocietyCommissionPostRequestDto dto)
    {
        var r = await _http.PostAsJsonAsync("api/Finance/Activities/CaneSocietyCommission/Post", dto);
        return await r.Content.ReadFromJsonAsync<CanePurchasePostResultDto>();
    }
    // ── Council Commission ────────────────────────────────────────────────
    public async Task<CaneCouncilFetchResultDto?> CaneCouncilFetchAsync(CaneCouncilFetchRequestDto dto)
    {
        var r = await _http.PostAsJsonAsync("api/Finance/Activities/CaneCouncil/Fetch", dto);
        if (!r.IsSuccessStatusCode) throw await ApiException(r);
        return await r.Content.ReadFromJsonAsync<CaneCouncilFetchResultDto>();
    }

    public async Task<CanePurchasePostResultDto?> CaneCouncilPostAsync(CaneCouncilPostRequestDto dto)
    {
        var r = await _http.PostAsJsonAsync("api/Finance/Activities/CaneCouncil/Post", dto);
        return await r.Content.ReadFromJsonAsync<CanePurchasePostResultDto>();
    }

    // ── Transporter Payment ───────────────────────────────────────────────
    public async Task<CaneTransporterFetchResultDto?> CaneTransporterFetchAsync(CaneTransporterFetchRequestDto dto)
    {
        var r = await _http.PostAsJsonAsync("api/Finance/Activities/CaneTransporterPayment/Fetch", dto);
        if (!r.IsSuccessStatusCode) throw await ApiException(r);
        return await r.Content.ReadFromJsonAsync<CaneTransporterFetchResultDto>();
    }

    public async Task<CanePurchasePostResultDto?> CaneTransporterPostAsync(CaneTransporterPostRequestDto dto)
    {
        var r = await _http.PostAsJsonAsync("api/Finance/Activities/CaneTransporterPayment/Post", dto);
        return await r.Content.ReadFromJsonAsync<CanePurchasePostResultDto>();
    }

    // ── Loader Payment ────────────────────────────────────────────────────
    public async Task<CaneLoaderFetchResultDto?> CaneLoaderFetchAsync(CaneLoaderFetchRequestDto dto)
    {
        var r = await _http.PostAsJsonAsync("api/Finance/Activities/CaneLoaderPayment/Fetch", dto);
        if (!r.IsSuccessStatusCode) throw await ApiException(r);
        return await r.Content.ReadFromJsonAsync<CaneLoaderFetchResultDto>();
    }

    public async Task<CanePurchasePostResultDto?> CaneLoaderPostAsync(CaneLoaderPostRequestDto dto)
    {
        var r = await _http.PostAsJsonAsync("api/Finance/Activities/CaneLoaderPayment/Post", dto);
        return await r.Content.ReadFromJsonAsync<CanePurchasePostResultDto>();
    }
}