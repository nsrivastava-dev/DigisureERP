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
    public async Task<List<SubStoreDto>> GetSubStoreAsync()
        => await _http.GetFromJsonAsync<List<SubStoreDto>>("api/Material/Master/subStore") ?? new();

    public async Task<CommonResponse> CreateSubStoreAsync(CreateSubStoreDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Material/Master/subStore", dto);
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

    public async Task<CommonResponse> UpdateSubStoreAsync(string id, UpdateSubStoreDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Material/Master/subStore/{id}", dto);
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

    public async Task<List<CheckChildRecordsResultDto>> DeleteSubStoreAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/Material/Master/subStore/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();

        return response ?? new List<CheckChildRecordsResultDto>();
    }



    #region GetByIdGroup
    public async Task<SubStoreDto> GetSubStoreByIdAsync(string id)
    {
        var res = await _http.GetAsync($"api/Material/Master/subStore/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<SubStoreDto>();

        return response ?? new SubStoreDto();

    }

    #endregion


}