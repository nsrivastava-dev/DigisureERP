using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Domain.Entities;

namespace DigisureERP.UI.Services;

public partial class DigisureERPApiClient
{
    #region GetFixedAssetSalePdfAsync
    public async Task<byte[]> GetFixedAssetSalePdfAsync()
        => await _http.GetByteArrayAsync("api/Finance/Activities/FixedAssetSale/ReportPdf");
    #endregion

    #region GetFixedAssetSaleExcelAsync
    public async Task<byte[]> GetFixedAssetSaleExcelAsync()
        => await _http.GetByteArrayAsync("api/Finance/Activities/FixedAssetSale/ReportExcel");
    #endregion

    #region GetFixedAssetSalesAsync
    public async Task<List<FixedAssetSaleDto>> GetFixedAssetSalesAsync()
        => await _http.GetFromJsonAsync<List<FixedAssetSaleDto>>("api/Finance/Activities/FixedAssetSale") ?? new();
    #endregion


    #region GetByIdFixedAssetSaleAsync
    public async Task<FixedAssetSaleDto> GetByIdFixedAssetSaleAsync(int fsCode, DateTime fsDate)
    {
        var res = await _http.GetAsync($"api/Finance/Activities/FixedAssetSale/{fsCode}/{fsDate:yyyy-MM-dd}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<FixedAssetSaleDto>();

        return response ?? new FixedAssetSaleDto();
    }
    #endregion


    #region CreateFixedAssetSaleAsync
    public async Task<CommonResponse> CreateFixedAssetSaleAsync(CreateFixedAssetSaleDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Finance/Activities/FixedAssetSale", dto);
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

    #region UpdateFixedAssetSaleAsync
    public async Task<CommonResponse> UpdateFixedAssetSaleAsync(int fsCode, DateTime fsDate, UpdateFixedAssetSaleDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Finance/Activities/FixedAssetSale/{fsCode}/{fsDate:yyyy-MM-dd}", dto);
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

    #region DeleteFixedAssetSaleAsync
    public async Task<CommonResponse> DeleteFixedAssetSaleAsync(int fsCode, DateTime fsDate)
    {
        var res = await _http.DeleteAsync($"api/Finance/Activities/FixedAssetSale/{fsCode}/{fsDate:yyyy-MM-dd}");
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
