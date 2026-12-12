using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Sales.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.Sales.Master;
// Feature methods for "Product Accounts" — partial extension of SalesApiClient.
public partial class SalesApiClient
{
    #region GetProductAccountsAsync
    public async Task<List<Sales_ProductAccountsDto>> GetProductAccountsAsync()
        => await _http.GetFromJsonAsync<List<Sales_ProductAccountsDto>>("api/sales/master/productaccounts") ?? new();
    #endregion

    #region CreateProductAccountsAsync

    public async Task<CommonResponse> CreateProductAccountsAsync(Sales_CreateProductAccountsDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/sales/master/productaccounts", dto);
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

    #region UpdateProductAccountsAsync
    public async Task<CommonResponse> UpdateProductAccountsAsync(byte paType, byte paSaleType, bool paFree, string paSeason, Sales_UpdateProductAccountsDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/sales/master/productaccounts/{paType}/{paSaleType}/{paFree}/{paSeason}", dto);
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

    #region DeleteProductAccountsAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteProductAccountsAsync(byte paType, byte paSaleType, bool paFree, string paSeason)
    {
        var res = await _http.DeleteAsync($"api/sales/master/productaccounts/{paType}/{paSaleType}/{paFree}/{paSeason}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetProductAccountsDetail

    #endregion
}