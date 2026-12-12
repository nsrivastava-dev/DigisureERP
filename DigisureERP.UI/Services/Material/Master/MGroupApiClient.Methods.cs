using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.UI.Services.Material.Master;
// Feature methods for "Main Group" — partial extension of MaterialApiClient.
public partial class MaterialApiClient
{
    #region GetMGroupPdfAsync    
    public async Task<byte[]> GetMGroupPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/material/master/mgroup/ReportPdf");
    }
    #endregion

    #region GetMGroupExcelAsync    
    public async Task<byte[]> GetMGroupExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/material/master/mgroup/ReportExcel");
    }
    #endregion

    #region GetMGroupLookupAsync
    public async Task<List<MGroupLookupDto>> GetMGroupLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<MGroupLookupDto>>("api/material/master/mgroup/GetLookup")?? new List<MGroupLookupDto>();
    }
    #endregion

    #region GetMGroupAsync
    public async Task<List<MGroupDto>> GetMGroupAsync()
        => await _http.GetFromJsonAsync<List<MGroupDto>>("api/material/master/mgroup") ?? new();
    #endregion

    #region CreateMGroupAsync

    public async Task<CommonResponse> CreateMGroupAsync(CreateMGroupDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/material/master/mgroup", dto);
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

    #region UpdateMGroupAsync
    public async Task<CommonResponse> UpdateMGroupAsync(string id, UpdateMGroupDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/material/master/mgroup/{id}", dto);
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

    #region DeleteMGroupAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteMGroupAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/material/master/mgroup/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        //using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetByIdGroup
    public async Task<MGroupDto> GetMGroupByIdAsync(string id)
    {
        var res = await _http.GetAsync($"api/Material/Master/mgroup/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<MGroupDto>();

        return response ?? new MGroupDto();

    }

    #endregion

    #region GetMGroupDetail

    #endregion
}