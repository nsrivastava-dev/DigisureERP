using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Sales.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.Sales.Master;
// Feature methods for "Party" — partial extension of SalesApiClient.
public partial class SalesApiClient
{
    #region GetPartyAsync
    public async Task<List<Sales_PartyDto>> GetPartyAsync()
        => await _http.GetFromJsonAsync<List<Sales_PartyDto>>("api/sales/master/party") ?? new();
    #endregion

    #region CreatePartyAsync

    public async Task<CommonResponse> CreatePartyAsync(Sales_CreatePartyDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/sales/master/party", dto);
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

    #region UpdatePartyAsync
    public async Task<CommonResponse> UpdatePartyAsync(int id, Sales_UpdatePartyDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/sales/master/party/{id}", dto);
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

    #region DeletePartyAsync
    public async Task<List<CheckChildRecordsResultDto>> DeletePartyAsync(int id)
    {
        var res = await _http.DeleteAsync($"api/sales/master/party/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetPartyDetail

    #endregion
}