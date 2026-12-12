using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 26 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.HRMS.Master;
// Feature methods for "Grade" — partial extension of HrmsApiClient.
public partial class HrmsApiClient
{
    #region GetGradePdfAsync    
    public async Task<byte[]> GetGradePdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/grade/ReportPdf");
    }
    #endregion

    #region GetGradeExcelAsync    
    public async Task<byte[]> GetGradeExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/grade/ReportExcel");
    }
    #endregion

    #region GetGradeLookupAsync
    public async Task<List<HRMS_GradeLookupDto>> GetGradeLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<HRMS_GradeLookupDto>>("api/hrms/master/grade/GetLookup") ?? new List<HRMS_GradeLookupDto>();
    }
    #endregion

    #region GetGradeAsync
    public async Task<List<HRMS_GradeDto>> GetGradeAsync()
        => await _http.GetFromJsonAsync<List<HRMS_GradeDto>>("api/hrms/master/grade") ?? new();
    #endregion

    #region GetByIdGradeAsync
    public async Task<HRMS_GradeDto> GetByIdGradeAsync(string id)
    {
        var res = await _http.GetAsync($"api/hrms/master/grade/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<HRMS_GradeDto>();
        return response ?? new HRMS_GradeDto();
    }
    #endregion

    #region CreateGradeAsync
    public async Task<CommonResponse> CreateGradeAsync(HRMS_CreateGradeDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/hrms/master/grade", dto);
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

    #region UpdateGradeAsync
    public async Task<CommonResponse> UpdateGradeAsync(string id, HRMS_UpdateGradeDto dto)
    {   
        var res = await _http.PostAsJsonAsync($"api/hrms/master/grade/{id}", dto);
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

    #region DeleteGradeAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteGradeAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/hrms/master/grade/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion
}