using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Domain.Entities;

namespace DigisureERP.UI.Services;

public partial class DigisureERPApiClient
{
    #region GetFixedAssetsPdfAsync
    public async Task<byte[]> GetFixedAssetsPdfAsync()
        => await _http.GetByteArrayAsync("api/Finance/Activities/FixedAssets/ReportPdf");
    #endregion

    #region GetFixedAssetsExcelAsync
    public async Task<byte[]> GetFixedAssetsExcelAsync()
        => await _http.GetByteArrayAsync("api/Finance/Activities/FixedAssets/ReportExcel");
    #endregion

    #region GetFixedAssetsAsync
    public async Task<List<FixedAssetDto>> GetFixedAssetsAsync()
        => await _http.GetFromJsonAsync<List<FixedAssetDto>>("api/Finance/Activities/FixedAssets") ?? new();
    #endregion

    #region GetFixedAssetLookupAsync
    public async Task<List<FixedAssetLookupDto>> GetFixedAssetLookupAsync()
        => await _http.GetFromJsonAsync<List<FixedAssetLookupDto>>("api/Finance/Activities/FixedAssets/GetLookup") ?? new();
    #endregion


    #region GetByIdFixedAssetAsync
    public async Task<FixedAssetDto> GetByIdFixedAssetAsync(int faCode)
    {
        var res = await _http.GetAsync($"api/Finance/Activities/FixedAssets/{faCode}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<FixedAssetDto>();

        return response ?? new FixedAssetDto();
    }
    #endregion


    #region CreateFixedAssetAsync
    public async Task<CommonResponse> CreateFixedAssetAsync(CreateFixedAssetDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Finance/Activities/FixedAssets", dto);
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

    #region UpdateFixedAssetAsync
    public async Task<CommonResponse> UpdateFixedAssetAsync(int faCode, UpdateFixedAssetDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Finance/Activities/FixedAssets/{faCode}", dto);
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

    #region DeleteFixedAssetAsync
    public async Task<CommonResponse> DeleteFixedAssetAsync(int faCode)
    {
        var res = await _http.DeleteAsync($"api/Finance/Activities/FixedAssets/{faCode}");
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
}