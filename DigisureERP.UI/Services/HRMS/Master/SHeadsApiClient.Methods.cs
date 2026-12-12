using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.HRMS.Master;
// Feature methods for "Salary Heads" — partial extension of HrmsApiClient.
public partial class HrmsApiClient
{
    #region GetSHeadsPdfAsync    
    public async Task<byte[]> GetSHeadsPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/sheads/ReportPdf");
    }
    #endregion

    #region GetSHeadsExcelAsync    
    public async Task<byte[]> GetSHeadsExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/sheads/ReportExcel");
    }
    #endregion

    #region GetSHeadsLookupAsync
    public async Task<List<HRMS_SHeadsLookupDto>> GetSHeadsLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<HRMS_SHeadsLookupDto>>("api/hrms/master/sheads/GetLookup") ?? new List<HRMS_SHeadsLookupDto>();
    }
    #endregion

    #region GetSHeadsAsync
    public async Task<List<HRMS_SHeadsDto>> GetSHeadsAsync()
        => await _http.GetFromJsonAsync<List<HRMS_SHeadsDto>>("api/hrms/master/sheads") ?? new();
    #endregion

    #region GetByIdSHeadsAsync
    public async Task<HRMS_SHeadsDto> GetByIdSHeadsAsync(string id)
    {
        var res = await _http.GetAsync($"api/hrms/master/sheads/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<HRMS_SHeadsDto>();
        return response ?? new HRMS_SHeadsDto();
    }
    #endregion

    #region CreateSHeadsAsync

    public async Task<CommonResponse> CreateSHeadsAsync(HRMS_CreateSHeadsDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/hrms/master/sheads", dto);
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

    #region UpdateSHeadsAsync
    public async Task<CommonResponse> UpdateSHeadsAsync(string id, HRMS_UpdateSHeadsDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/hrms/master/sheads/{id}", dto);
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

    #region DeleteSHeadsAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteSHeadsAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/hrms/master/sheads/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetSHeadsDetail

    #endregion
}