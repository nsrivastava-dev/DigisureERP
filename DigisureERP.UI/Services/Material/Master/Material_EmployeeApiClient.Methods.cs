using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Domain.Entities;

namespace DigisureERP.UI.Services;

// Feature methods for "Account Group".
// NOTE: mark your existing DigisureERPApiClient class declaration as `partial`
// so these methods join it (they share its private HttpClient _http).
public partial class DigisureERPApiClient
{
    public async Task<List<Material_EmployeeDto>> GetMaterialEmployeeAsync()
        => await _http.GetFromJsonAsync<List<Material_EmployeeDto>>("api/Material/Master/Employee") ?? new();

    public async Task<CommonResponse> CreateMaterialEmployeeAsync(Material_CreateEmployeeDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Material/Master/Employee", dto);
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

    public async Task<CommonResponse> UpdateMaterialEmployeeAsync(string id, Material_UpdateEmployeeDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Material/Master/Employee/{id}", dto);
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

    public async Task<List<CheckChildRecordsResultDto>> DeleteMaterialEmployeeAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/Material/Master/Employee/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();

        return response ?? new List<CheckChildRecordsResultDto>();
    }



    #region GetById
    public async Task<Material_EmployeeDto> GetEmployeeByIdAsync(string id)
    {
        var res = await _http.GetAsync($"api/Material/Master/Employee/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<Material_EmployeeDto>();

        return response ?? new Material_EmployeeDto();
    }
    #endregion

}