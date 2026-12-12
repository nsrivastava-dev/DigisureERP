using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Domain.Entities;

namespace DigisureERP.UI.Services;

public partial class DigisureERPApiClient
{
    #region BankRecoAutoProcessAsync
    public async Task<CommonResponse> BankRecoAutoProcessAsync(BankRecoAutoProcessDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Finance/Activities/BankReconciliation/AutoProcess", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
               ?? new CommonResponse { Success = false, Message = "Empty response.", Code = "505" };
    }
    #endregion

    #region BankRecoGetVouchersAsync
    public async Task<List<BankRecoVoucherRow>> BankRecoGetVouchersAsync(BankRecoGetVouchersDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Finance/Activities/BankReconciliation/GetVouchers", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<List<BankRecoVoucherRow>>() ?? new();
    }
    #endregion

    #region BankRecoGetBankStatementsAsync
    public async Task<List<BankRecoBsRow>> BankRecoGetBankStatementsAsync(BankRecoGetBankStatementsDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Finance/Activities/BankReconciliation/GetBankStatements", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<List<BankRecoBsRow>>() ?? new();
    }
    #endregion

    #region BankRecoManualTagAsync
    public async Task<CommonResponse> BankRecoManualTagAsync(BankRecoManualTagDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Finance/Activities/BankReconciliation/ManualTag", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
               ?? new CommonResponse { Success = false, Message = "Empty response.", Code = "505" };
    }
    #endregion

    #region BankRecoGetStatementAsync
    public async Task<BankRecoStatementResult> BankRecoGetStatementAsync(BankRecoStatementDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/Finance/Activities/BankReconciliation/GetStatement", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<BankRecoStatementResult>() ?? new();
    }
    #endregion
}
