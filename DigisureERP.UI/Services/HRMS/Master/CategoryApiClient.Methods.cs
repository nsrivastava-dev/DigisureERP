using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 27 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.HRMS.Master;
// Feature methods for "Category" — partial extension of HrmsApiClient.
public partial class HrmsApiClient
{
    #region GetCategoryPdfAsync    
    public async Task<byte[]> GetCategoryPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/category/ReportPdf");
    }
    #endregion

    #region GetCategoryExcelAsync    
    public async Task<byte[]> GetCategoryExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/category/ReportExcel");
    }
    #endregion

    #region GetCategoryLookupAsync
    public async Task<List<HRMS_CategoryLookupDto>> GetCategoryLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<HRMS_CategoryLookupDto>>("api/hrms/master/category/GetLookup") ?? new List<HRMS_CategoryLookupDto>();
    }
    #endregion

    #region GetCategoryAsync
    public async Task<List<HRMS_CategoryDto>> GetCategoryAsync()
        => await _http.GetFromJsonAsync<List<HRMS_CategoryDto>>("api/hrms/master/category") ?? new();
    #endregion

    #region GetByIdCategory
    public async Task<HRMS_CategoryDto> GetByIdCategoryAsync(string id)
    {
        var res = await _http.GetAsync($"api/hrms/master/category/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<HRMS_CategoryDto>();
        return response ?? new HRMS_CategoryDto();
    }
    #endregion


    #region CreateCategoryAsync

    public async Task<CommonResponse> CreateCategoryAsync(HRMS_CreateCategoryDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/hrms/master/category", dto);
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

    #region UpdateCategoryAsync
    public async Task<CommonResponse> UpdateCategoryAsync(string id, HRMS_UpdateCategoryDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/hrms/master/category/{id}", dto);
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

    #region DeleteCategoryAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteCategoryAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/hrms/master/category/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
        
    }
    #endregion


    #region GetCategoryDetail

    #endregion
}