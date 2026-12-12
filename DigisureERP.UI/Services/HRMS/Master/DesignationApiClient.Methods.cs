using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 27 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.HRMS.Master;
// Feature methods for "Designation" — partial extension of HrmsApiClient.
public partial class HrmsApiClient
{
    #region GetDesignationPdfAsync    
    public async Task<byte[]> GetDesignationPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/designation/ReportPdf");
    }
    #endregion

    #region GetDesignationExcelAsync    
    public async Task<byte[]> GetDesignationExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/designation/ReportExcel");
    }
    #endregion

    #region GetDesignationLookupAsync
    public async Task<List<HRMS_DesignationLookupDto>> GetDesignationLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<HRMS_DesignationLookupDto>>("api/hrms/master/designation/GetLookup") ?? new List<HRMS_DesignationLookupDto>();
    }
    #endregion

    #region GetDesignationAsync
    public async Task<List<HRMS_DesignationDto>> GetDesignationAsync()
        => await _http.GetFromJsonAsync<List<HRMS_DesignationDto>>("api/hrms/master/designation") ?? new();
    #endregion

    #region GetByIdDesignationAsync
    public async Task<HRMS_DesignationDto> GetByIdDesignationAsync(string id)
    {
        var res = await _http.GetAsync($"api/hrms/master/designation/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<HRMS_DesignationDto>();
        return response ?? new HRMS_DesignationDto();
    }
    #endregion


    #region CreateDesignationAsync
    public async Task<CommonResponse> CreateDesignationAsync(HRMS_CreateDesignationDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/hrms/master/designation", dto);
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

    #region UpdateDesignationAsync
    public async Task<CommonResponse> UpdateDesignationAsync(string id, HRMS_UpdateDesignationDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/hrms/master/designation/{id}", dto);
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

    #region DeleteDesignationAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteDesignationAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/hrms/master/designation/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetDesignationDetail

    #endregion
}