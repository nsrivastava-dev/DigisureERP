using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;

namespace DigisureERP.UI.Services;

// Feature methods for "Account Group".
// NOTE: mark your existing DigisureERPApiClient class declaration as `partial`
// so these methods join it (they share its private HttpClient _http).
public partial class DigisureERPApiClient
{
    public async Task<List<UomDto>> GetUomAsync()
        => await _http.GetFromJsonAsync<List<UomDto>>("api/Material/Master/Uom") ?? new();

    public async Task<CommonResponse> CreateUomAsync(CreateUomDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Material/Master/Uom", dto);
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

    public async Task<CommonResponse> UpdateUomAsync(string id, UpdateUomDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Material/Master/Uom/{id}", dto);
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

    public async Task<List<CheckChildRecordsResultDto>> DeleteUomAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/Material/Master/Uom/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();

        return response ?? new List<CheckChildRecordsResultDto>();
    }

    public async Task<UomDto> GetUomByIdAsync(string id)
    {
        var res = await _http.GetAsync($"api/Material/Master/Uom/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<UomDto>();

        return response ?? new UomDto
        {
            UomCode = "0",
            UomName = "Empty response received from API.",
            UomPres = 0,
            UomOldCode = "0"
        };
    }

}