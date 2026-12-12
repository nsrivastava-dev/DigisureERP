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
    public async Task<List<PlantDto>> GetPlantAsync()
        => await _http.GetFromJsonAsync<List<PlantDto>>("api/Material/Master/plant") ?? new();

    public async Task<CommonResponse> CreatePlantAsync(CreatePlantDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Material/Master/plant", dto);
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

    public async Task<CommonResponse> UpdatePlantAsync(int id, UpdatePlantDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Material/Master/plant/{id}", dto);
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

    public async Task<List<CheckChildRecordsResultDto>> DeletePlantAsync(int id)
    {
        var res = await _http.DeleteAsync($"api/Material/Master/plant/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();

        return response ?? new List<CheckChildRecordsResultDto>();
    }

    public async Task<PlantDto> GetPlantByIdAsync(int id)
    {
        var res = await _http.GetAsync($"api/Material/Master/plant/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<PlantDto>();

        return response ?? new PlantDto
        {
            PlantCode = 0,
            PlantName = "Empty response received from API.",
            PlantECC = "0"
        };
    }

}