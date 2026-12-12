using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.HRMS.Master;
// Feature methods for "Leave Heads" — partial extension of HrmsApiClient.
public partial class HrmsApiClient
{

    #region GetLHeadsPdfAsync    
    public async Task<byte[]> GetLHeadsPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/lheads/ReportPdf");
    }
    #endregion

    #region GetLHeadsExcelAsync    
    public async Task<byte[]> GetLHeadsExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/lheads/ReportExcel");
    }
    #endregion

    #region GetLHeadsLookupAsync
    public async Task<List<HRMS_LHeadsLookupDto>> GetLHeadsLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<HRMS_LHeadsLookupDto>>("api/hrms/master/lheads/GetLookup") ?? new List<HRMS_LHeadsLookupDto>();
    }
    #endregion

    #region GetLHeadsAsync
    public async Task<List<HRMS_LHeadsDto>> GetLHeadsAsync()
        => await _http.GetFromJsonAsync<List<HRMS_LHeadsDto>>("api/hrms/master/lheads") ?? new();
    #endregion

    #region GetByIdLHeadsAsync
    public async Task<HRMS_LHeadsDto> GetByIdLHeadsAsync(string id)
    {
        var res = await _http.GetAsync($"api/hrms/master/lheads/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<HRMS_LHeadsDto>();
        return response ?? new HRMS_LHeadsDto();
    }
    #endregion

    #region CreateLHeadsAsync

    public async Task<CommonResponse> CreateLHeadsAsync(HRMS_CreateLHeadsDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/hrms/master/lheads", dto);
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

    #region UpdateLHeadsAsync
    public async Task<CommonResponse> UpdateLHeadsAsync(string id, HRMS_UpdateLHeadsDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/hrms/master/lheads/{id}", dto);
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

    #region DeleteLHeadsAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteLHeadsAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/hrms/master/lheads/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetLHeadsDetail

    #endregion
}