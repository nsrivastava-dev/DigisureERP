using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 27 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.HRMS.Master;
// Feature methods for "Department" — partial extension of HrmsApiClient.
public partial class HrmsApiClient
{
    #region GetDepartmentPdfAsync    
    public async Task<byte[]> GetDepartmentPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/department/ReportPdf");
    }
    #endregion

    #region GetDepartmentExcelAsync    
    public async Task<byte[]> GetDepartmentExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/department/ReportExcel");
    }
    #endregion

    #region GetDepartmentLookupAsync
    public async Task<List<HRMS_DepartmentLookupDto>> GetDepartmentLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<HRMS_DepartmentLookupDto>>("api/hrms/master/department/GetLookup")?? new List<HRMS_DepartmentLookupDto>();
    }
    #endregion

    #region GetDepartmentAsync
    public async Task<List<HRMS_DepartmentDto>> GetDepartmentAsync()
        => await _http.GetFromJsonAsync<List<HRMS_DepartmentDto>>("api/hrms/master/department") ?? new();
    #endregion


    #region GetByIdDepartmentAsync
    public async Task<HRMS_DepartmentDto> GetByIdDepartmentAsync(string id)
    {
        var res = await _http.GetAsync($"api/hrms/master/department/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<HRMS_DepartmentDto>();
        return response ?? new HRMS_DepartmentDto();
    }
    #endregion


    #region CreateDepartmentAsync
    public async Task<CommonResponse> CreateDepartmentAsync(HRMS_CreateDepartmentDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/hrms/master/department", dto);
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

    #region UpdateDepartmentAsync
    public async Task<CommonResponse> UpdateDepartmentAsync(string id, HRMS_UpdateDepartmentDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/hrms/master/department/{id}", dto);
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

    #region DeleteDepartmentAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteDepartmentAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/hrms/master/department/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion    
}