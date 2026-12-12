using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.DTOs.Material.Master;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME :Jaya Srivastava
//== CREATE DATE : 09 Jul 2026
//============================================================================
namespace DigisureERP.UI.Services.Finance.Master;
public partial class FinanceApiClient
{
    #region GetAccountsPdfAsync    
    public async Task<byte[]> GetAccountsPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/finance/master/accounts/ReportPdf");
    }
    #endregion

    #region GetAccountsExcelAsync    
    public async Task<byte[]> GetAccountsExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/finance/master/accounts/ReportExcel");
    }
    #endregion

    #region GetAccountsLookupAsync
    public async Task<List<Finance_AccountsLookupDto>> GetAccountsLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<Finance_AccountsLookupDto>>("api/finance/master/accounts/GetLookup")?? new List<Finance_AccountsLookupDto>();
    }
    #endregion

    #region GetAccountGroupLookupAsync
    public async Task<List<Finance_AccountGroupLookupDto>> GetAccountGroupLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<Finance_AccountGroupLookupDto>>("api/finance/master/accounts/GetAccountGroupLookup") ?? new List<Finance_AccountGroupLookupDto>();
    }
    #endregion

    #region GetAccountsAsync
    public async Task<List<Finance_AccountsDto>> GetAccountsAsync()
        => await _http.GetFromJsonAsync<List<Finance_AccountsDto>>("api/finance/master/accounts") ?? new();
    #endregion

    #region GetByIdAccounts
    public async Task<Finance_AccountsDto> GetByIdAccountsAsync(string id)
    {
        var res = await _http.GetAsync($"api/finance/master/accounts/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<Finance_AccountsDto>();

        return response ?? new Finance_AccountsDto();    
    }
    #endregion

    #region CreateAccountsAsync

    public async Task<DigisureERP.Domain.Entities.CommonResponse> CreateAccountsAsync(Finance_CreateAccountsDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/finance/master/accounts", dto);
        if (!res.IsSuccessStatusCode)
        {
            var errorBody = await res.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Create failed ({(int)res.StatusCode} {res.StatusCode}): {errorBody}");
        }
        var response = await res.Content.ReadFromJsonAsync<DigisureERP.Domain.Entities.CommonResponse>();
        return response ?? new DigisureERP.Domain.Entities.CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }

    #endregion

    #region UpdateAccountsAsync
    public async Task<DigisureERP.Domain.Entities.CommonResponse> UpdateAccountsAsync(string id, Finance_UpdateAccountsDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/finance/master/accounts/{id}", dto);
        if (!res.IsSuccessStatusCode)
        {
            var errorBody = await res.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Update failed ({(int)res.StatusCode} {res.StatusCode}): {errorBody}");
        }
        var response = await res.Content.ReadFromJsonAsync<DigisureERP.Domain.Entities.CommonResponse>();
        return response ?? new DigisureERP.Domain.Entities.CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }
    #endregion

    #region DeleteAccountsAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteAccountsAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/finance/master/accounts/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();

        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetAccountsDetail

    #endregion

    #region GetInvalidLedgerAccountsAsync
    public async Task<List<Finance_InvalidLedgerAccountDto>> GetInvalidLedgerAccountsAsync()
        => await _http.GetFromJsonAsync<List<Finance_InvalidLedgerAccountDto>>("api/finance/master/accounts/GetInvalidLedger") ?? new();
    #endregion

    #region FixInvalidLedgerAccountsAsync
    public async Task<Finance_FixInvalidLedgerResultDto> FixInvalidLedgerAccountsAsync()
    {
        var res = await _http.PostAsync("api/finance/master/accounts/FixInvalidLedger", null);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<Finance_FixInvalidLedgerResultDto>()
            ?? new Finance_FixInvalidLedgerResultDto { Success = false, Message = "Empty response." };
    }
    #endregion
}