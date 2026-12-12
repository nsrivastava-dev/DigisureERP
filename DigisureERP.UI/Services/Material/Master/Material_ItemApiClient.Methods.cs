using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.UI.Services.Material.Master;
// Feature methods for "Item" — partial extension of MaterialApiClient.
public partial class MaterialApiClient
{
    #region GetItemPdfAsync    
    public async Task<byte[]> GetItemPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/material/master/item/ReportPdf");
    }
    #endregion

    #region GetItemExcelAsync    
    public async Task<byte[]> GetItemExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/material/master/item/ReportExcel");
    }
    #endregion

    #region GetItemLookupAsync
    public async Task<List<Material_ItemLookupDto>> GetItemLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<Material_ItemLookupDto>>("api/material/master/item/GetLookup")?? new List<Material_ItemLookupDto>();
    }
    #endregion

    #region GetItemAsync
    public async Task<List<Material_ItemDto>> GetItemAsync()
        => await _http.GetFromJsonAsync<List<Material_ItemDto>>("api/material/master/item") ?? new();
    #endregion

    #region CreateItemAsync

    public async Task<CommonResponse> CreateItemAsync(Material_CreateItemDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/material/master/item", dto);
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

    #region UpdateItemAsync
    public async Task<CommonResponse> UpdateItemAsync(string id, Material_UpdateItemDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/material/master/item/{id}", dto);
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

    #region DeleteItemAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteItemAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/material/master/item/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        //using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion


    #region GetByIdGroup

    public async Task<Material_ItemDto> GetItemByIdAsync(string id)
    {
        var res = await _http.GetAsync($"api/Material/Master/item/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<Material_ItemDto>();

        return response ?? new Material_ItemDto();

    }

    #endregion

    #region GetItemDetail

    #endregion
}