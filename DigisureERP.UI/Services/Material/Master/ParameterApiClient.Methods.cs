using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;

namespace DigisureERP.UI.Services;

// Feature methods for "Budget Head".
// NOTE: mark your existing DigisureERPApiClient class declaration as `partial`
// so these methods join it (they share its private HttpClient _http).
public partial class DigisureERPApiClient
{
    public async Task<List<ParameterDto>> GetMaterialParameterAsync()
        => await _http.GetFromJsonAsync<List<ParameterDto>>("api/Material/Master/Parameter") ?? new();

    public async Task<CommonResponse> CreateMaterialParameterAsync(CreateParameterDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Material/Master/Parameter", dto);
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

    public async Task<CommonResponse> UpdateMaterialParameterAsync(int id, UpdateParameterDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Material/Master/Parameter/{id}", dto);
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

    public async Task<List<CheckChildRecordsResultDto>> DeleteMaterialParameterAsync(int id)
    {
        var res = await _http.DeleteAsync($"api/Material/Master/Parameter/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();

        return response ?? new List<CheckChildRecordsResultDto>();
    }


    #region GetByIdGroup

    public async Task<ParameterDto> GetMaterialParameterByIdAsync(int id)
    {
        var res = await _http.GetAsync($"api/Material/Master/Parameter/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<ParameterDto>();

        return response ?? new ParameterDto();

    }

    #endregion

}