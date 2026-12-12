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
    public async Task<List<LocationDto>> GetLocationAsync()
        => await _http.GetFromJsonAsync<List<LocationDto>>("api/Material/Master/location") ?? new();

    public async Task<CommonResponse> CreateLocationAsync(CreateLocationDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Material/Master/location", dto);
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

    public async Task<CommonResponse> UpdateLocationAsync(string id, UpdateLocationDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Material/Master/location/{id}", dto);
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

    public async Task<List<CheckChildRecordsResultDto>> DeleteLocationAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/Material/Master/location/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();

        return response ?? new List<CheckChildRecordsResultDto>();
    }

    #region GetByIdGroup

    public async Task<LocationDto> GetLocationByIdAsync(string id)
    {
        var res = await _http.GetAsync($"api/Material/Master/location/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<LocationDto>();

        return response ?? new LocationDto();

    }

    #endregion


}