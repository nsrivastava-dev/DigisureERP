using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.DTOs.Gate.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;

namespace DigisureERP.UI.Services;

// Feature methods for "Employee ".
// NOTE: mark your existing DigisureERPApiClient class declaration as `partial`
// so these methods join it (they share its private HttpClient _http).
public partial class DigisureERPApiClient
{
    public async Task<List<Gate_EmployeeDto>> GetEmployeeAsync()
        => await _http.GetFromJsonAsync<List<Gate_EmployeeDto>>("api/Gate/Master/employee") ?? new();

    public async Task<CommonResponse> CreateEmployeeAsync(Gate_CreateEmployeeDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Gate/Master/employee", dto);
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

    public async Task<CommonResponse> UpdateEmployeeAsync(string id, Gate_UpdateEmployeeDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Gate/Master/employee/{id}", dto);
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

    public async Task<CommonResponse> DeleteEmployeeAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/Gate/Master/employee/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<CommonResponse>();

        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }

}