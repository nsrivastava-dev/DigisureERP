using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.HRMS.Master;
// Feature methods for "Class" — partial extension of HrmsApiClient.
public partial class HrmsApiClient
{
    #region GetClassPdfAsync    
    public async Task<byte[]> GetClassPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/class/ReportPdf");
    }
    #endregion

    #region GetClassExcelAsync    
    public async Task<byte[]> GetClassExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/class/ReportExcel");
    }
    #endregion

    #region GetClassLookupAsync
    public async Task<List<HRMS_ClassLookupDto>> GetClassLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<HRMS_ClassLookupDto>>("api/hrms/master/class/GetLookup") ?? new List<HRMS_ClassLookupDto>();
    }
    #endregion
    

    #region GetClassAsync
    public async Task<List<HRMS_ClassDto>> GetClassAsync()
        => await _http.GetFromJsonAsync<List<HRMS_ClassDto>>("api/hrms/master/class") ?? new();
    #endregion


    #region GetByIdClass
    public async Task<HRMS_ClassDto> GetByIdClassAsync(string id)
    {
        var res = await _http.GetAsync($"api/hrms/master/class/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<HRMS_ClassDto>();
        return response ?? new HRMS_ClassDto();
    }
    #endregion


    #region CreateClassAsync
    public async Task<CommonResponse> CreateClassAsync(HRMS_CreateClassDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/hrms/master/class", dto);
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

    #region UpdateClassAsync
    public async Task<CommonResponse> UpdateClassAsync(string id, HRMS_UpdateClassDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/hrms/master/class/{id}", dto);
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

    #region DeleteClassAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteClassAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/hrms/master/class/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetClassDetail

    #endregion
}