using System.Net.Http.Json;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Sales.Master;
using DigisureERP.Domain.Entities;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.Sales.Master;
// Feature methods for "Scrap" — partial extension of SalesApiClient.
public partial class SalesApiClient
{
    #region GetScrapAsync
    public async Task<List<Sales_ScrapDto>> GetScrapAsync()
        => await _http.GetFromJsonAsync<List<Sales_ScrapDto>>("api/sales/master/scrap") ?? new();
    #endregion

    #region CreateScrapAsync

    public async Task<CommonResponse> CreateScrapAsync(Sales_CreateScrapDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/sales/master/scrap", dto);
        res.EnsureSuccessStatusCode();
        //using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        //return doc.RootElement.GetProperty("id").GetString()!;
        var response = await res.Content.ReadFromJsonAsync<CommonResponse>();
        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }

    #endregion

    #region UpdateScrapAsync
    public async Task<CommonResponse> UpdateScrapAsync(string id, Sales_UpdateScrapDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/sales/master/scrap/{id}", dto);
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

    #region DeleteScrapAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteScrapAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/sales/master/scrap/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetScrapDetail

    #endregion
}