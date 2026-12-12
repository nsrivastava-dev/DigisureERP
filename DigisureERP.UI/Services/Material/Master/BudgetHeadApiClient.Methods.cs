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
    public async Task<List<BudgetHeadDto>> GetMaterialBudgetHeadAsync()
        => await _http.GetFromJsonAsync<List<BudgetHeadDto>>("api/Material/Master/BudgetHead") ?? new();

    public async Task<CommonResponse> CreateMaterialBudgetHeadAsync(CreateBudgetHeadDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Material/Master/BudgetHead", dto);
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

    public async Task<CommonResponse> UpdateMaterialBudgetHeadAsync(int id, UpdateBudgetHeadDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Material/Master/BudgetHead/{id}", dto);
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

    public async Task<List<CheckChildRecordsResultDto>> DeleteMaterialBudgetHeadAsync(int id)
    {
        var res = await _http.DeleteAsync($"api/Material/Master/BudgetHead/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
       
        return response ?? new List<CheckChildRecordsResultDto>();
    }

    #region GetByIdGroup

    public async Task<BudgetHeadDto> GetMaterialBudgetHeadByIdAsync(int id)
    {
        var res = await _http.GetAsync($"api/Material/Master/BudgetHead/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<BudgetHeadDto>();

        return response ?? new BudgetHeadDto();

    }

    #endregion


}