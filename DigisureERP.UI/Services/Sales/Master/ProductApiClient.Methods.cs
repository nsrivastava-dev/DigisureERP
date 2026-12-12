using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Sales.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.Sales.Master;
// Feature methods for "Product" — partial extension of SalesApiClient.
public partial class SalesApiClient
{
    #region GetProductAsync
    public async Task<List<Sales_ProductDto>> GetProductAsync()
        => await _http.GetFromJsonAsync<List<Sales_ProductDto>>("api/sales/master/product") ?? new();
    #endregion

    #region CreateProductAsync

    public async Task<CommonResponse> CreateProductAsync(Sales_CreateProductDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/sales/master/product", dto);
        res.EnsureSuccessStatusCode();
        //using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        //return doc.RootElement.GetProperty("id").GetByte();
        var response = await res.Content.ReadFromJsonAsync<CommonResponse>();
        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }

    #endregion

    #region UpdateProductAsync
    public async Task<CommonResponse> UpdateProductAsync(byte id, Sales_UpdateProductDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/sales/master/product/{id}", dto);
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

    #region DeleteProductAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteProductAsync(byte id)
    {
        var res = await _http.DeleteAsync($"api/sales/master/product/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetProductDetail
    public async Task<Sales_ProductDto?> GetProductDetailAsync(byte id)
    {
        var res = await _http.GetAsync($"api/sales/master/product/{id}");
        if (res.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<Sales_ProductDto>();
    }
    #endregion
}