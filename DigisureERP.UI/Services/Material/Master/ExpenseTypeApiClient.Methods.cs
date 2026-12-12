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
    public async Task<List<ExpenseTypeDto>> GetExpenseTypeAsync()
        => await _http.GetFromJsonAsync<List<ExpenseTypeDto>>("api/Material/Master/expenseType") ?? new();

    public async Task<CommonResponse> CreateExpenseTypeAsync(CreateExpenseTypeDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Material/Master/expenseType", dto);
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

    public async Task<CommonResponse> UpdateExpenseTypeAsync(string id, UpdateExpenseTypeDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Material/Master/expenseType/{id}", dto);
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

    public async Task<List<CheckChildRecordsResultDto>> DeleteExpenseTypeAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/Material/Master/expenseType/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();

        return response ?? new List<CheckChildRecordsResultDto>();
    }
    public async Task<ExpenseTypeDto> GetExpenseTypeByIdAsync(string id)
    {
        var res = await _http.GetAsync($"api/Material/Master/expenseType/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<ExpenseTypeDto>();
        return response ?? new ExpenseTypeDto();
       
    }

}