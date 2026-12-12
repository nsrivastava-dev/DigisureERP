using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Domain.Entities;

namespace DigisureERP.UI.Services;

public partial class DigisureERPApiClient
{
    #region GetFixedAssetAdditionPdfAsync
    public async Task<byte[]> GetFixedAssetAdditionPdfAsync()
        => await _http.GetByteArrayAsync("api/Finance/Activities/FixedAssetAddition/ReportPdf");
    #endregion

    #region GetFixedAssetAdditionExcelAsync
    public async Task<byte[]> GetFixedAssetAdditionExcelAsync()
        => await _http.GetByteArrayAsync("api/Finance/Activities/FixedAssetAddition/ReportExcel");
    #endregion

    #region GetFixedAssetAdditionsAsync
    public async Task<List<FixedAssetAdditionDto>> GetFixedAssetAdditionsAsync()
        => await _http.GetFromJsonAsync<List<FixedAssetAdditionDto>>("api/Finance/Activities/FixedAssetAddition") ?? new();
    #endregion


    #region GetByIdFixedAssetAdditionAsync
    public async Task<FixedAssetAdditionDto> GetByIdFixedAssetAdditionAsync(int ftCode, DateTime ftDate)
    {
        var res = await _http.GetAsync($"api/Finance/Activities/FixedAssetAddition/{ftCode}/{ftDate:yyyy-MM-dd}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<FixedAssetAdditionDto>();

        return response ?? new FixedAssetAdditionDto();
    }
    #endregion


    #region CreateFixedAssetAdditionAsync
    public async Task<CommonResponse> CreateFixedAssetAdditionAsync(CreateFixedAssetAdditionDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Finance/Activities/FixedAssetAddition", dto);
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

    #region UpdateFixedAssetAdditionAsync
    public async Task<CommonResponse> UpdateFixedAssetAdditionAsync(int ftCode, DateTime ftDate, UpdateFixedAssetAdditionDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Finance/Activities/FixedAssetAddition/{ftCode}/{ftDate:yyyy-MM-dd}", dto);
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

    #region DeleteFixedAssetAdditionAsync
    public async Task<CommonResponse> DeleteFixedAssetAdditionAsync(int ftCode, DateTime ftDate)
    {
        var res = await _http.DeleteAsync($"api/Finance/Activities/FixedAssetAddition/{ftCode}/{ftDate:yyyy-MM-dd}");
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
