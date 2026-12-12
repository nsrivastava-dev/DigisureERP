using System.Net.Http.Json;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Sales.Master;
using DigisureERP.Domain.Entities;

namespace DigisureERP.UI.Services;

// Feature methods for "PartyType".
// NOTE: mark your existing DigisureERPApiClient class declaration as `partial`
// so these methods join it (they share its private HttpClient _http).
public partial class DigisureERPApiClient
{
    public async Task<List<PartyTypeDto>> GetPartyTypeAsync()
        => await _http.GetFromJsonAsync<List<PartyTypeDto>>("api/Sales/Master/PartyType") ?? new();

    public async Task<CommonResponse> CreatePartyTypeAsync(CreatePartyTypeDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Sales/Master/PartyType", dto);
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<CommonResponse>();
        //using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code ="505"
        }; 
    }

    public async Task<CommonResponse> UpdatePartyTypeAsync(string id, UpdatePartyTypeDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Sales/Master/PartyType/{id}", dto);
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<CommonResponse>();
        //using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }

    public async Task<List<CheckChildRecordsResultDto>> DeletePartyTypeAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/Sales/Master/PartyType/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();

        return response ?? new List<CheckChildRecordsResultDto>();
    }

}