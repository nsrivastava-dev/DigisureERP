using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.UI.Services.Material.Master;
// Feature methods for "Inventory Group" — partial extension of MaterialApiClient.
public partial class MaterialApiClient
{
    #region GetIGroupPdfAsync    
    public async Task<byte[]> GetIGroupPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/material/master/igroup/ReportPdf");
    }
    #endregion

    #region GetIGroupExcelAsync    
    public async Task<byte[]> GetIGroupExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/material/master/igroup/ReportExcel");
    }
    #endregion

    #region GetIGroupLookupAsync
    public async Task<List<IGroupLookupDto>> GetIGroupLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<IGroupLookupDto>>("api/material/master/igroup/GetLookup")?? new List<IGroupLookupDto>();
    }
    #endregion

    #region GetIGroupAsync
    public async Task<List<IGroupDto>> GetIGroupAsync()
        => await _http.GetFromJsonAsync<List<IGroupDto>>("api/material/master/igroup") ?? new();
    #endregion

    #region CreateIGroupAsync

    public async Task<CommonResponse> CreateIGroupAsync(CreateIGroupDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/material/master/igroup", dto);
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

    #region UpdateIGroupAsync
    public async Task<CommonResponse> UpdateIGroupAsync(string id, UpdateIGroupDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/material/master/igroup/{id}", dto);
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

    #region DeleteIGroupAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteIGroupAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/material/master/igroup/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        //using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetByIdGroup
    public async Task<IGroupDto> GetIGroupByIdAsync(string id)
    {
        var res = await _http.GetAsync($"api/Material/Master/igroup/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<IGroupDto>();

        return response ?? new IGroupDto();

    }

    #endregion


    #region GetIGroupDetail

    #endregion
}