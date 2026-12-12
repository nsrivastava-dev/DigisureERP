using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.HRMS.Master;
// Feature methods for "Employee" — partial extension of HrmsApiClient.
public partial class HrmsApiClient
{

    #region GetEmployeePdfAsync    
    public async Task<byte[]> GetEmployeePdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/employee/ReportPdf");
    }
    #endregion

    #region GetEmployeeExcelAsync    
    public async Task<byte[]> GetEmployeeExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/employee/ReportExcel");
    }
    #endregion

    #region GetEmployeeLookupAsync
    public async Task<List<HRMS_EmployeeLookupDto>> GetEmployeeLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<HRMS_EmployeeLookupDto>>("api/hrms/master/employee/GetLookup") ?? new List<HRMS_EmployeeLookupDto>();
    }
    #endregion
        
    #region GetEmployeeAsync
    public async Task<List<HRMS_EmployeeDto>> GetEmployeeAsync()
        => await _http.GetFromJsonAsync<List<HRMS_EmployeeDto>>("api/hrms/master/employee") ?? new();
    #endregion

    #region GetByIdEmployeeAsync
    public async Task<HRMS_EmployeeDto> GetByIdEmployeeAsync(string id)
    {
        var res = await _http.GetAsync($"api/hrms/master/employee/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<HRMS_EmployeeDto>();
        return response ?? new HRMS_EmployeeDto();
    }
    #endregion

    #region CreateEmployeeAsync

    public async Task<CommonResponse> CreateEmployeeAsync(HRMS_CreateEmployeeDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/hrms/master/employee", dto);
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<CommonResponse>();
        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }

    #endregion

    #region UpdateEmployeeAsync
    public async Task<CommonResponse> UpdateEmployeeAsync(string id, HRMS_UpdateEmployeeDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/hrms/master/employee/{id}", dto);
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<CommonResponse>();
        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }
    #endregion

    #region DeleteEmployeeAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteEmployeeAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/hrms/master/employee/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetEmployeeDetail

    #endregion
}