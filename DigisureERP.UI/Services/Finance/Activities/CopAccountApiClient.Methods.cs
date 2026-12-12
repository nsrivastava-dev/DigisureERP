using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Domain.Entities;

namespace DigisureERP.UI.Services;

public partial class DigisureERPApiClient
{

    #region GetCopAccountsPdfAsync

    public async Task<byte[]> GetCopAccountsPdfAsync()
        => await _http.GetByteArrayAsync(
            "api/Finance/Activities/CopAccounts/ReportPdf");

    #endregion

    #region GetCopAccountsExcelAsync

    public async Task<byte[]> GetCopAccountsExcelAsync()
        => await _http.GetByteArrayAsync(
            "api/Finance/Activities/CopAccounts/ReportExcel");

    #endregion

    #region GetCopAccountsAsync

    public async Task<List<CopAccountDto>> GetCopAccountsAsync()
        => await _http.GetFromJsonAsync<List<CopAccountDto>>(
               "api/Finance/Activities/CopAccounts")
           ?? new List<CopAccountDto>();

    #endregion


    #region GetByIdCopAccountAsync
    public async Task<CopAccountDto> GetByIdCopAccountAsync(short caCop, string caAcCode)
    {
        var res = await _http.GetAsync($"api/Finance/Activities/CopAccounts/{caCop}/{Uri.EscapeDataString(caAcCode)}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<CopAccountDto>();

        return response ?? new CopAccountDto();
    }
    #endregion


    #region CreateCopAccountAsync

    public async Task<CommonResponse> CreateCopAccountAsync(CreateCopAccountDto dto)
    {
        var res = await _http.PostAsJsonAsync(
            "api/Finance/Activities/CopAccounts",
            dto);

        res.EnsureSuccessStatusCode();

        return await res.Content.ReadFromJsonAsync<CommonResponse>()
               ?? new CommonResponse
               {
                   Success = false,
                   Message = "Empty response received from API.",
                   Code = "505"
               };
    }

    #endregion

    #region UpdateCopAccountAsync

    public async Task<CommonResponse> UpdateCopAccountAsync(short caCop, string caAcCode, UpdateCopAccountDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Finance/Activities/CopAccounts/{caCop}/{Uri.EscapeDataString(caAcCode)}", dto);
        res.EnsureSuccessStatusCode();

        return await res.Content.ReadFromJsonAsync<CommonResponse>()
               ?? new CommonResponse
               {
                   Success = false,
                   Message = "Empty response received from API.",
                   Code = "505"
               };
    }

    #endregion

    #region DeleteCopAccountAsync

    public async Task<CommonResponse> DeleteCopAccountAsync(short caCop, string caAcCode)
    {
        var res = await _http.DeleteAsync(
            $"api/Finance/Activities/CopAccounts/{caCop}/{Uri.EscapeDataString(caAcCode)}");

        res.EnsureSuccessStatusCode();

        return await res.Content.ReadFromJsonAsync<CommonResponse>()
               ?? new CommonResponse
               {
                   Success = false,
                   Message = "Empty response received from API.",
                   Code = "505"
               };
    }

    #endregion
}
