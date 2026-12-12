using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.UI.Services.Material.Master;
// Feature methods for "TERM_AND_CONDITION" — partial extension of MaterialApiClient.
public partial class MaterialApiClient
{
    #region GetTermsPdfAsync    
    public async Task<byte[]> GetTermsPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/material/master/terms/ReportPdf");
    }
    #endregion

    #region GetTermsExcelAsync    
    public async Task<byte[]> GetTermsExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/material/master/terms/ReportExcel");
    }
    #endregion

    #region GetTermsLookupAsync
    public async Task<List<TermLookupDto>> GetTermsLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<TermLookupDto>>("api/material/master/terms/GetLookup")?? new List<TermLookupDto>();
    }
    #endregion

    #region GetTermsAsync
    public async Task<List<TermDto>> GetTermsAsync()
        => await _http.GetFromJsonAsync<List<TermDto>>("api/material/master/terms") ?? new();
    #endregion

    #region CreateTermAsync

    public async Task<CommonResponse> CreateTermAsync(CreateTermDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/material/master/terms", dto);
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

    #region UpdateTermAsync
    public async Task<CommonResponse> UpdateTermAsync(string id, UpdateTermDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/material/master/terms/{id}", dto);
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

    #region DeleteTermAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteTermAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/material/master/terms/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();

        return response ?? new List<CheckChildRecordsResultDto>();
    }

    #endregion


    #region GetByIdTerm
    public async Task<TermDto> GetTermByIdAsync(string id)
    {
        var res = await _http.GetAsync($"api/Material/Master/terms/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<TermDto>();

        return response ?? new TermDto();

    }

    #endregion


    #region GetTermDetail

    #endregion
}