using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;

namespace DigisureERP.UI.Services;

public partial class DigisureERPApiClient
{
    #region GetBankChequesPdfAsync
    public async Task<byte[]> GetBankChequesPdfAsync()
        => await _http.GetByteArrayAsync("api/Finance/Activities/BankCheque/ReportPdf");

    #endregion

    #region GetBankChequesExcelAsync

    public async Task<byte[]> GetBankChequesExcelAsync()
        => await _http.GetByteArrayAsync("api/Finance/Activities/BankCheque/ReportExcel");

    #endregion

    #region GetBankChequesAsync

    public async Task<List<BankChequeDto>> GetBankChequesAsync()
    {
        return await _http.GetFromJsonAsync<List<BankChequeDto>>("api/Finance/Activities/BankCheque")
               ?? new List<BankChequeDto>();
    }

    #endregion


    #region GetByIdBankChequesAsync
    public async Task<BankChequeDto> GetByIdBankChequesAsync(int bcBank, string bcCheque)
    {
        var res = await _http.GetAsync($"api/Finance/Activities/BankCheque/{bcBank}/{Uri.EscapeDataString(bcCheque)}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<BankChequeDto>();

        return response ?? new BankChequeDto();
    }
    #endregion


    #region CreateBankChequeAsync

    public async Task<CommonResponse> CreateBankChequeAsync(CreateBankChequeDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Finance/Activities/BankCheque", dto);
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

    #region UpdateBankChequeAsync

    public async Task<CommonResponse> UpdateBankChequeAsync(int bcBank, string bcCheque, UpdateBankChequeDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Finance/Activities/BankCheque/{bcBank}/{Uri.EscapeDataString(bcCheque)}", dto);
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

    #region DeleteBankChequeAsync

    public async Task<CommonResponse> DeleteBankChequeAsync(int bcBank, string bcCheque)
    {
        var res = await _http.DeleteAsync($"api/Finance/Activities/BankCheque/{bcBank}/{Uri.EscapeDataString(bcCheque)}");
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

