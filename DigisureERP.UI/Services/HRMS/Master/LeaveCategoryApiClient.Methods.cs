using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.HRMS.Master;
// Feature methods for "Leave Category" — partial extension of HrmsApiClient.
public partial class HrmsApiClient
{
    #region GetLeaveCategoryPdfAsync    
    public async Task<byte[]> GetLeaveCategoryPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/leavecategory/ReportPdf");
    }
    #endregion

    #region GetLeaveCategoryExcelAsync    
    public async Task<byte[]> GetLeaveCategoryExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/leavecategory/ReportExcel");
    }
    #endregion

    #region GetLeaveCategoryLookupAsync
    public async Task<List<HRMS_LeaveCategoryLookupDto>> GetLeaveCategoryLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<HRMS_LeaveCategoryLookupDto>>("api/hrms/master/leavecategory/GetLookup") ?? new List<HRMS_LeaveCategoryLookupDto>();
    }
    #endregion


    #region GetLeaveCategoryAsync
    public async Task<List<HRMS_LeaveCategoryDto>> GetLeaveCategoryAsync()
        => await _http.GetFromJsonAsync<List<HRMS_LeaveCategoryDto>>("api/hrms/master/leavecategory") ?? new();
    #endregion

    #region GetByIdLeaveCategoryAsync
    public async Task<HRMS_LeaveCategoryDto> GetByIdLeaveCategoryAsync(string id)
    {
        var res = await _http.GetAsync($"api/hrms/master/leavecategory/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<HRMS_LeaveCategoryDto>();
        return response ?? new HRMS_LeaveCategoryDto();
    }
    #endregion

    #region CreateLeaveCategoryAsync

    public async Task<CommonResponse> CreateLeaveCategoryAsync(HRMS_CreateLeaveCategoryDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/hrms/master/leavecategory", dto);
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

    #region UpdateLeaveCategoryAsync
    public async Task<CommonResponse> UpdateLeaveCategoryAsync(string id, HRMS_UpdateLeaveCategoryDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/hrms/master/leavecategory/{id}", dto);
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

    #region DeleteLeaveCategoryAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteLeaveCategoryAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/hrms/master/leavecategory/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetLeaveCategoryDetail

    #endregion
}