using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 27 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.HRMS.Master;
// Feature methods for "Misc Master" — partial extension of HrmsApiClient.
public partial class HrmsApiClient
{
    #region GetMiscMasterPdfAsync    
    public async Task<byte[]> GetMiscMasterPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/miscmaster/ReportPdf");
    }
    #endregion

    #region GetMiscMasterExcelAsync    
    public async Task<byte[]> GetMiscMasterExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/miscmaster/ReportExcel");
    }
    #endregion

    #region GetMiscMasterLookupAsync
    public async Task<List<HRMS_MiscMasterLookupDto>> GetMiscMasterLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<HRMS_MiscMasterLookupDto>>("api/hrms/master/miscmaster/GetLookup") ?? new List<HRMS_MiscMasterLookupDto>();
    }
    #endregion

    #region GetMiscMasterAsync
    public async Task<List<HRMS_MiscMasterDto>> GetMiscMasterAsync()
        => await _http.GetFromJsonAsync<List<HRMS_MiscMasterDto>>("api/hrms/master/miscmaster") ?? new();
    #endregion


    #region GetByIdMiscMasterAsync
    public async Task<HRMS_MiscMasterDto> GetByIdMiscMasterAsync(string id)
    {
        var res = await _http.GetAsync($"api/hrms/master/miscmaster/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<HRMS_MiscMasterDto>();
        return response ?? new HRMS_MiscMasterDto();
    }
    #endregion

    #region CreateMiscMasterAsync
    public async Task<CommonResponse> CreateMiscMasterAsync(HRMS_CreateMiscMasterDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/hrms/master/miscmaster", dto);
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

    #region UpdateMiscMasterAsync
    public async Task<CommonResponse> UpdateMiscMasterAsync(string id, HRMS_UpdateMiscMasterDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/hrms/master/miscmaster/{id}", dto);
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

    #region DeleteMiscMasterAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteMiscMasterAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/hrms/master/miscmaster/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetMiscMasterDetail

    #endregion
}