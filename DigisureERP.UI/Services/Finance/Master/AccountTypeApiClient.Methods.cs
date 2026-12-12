using System.Net.Http.Json;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Domain.Entities;

namespace DigisureERP.UI.Services;

public partial class DigisureERPApiClient
{
    #region GetAccountTypePdfAsync
    public async Task<byte[]> GetAccountTypePdfAsync()
        => await _http.GetByteArrayAsync("api/Finance/Master/AccountType/ReportPdf");

    #endregion

    #region GetAccountTypeExcelAsync

    public async Task<byte[]> GetAccountTypeExcelAsync()
        => await _http.GetByteArrayAsync("api/Finance/Master/AccountType/ReportExcel");

    #endregion

    #region GetAccountTypesAsync
    public async Task<List<AccountTypeDto>> GetAccountTypesAsync()
        => await _http.GetFromJsonAsync<List<AccountTypeDto>>("api/Finance/Master/AccountType") ?? new();

    #endregion

    #region getByIdAccountType
    public async Task<AccountTypeDto> GetByIdAccountTypeAsync(short id)
    {
        var res = await _http.GetAsync($"api/Finance/Master/AccountType/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<AccountTypeDto>();

        return response ?? new AccountTypeDto();
    }
    #endregion

    #region CreateAccountTypeAsync
    public async Task<CommonResponse> CreateAccountTypeAsync(CreateAccountTypeDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Finance/Master/AccountType", dto);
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

    #region UpdateAccountTypeAsync
    public async Task<CommonResponse> UpdateAccountTypeAsync(short id, UpdateAccountTypeDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/Finance/Master/AccountType/{id}", dto);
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

    #region DeleteAccountTypeAsync

    public async Task<List<CheckChildRecordsResultDto>> DeleteAccountTypeAsync(short id)
    {
        var res = await _http.DeleteAsync($"api/Finance/Master/AccountType/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();

        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetAccountTypesLookupAsync
    public async Task<List<AccountTypeLookupDto>> GetAccountTypesLookupAsync()
        => await _http.GetFromJsonAsync<List<AccountTypeLookupDto>>("api/Finance/Master/AccountType/GetLookup") ?? new();
    #endregion
}
