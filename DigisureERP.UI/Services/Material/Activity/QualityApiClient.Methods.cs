using System.Net.Http.Json;
using DigisureERP.Application.DTOs.MATERIAL.Activity;
using DigisureERP.Domain.Entities;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 11 Aug 2026
//============================================================================
namespace DigisureERP.UI.Services.Material.Master;
// Feature methods for "Qaulity Detail" — partial extension of MaterialApiClient.
public partial class MaterialApiClient
{
    #region GetQualityPdfAsync    
    public async Task<byte[]> GetQualityPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/MATERIAL/Activity/quality/ReportPdf");
    }
    #endregion

    #region GetQualityExcelAsync    
    public async Task<byte[]> GetQualityExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/MATERIAL/Activity/quality/ReportExcel");
    }
    #endregion

    #region GetQualityLookupAsync
    public async Task<List<Material_QualityLookupDto>> GetQualityLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<Material_QualityLookupDto>>("api/MATERIAL/Activity/quality/GetLookup")?? new List<Material_QualityLookupDto>();
    }
    #endregion

    #region GetQualityAsync
    public async Task<List<Material_QualityDto>> GetQualityAsync()
        => await _http.GetFromJsonAsync<List<Material_QualityDto>>("api/MATERIAL/Activity/quality") ?? new();
    #endregion

    #region CreateQualityAsync

    public async Task<CommonResponse> CreateQualityAsync(Material_CreateQualityDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/MATERIAL/Activity/quality", dto);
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

    #region UpdateQualityAsync
    public async Task<CommonResponse> UpdateQualityAsync(string qcItem, int qcParam, Material_UpdateQualityDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/MATERIAL/Activity/quality/{qcItem}/{qcParam}", dto);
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

    #region DeleteQualityAsync
    public async Task<CommonResponse> DeleteQualityAsync(string qcItem, int qcParam)
    {
        var res = await _http.DeleteAsync($"api/MATERIAL/Activity/quality/{qcItem}/{qcParam}");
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

    #region GetQualityDetail

    #endregion


    #region GetQualityByIdAsync
    public async Task<Material_QualityDto> GetQualityByIdAsync(string qcItem, int qcParam)
    {
        var res = await _http.GetAsync($"api/MATERIAL/Activity/quality/{qcItem}/{qcParam}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<Material_QualityDto>();

        return response ?? new Material_QualityDto();

    }
    #endregion


}