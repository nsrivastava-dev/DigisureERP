using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;

namespace DigisureERP.UI.Services;

public partial class DigisureERPApiClient
{
    #region GetLedgerPdfAsync
    public async Task<byte[]> GetLedgerPdfAsync()
        => await _http.GetByteArrayAsync("api/Finance/Master/Ledger/ReportPdf");
    #endregion

    #region GetLedgerExcelAsync
    public async Task<byte[]> GetLedgerExcelAsync()
        => await _http.GetByteArrayAsync("api/Finance/Master/Ledger/ReportExcel");
    #endregion

    #region GetLedgersAsync
    public async Task<List<LedgerDto>> GetLedgersAsync()
        => await _http.GetFromJsonAsync<List<LedgerDto>>("api/Finance/Master/Ledger") ?? new();
    #endregion


    #region GetByIdLedgersAsync
    public async Task<LedgerDto> GetByIdLedgersAsync(string id)
    {
        var res = await _http.GetAsync($"api/Finance/Master/Ledger/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<LedgerDto>();

        return response ?? new LedgerDto();
    }
    #endregion

    #region CreateLedgerAsync
    public async Task<CommonResponse> CreateLedgerAsync(CreateLedgerDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Finance/Master/Ledger", dto);
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<CommonResponse>();
        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code ="505"
        }; 
    }
    #endregion

    #region UpdateLedgerAsync
    public async Task<CommonResponse> UpdateLedgerAsync(string id, UpdateLedgerDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Finance/Master/Ledger/{id}", dto);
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

    #region DeleteLedgerAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteLedgerAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/Finance/Master/Ledger/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();

        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetAccountsLookupAsync
    // Backs the "GL A/c" dropdown on the Ledger form.
    public async Task<List<AccountLookupDto>> GetAccountsLookupAsync()
        => await _http.GetFromJsonAsync<List<AccountLookupDto>>("api/Finance/Master/Ledger/AccountsLookup") ?? new();
    #endregion

    #region GetLedgersLookupAsync
    public async Task<List<LedgerLookupDto>> GetLedgersLookupAsync()
        => await _http.GetFromJsonAsync<List<LedgerLookupDto>>("api/Finance/Master/Ledger/GetLookup") ?? new();
    #endregion

}
