using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.HRMS.Master;
// Feature methods for "Reason Of Leaving" — partial extension of HrmsApiClient.
public partial class HrmsApiClient
{

    #region GetLeavingReasonPdfAsync    
    public async Task<byte[]> GetLeavingReasonPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/leavingreason/ReportPdf");
    }
    #endregion

    #region GetLeavingReasonExcelAsync    
    public async Task<byte[]> GetLeavingReasonExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/leavingreason/ReportExcel");
    }
    #endregion

    #region GetLeavingReasonLookupAsync
    public async Task<List<HRMS_LeavingReasonLookupDto>> GetLeavingReasonLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<HRMS_LeavingReasonLookupDto>>("api/hrms/master/leavingreason/GetLookup") ?? new List<HRMS_LeavingReasonLookupDto>();
    }
    #endregion

    #region GetLeavingReasonAsync
    public async Task<List<HRMS_LeavingReasonDto>> GetLeavingReasonAsync()
        => await _http.GetFromJsonAsync<List<HRMS_LeavingReasonDto>>("api/hrms/master/leavingreason") ?? new();
    #endregion

    #region GetByIdLeavingReasonAsync
    public async Task<HRMS_LeavingReasonDto> GetByIdLeavingReasonAsync(string id)
    {
        var res = await _http.GetAsync($"api/hrms/master/leavingreason/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<HRMS_LeavingReasonDto>();
        return response ?? new HRMS_LeavingReasonDto();
    }
    #endregion

    #region CreateLeavingReasonAsync

    public async Task<CommonResponse> CreateLeavingReasonAsync(HRMS_CreateLeavingReasonDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/hrms/master/leavingreason", dto);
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

    #region UpdateLeavingReasonAsync
    public async Task<CommonResponse> UpdateLeavingReasonAsync(string id, HRMS_UpdateLeavingReasonDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/hrms/master/leavingreason/{id}", dto);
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

    #region DeleteLeavingReasonAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteLeavingReasonAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/hrms/master/leavingreason/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetLeavingReasonDetail

    #endregion
}