using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Domain.Entities;

namespace DigisureERP.UI.Services;

public partial class DigisureERPApiClient
{
    #region GetFixedAssetDetailPdfAsync
    public async Task<byte[]> GetFixedAssetDetailPdfAsync()
        => await _http.GetByteArrayAsync("api/Finance/Activities/FixedAssetDetail/ReportPdf");
    #endregion

    #region GetFixedAssetDetailExcelAsync
    public async Task<byte[]> GetFixedAssetDetailExcelAsync()
        => await _http.GetByteArrayAsync("api/Finance/Activities/FixedAssetDetail/ReportExcel");
    #endregion

    #region GetFixedAssetDetailsAsync
    public async Task<List<FixedAssetDetailDto>> GetFixedAssetDetailsAsync()
        => await _http.GetFromJsonAsync<List<FixedAssetDetailDto>>("api/Finance/Activities/FixedAssetDetail") ?? new();
    #endregion


    #region GetByIdFixedAssetDetailAsync
    public async Task<FixedAssetDetailDto> GetByIdFixedAssetDetailAsync(int fdCode, DateTime fdDate)
    {
        var res = await _http.GetAsync($"api/Finance/Activities/FixedAssetDetail/{fdCode}/{fdDate:yyyy-MM-dd}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<FixedAssetDetailDto>();

        return response ?? new FixedAssetDetailDto();
    }
    #endregion


    #region CreateFixedAssetDetailAsync
    public async Task<CommonResponse> CreateFixedAssetDetailAsync(CreateFixedAssetDetailDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Finance/Activities/FixedAssetDetail", dto);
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

    #region UpdateFixedAssetDetailAsync
    public async Task<CommonResponse> UpdateFixedAssetDetailAsync(int fdCode, DateTime fdDate, UpdateFixedAssetDetailDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Finance/Activities/FixedAssetDetail/{fdCode}/{fdDate:yyyy-MM-dd}", dto);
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

    #region DeleteFixedAssetDetailAsync
    public async Task<CommonResponse> DeleteFixedAssetDetailAsync(int fdCode, DateTime fdDate)
    {
        var res = await _http.DeleteAsync($"api/Finance/Activities/FixedAssetDetail/{fdCode}/{fdDate:yyyy-MM-dd}");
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