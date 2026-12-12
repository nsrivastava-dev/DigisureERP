using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.UI.Services.Material.Master;
// Feature methods for "State" — partial extension of MaterialApiClient.
public partial class MaterialApiClient
{
    #region GetStatesPdfAsync    
    public async Task<byte[]> GetStatesPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/material/master/states/ReportPdf");
    }
    #endregion

    #region GetStatesExcelAsync    
    public async Task<byte[]> GetStatesExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/material/master/states/ReportExcel");
    }
    #endregion

    #region GetStatesLookupAsync
    public async Task<List<StatesLookupDto>> GetStatesLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<StatesLookupDto>>("api/material/master/states/GetLookup")?? new List<StatesLookupDto>();
    }
    #endregion

    #region GetStatesAsync
    public async Task<List<StatesDto>> GetStatesAsync()
        => await _http.GetFromJsonAsync<List<StatesDto>>("api/material/master/states") ?? new();
    #endregion

    #region CreateStatesAsync

    public async Task<CommonResponse> CreateStatesAsync(CreateStatesDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/material/master/states", dto);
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

    #region UpdateStatesAsync
    public async Task<CommonResponse> UpdateStatesAsync(short id, UpdateStatesDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/material/master/states/{id}", dto);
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

    #region DeleteStatesAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteStatesAsync(short id)
    {
        var res = await _http.DeleteAsync($"api/material/master/states/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();

        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion


    #region GetByIdGroup
    public async Task<StatesDto> GetStatesByIdAsync(short id)
    {
        var res = await _http.GetAsync($"api/Material/Master/states/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<StatesDto>();

        return response ?? new StatesDto();

    }

    #endregion


    #region GetStatesDetail

    #endregion
}