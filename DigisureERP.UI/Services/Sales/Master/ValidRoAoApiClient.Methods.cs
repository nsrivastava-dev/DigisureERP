using System.Net.Http.Json;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Sales.Master;
using DigisureERP.Domain.Entities;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.Sales.Master;
// Feature methods for "Valid Release Order/ Allotment Order" — partial extension of SalesApiClient.
public partial class SalesApiClient
{
    #region GetValidRoAoAsync
    public async Task<List<Sales_ValidRoAoDto>> GetValidRoAoAsync()
        => await _http.GetFromJsonAsync<List<Sales_ValidRoAoDto>>("api/sales/master/validroao") ?? new();
    #endregion

    #region CreateValidRoAoAsync

    public async Task<CommonResponse> CreateValidRoAoAsync(Sales_CreateValidRoAoDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/sales/master/validroao", dto);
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

    #region UpdateValidRoAoAsync
    public async Task<CommonResponse> UpdateValidRoAoAsync(string id, Sales_UpdateValidRoAoDto dto) { 


        var encodedId = Uri.EscapeDataString(id);
        var res = await _http.PostAsJsonAsync($"api/sales/master/validroao/{encodedId}", dto);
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

    #region DeleteValidRoAoAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteValidRoAoAsync(string id)
    {
        var encodedId = Uri.EscapeDataString(id);
        var res = await _http.DeleteAsync($"api/sales/master/validroao/{encodedId}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetValidRoAoDetail

    #endregion
}