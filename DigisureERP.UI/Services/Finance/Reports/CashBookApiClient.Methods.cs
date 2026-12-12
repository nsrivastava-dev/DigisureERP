using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Finance.Reports;

namespace DigisureERP.UI.Services.Finance.Master;

public partial class FinanceApiClient
{
    #region GetCashBookAsync
    public async Task<CashBookResultDto> GetCashBookAsync(CashBookRequestDto dto)
    {
        var r = await _http.PostAsJsonAsync("api/Finance/Reports/CashBook/GetCashBook", dto);
        r.EnsureSuccessStatusCode();
        return await r.Content.ReadFromJsonAsync<CashBookResultDto>() ?? new CashBookResultDto();
    }
    #endregion

    #region GetCashBankBookAsync
    public async Task<CashBankBookResultDto> GetCashBankBookAsync(CashBankBookRequestDto dto)
    {
        var r = await _http.PostAsJsonAsync("api/Finance/Reports/CashBook/GetCashBankBook", dto);
        r.EnsureSuccessStatusCode();
        return await r.Content.ReadFromJsonAsync<CashBankBookResultDto>() ?? new CashBankBookResultDto();
    }
    #endregion
}
