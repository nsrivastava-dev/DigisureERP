using System.Net.Http.Json;
using DigisureERP.Application.DTOs.MATERIAL.Activity;
using DigisureERP.Domain.Entities;
//==============================UI@Services===================================
//== AUTHOR NAME : Nitesh Srivastava
//== CREATE DATE : 10 Aug 2026
//============================================================================
namespace DigisureERP.UI.Services.Material.Master;
// Feature methods for "Supplier Item" — partial extension of MaterialApiClient.
public partial class MaterialApiClient
{
    #region GetSupItemPdfAsync    
    //public async Task<byte[]> GetSupItemPdfAsync()
    //{
    //    return await _http.GetByteArrayAsync($"api/MATERIAL/Activity/supitem/ReportPdf");
    //}
    #endregion

    #region GetSupItemExcelAsync    
    //public async Task<byte[]> GetSupItemExcelAsync()
    //{
    //    return await _http.GetByteArrayAsync($"api/MATERIAL/Activity/supitem/ReportExcel");
    //}
    #endregion

    #region GetSupItemLookupAsync
    //public async Task<List<Material_SupItemLookupDto>> GetSupItemLookupAsync()
    //{
    //    return await _http.GetFromJsonAsync<List<Material_SupItemLookupDto>>("api/MATERIAL/Activity/supitem/GetLookup")?? new List<Material_SupItemLookupDto>();
    //}
    #endregion

    #region GetSupItemAsync
    public async Task<List<Material_SupItemDto>> GetSupItemAsync()
        => await _http.GetFromJsonAsync<List<Material_SupItemDto>>("api/MATERIAL/Activity/supitem") ?? new();
    #endregion

    #region CreateSupItemAsync

    public async Task<CommonResponse> CreateSupItemAsync(Material_CreateSupItemDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/MATERIAL/Activity/supitem", dto);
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

    #region UpdateSupItemAsync
    public async Task<CommonResponse> UpdateSupItemAsync(string siSupp, string siItem, Material_UpdateSupItemDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/MATERIAL/Activity/supitem/{siSupp}/{siItem}", dto);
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

    #region DeleteSupItemAsync
    public async Task<CommonResponse> DeleteSupItemAsync(string siSupp, string siItem)
    {
        var res = await _http.DeleteAsync($"api/MATERIAL/Activity/supitem/{siSupp}/{siItem}");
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

    #region GetSupItemDetail

    #endregion



    #region GetSupItemByIdAsync
    public async Task<Material_SupItemDto> GetSupItemByIdAsync(string siSupp, string siItem)
    {
        var res = await _http.GetAsync($"api/MATERIAL/Activity/supitem/{siSupp}/{siItem}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<Material_SupItemDto>();

        return response ?? new Material_SupItemDto();

    }
    #endregion
}