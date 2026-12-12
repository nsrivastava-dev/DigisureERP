using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.UI.Services.Material.Master;
// Feature methods for "Report Master" — partial extension of MaterialApiClient.
public partial class MaterialApiClient
{
    #region GetRepCodePdfAsync    
    public async Task<byte[]> GetRepCodePdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/material/master/repcode/ReportPdf");
    }
    #endregion

    #region GetRepCodeExcelAsync    
    public async Task<byte[]> GetRepCodeExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/material/master/repcode/ReportExcel");
    }
    #endregion

    #region GetRepCodeLookupAsync
    public async Task<List<RepCodeLookupDto>> GetRepCodeLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<RepCodeLookupDto>>("api/material/master/repcode/GetLookup")?? new List<RepCodeLookupDto>();
    }
    #endregion

    #region GetRepCodeAsync
    public async Task<List<RepCodeDto>> GetRepCodeAsync()
        => await _http.GetFromJsonAsync<List<RepCodeDto>>("api/material/master/repcode") ?? new();
    #endregion

    #region CreateRepCodeAsync

    public async Task<CommonResponse> CreateRepCodeAsync(CreateRepCodeDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/material/master/repcode", dto);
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

    #region UpdateRepCodeAsync
    public async Task<CommonResponse> UpdateRepCodeAsync(int id, UpdateRepCodeDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/material/master/repcode/{id}", dto);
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

    #region DeleteRepCodeAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteRepCodeAsync(int id)
    {
        var res = await _http.DeleteAsync($"api/material/master/repcode/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        //using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion


    #region GetByIdRepCode
    public async Task<RepCodeDto> GetRepCodeByIdAsync(int id)
    {
        var res = await _http.GetAsync($"api/Material/Master/repcode/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<RepCodeDto>();

        return response ?? new RepCodeDto();

    }

    #endregion

    #region GetRepCodeDetail

    #endregion
}