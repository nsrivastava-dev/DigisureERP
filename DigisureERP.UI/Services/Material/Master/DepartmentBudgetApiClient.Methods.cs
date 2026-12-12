using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Domain.Entities;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.UI.Services.Material.Master;
// Feature methods for "Department Budget" — partial extension of MaterialApiClient.
public partial class MaterialApiClient
{
    #region GetDepartmentBudgetPdfAsync    
    public async Task<byte[]> GetDepartmentBudgetPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/material/master/departmentbudget/ReportPdf");
    }
    #endregion

    #region GetDepartmentBudgetExcelAsync    
    public async Task<byte[]> GetDepartmentBudgetExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/material/master/departmentbudget/ReportExcel");
    }
    #endregion

    #region GetDepartmentBudgetLookupAsync
    public async Task<List<DepartmentBudgetLookupDto>> GetDepartmentBudgetLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<DepartmentBudgetLookupDto>>("api/material/master/departmentbudget/GetLookup")?? new List<DepartmentBudgetLookupDto>();
    }
    #endregion

    #region GetDepartmentBudgetAsync
    public async Task<List<DepartmentBudgetDto>> GetDepartmentBudgetAsync()
        => await _http.GetFromJsonAsync<List<DepartmentBudgetDto>>("api/material/master/departmentbudget") ?? new();
    #endregion

    #region CreateDepartmentBudgetAsync

    public async Task<CommonResponse> CreateDepartmentBudgetAsync(CreateDepartmentBudgetDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/material/master/departmentbudget", dto);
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

    #endregion

    #region UpdateDepartmentBudgetAsync
    public async Task<CommonResponse> UpdateDepartmentBudgetAsync(short bDataperiod, string bDepartment, int bBudgetCode, UpdateDepartmentBudgetDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/material/master/departmentbudget/{bDataperiod}/{bDepartment}/{bBudgetCode}", dto);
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
    #endregion

    #region DeleteDepartmentBudgetAsync
    public async Task<CommonResponse> DeleteDepartmentBudgetAsync(short bDataperiod, string bDepartment, int bBudgetCode)
    {
        var res = await _http.DeleteAsync($"api/material/master/departmentbudget/{bDataperiod}/{bDepartment}/{bBudgetCode}");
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
    #endregion


    #region GetDepartmentBudgetByIdAsync
    public async Task<DepartmentBudgetDto> GetDepartmentBudgetByIdAsync(short bDataperiod, string bDepartment, int bBudgetCode)
    {
        var res = await _http.GetAsync($"api/Material/Master/departmentbudget/{bDataperiod}/{bDepartment}/{bBudgetCode}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<DepartmentBudgetDto>();

        return response ?? new DepartmentBudgetDto();

    }

    #endregion

    #region GetDepartmentBudgetDetail

    #endregion
}