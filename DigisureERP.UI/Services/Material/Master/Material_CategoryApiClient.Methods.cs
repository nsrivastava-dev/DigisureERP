using System.Net.Http.Json;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Domain.Entities;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.UI.Services.Material.Master;
// Feature methods for "Category" — partial extension of MaterialApiClient.
public partial class MaterialApiClient
{
    #region GetCategoryPdfAsync    
    public async Task<byte[]> GetCategoryPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/material/master/category/ReportPdf");
    }
    #endregion

    #region GetCategoryExcelAsync    
    public async Task<byte[]> GetCategoryExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/material/master/category/ReportExcel");
    }
    #endregion

    #region GetCategoryLookupAsync
    public async Task<List<Material_CategoryLookupDto>> GetCategoryLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<Material_CategoryLookupDto>>("api/material/master/category/GetLookup")?? new List<Material_CategoryLookupDto>();
    }
    #endregion

    #region GetCategoryAsync
    public async Task<List<Material_CategoryDto>> GetCategoryAsync()
        => await _http.GetFromJsonAsync<List<Material_CategoryDto>>("api/material/master/category") ?? new();
    #endregion

    #region GetCategoryByIdAsync
    public async Task<Material_CategoryDto> GetCategoryByIdAsync(string id)
    {
        var res = await _http.GetAsync($"api/Material/Master/category/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<Material_CategoryDto>();

        return response ?? new Material_CategoryDto();

    }
    #endregion

    #region CreateCategoryAsync

    public async Task<CommonResponse> CreateCategoryAsync(Material_CreateCategoryDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/material/master/category", dto);
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<CommonResponse>();
        //using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }

    #endregion

    #region UpdateCategoryAsync
    public async Task<CommonResponse> UpdateCategoryAsync(string id, Material_UpdateCategoryDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/material/master/category/{id}", dto);
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<CommonResponse>();
        //using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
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
        var res = await _http.DeleteAsync($"api/material/master/category/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        //using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion


    #region GetCategoryDetail

    #endregion
}