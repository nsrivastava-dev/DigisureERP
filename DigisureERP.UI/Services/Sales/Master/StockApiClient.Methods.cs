using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Sales.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.Sales.Master;
// Feature methods for "Stock" — partial extension of SalesApiClient.
public partial class SalesApiClient
{
    #region GetStockAsync
    public async Task<List<Sales_StockDto>> GetStockAsync()
        => await _http.GetFromJsonAsync<List<Sales_StockDto>>("api/sales/master/stock") ?? new();
    #endregion

    #region CreateStockAsync

    public async Task<CommonResponse> CreateStockAsync(Sales_CreateStockDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/sales/master/stock", dto);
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

    #region UpdateStockAsync
    public async Task<CommonResponse> UpdateStockAsync(string stType, byte stProduct, byte stGrade, Sales_UpdateStockDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/sales/master/stock/{stType}/{stProduct}/{stGrade}", dto);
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

    #region DeleteStockAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteStockAsync(string stType, byte stProduct, byte stGrade)
    {
        var res = await _http.DeleteAsync($"api/sales/master/stock/{stType}/{stProduct}/{stGrade}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetStockDetail

    #endregion
}