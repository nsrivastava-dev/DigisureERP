using System.Net.Http.Json;
using System.Text.Json;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Domain.Entities;

//==============================UI@Services@ApiClient=========================
//== AUTHOR NAME : Raja
//== CREATE DATE : 28 Sep 2026
//== Finance Voucher Entry API Client Methods
//============================================================================
namespace DigisureERP.UI.Services;

public partial class DigisureERPApiClient
{
    private const string VoucherEntryBase = "api/Finance/Activities/VoucherEntry";

    #region GetVoucherTypes
    public async Task<List<VoucherEntryTypeLookupDto>> GetVoucherEntryTypesAsync(int? nature = null)
    {
        var url = nature.HasValue ? $"{VoucherEntryBase}/VoucherTypes?nature={nature}" : $"{VoucherEntryBase}/VoucherTypes";
        return await _http.GetFromJsonAsync<List<VoucherEntryTypeLookupDto>>(url) ?? new();
    }
    #endregion

    #region GetTransactionTypes
    public async Task<List<VoucherEntryTransactionTypeLookupDto>> GetVoucherEntryTransactionTypesAsync(string? voucherType = null)
    {
        var url = voucherType is null ? $"{VoucherEntryBase}/TransactionTypes" : $"{VoucherEntryBase}/TransactionTypes?voucherType={Uri.EscapeDataString(voucherType)}";
        return await _http.GetFromJsonAsync<List<VoucherEntryTransactionTypeLookupDto>>(url) ?? new();
    }
    #endregion

    #region GetBankAccounts
    public async Task<List<VoucherEntryBankAccountLookupDto>> GetVoucherEntryBankAccountsAsync()
        => await _http.GetFromJsonAsync<List<VoucherEntryBankAccountLookupDto>>($"{VoucherEntryBase}/BankAccounts") ?? new();
    #endregion

    #region GetCashAccounts
    public async Task<List<VoucherEntryCashAccountLookupDto>> GetVoucherEntryCashAccountsAsync()
        => await _http.GetFromJsonAsync<List<VoucherEntryCashAccountLookupDto>>($"{VoucherEntryBase}/CashAccounts") ?? new();
    #endregion

    #region SearchAccounts

    public async Task<List<VoucherEntryAccountLookupDto>>
        SearchVoucherEntryAccountsAsync(
            string? query,
            int maxResults = 30,
            bool salesPartyOnly = false)
    {

        query = query?.Trim() ?? string.Empty;

        var url =
            $"{VoucherEntryBase}/SearchAccounts" +
            $"?query={Uri.EscapeDataString(query)}" +
            $"&maxResults={maxResults}" +
            $"&salesPartyOnly={salesPartyOnly.ToString().ToLowerInvariant()}";

        return await _http.GetFromJsonAsync<List<VoucherEntryAccountLookupDto>>(url)
               ?? new();
    }
    #endregion

    #region GetCostCentres
    public async Task<List<VoucherEntryCostCentreLookupDto>> GetVoucherEntryCostCentresAsync()
        => await _http.GetFromJsonAsync<List<VoucherEntryCostCentreLookupDto>>($"{VoucherEntryBase}/CostCentres") ?? new();
    #endregion

    #region GetControlSettings
    public async Task<VoucherEntryControlSettingsDto?> GetVoucherEntryControlSettingsAsync()
        => await _http.GetFromJsonAsync<VoucherEntryControlSettingsDto>($"{VoucherEntryBase}/ControlSettings");
    #endregion

    #region GetNextVoucherNumber
    public async Task<VoucherEntryNextNumberDto?> GetVoucherEntryNextNumberAsync(string voucherType, DateTime date)
        => await _http.GetFromJsonAsync<VoucherEntryNextNumberDto>($"{VoucherEntryBase}/NextVoucherNumber?voucherType={Uri.EscapeDataString(voucherType)}&date={date:yyyy-MM-dd}");
    #endregion

    #region GetAccountBalance
    public async Task<VoucherEntryBalanceDto?> GetVoucherEntryAccountBalanceAsync(string accountCode)
        => await _http.GetFromJsonAsync<VoucherEntryBalanceDto>($"{VoucherEntryBase}/AccountBalance?accountCode={Uri.EscapeDataString(accountCode)}");
    #endregion

    #region GetPartyChequeName
    public async Task<string?> GetVoucherEntryPartyChequeNameAsync(string accountCode)
    {
        var url =
            $"{VoucherEntryBase}/PartyChequeName?accountCode={Uri.EscapeDataString(accountCode)}";

        var result = await _http.GetFromJsonAsync<JsonElement>(url);

        if (result.ValueKind == JsonValueKind.Object)
        {
            if (result.TryGetProperty("chequeName", out var name) ||
                result.TryGetProperty("ChequeName", out name))
            {
                return name.ValueKind is JsonValueKind.Null
                    or JsonValueKind.Undefined
                    ? null
                    : name.ToString();
            }
        }

        // Handle API response that returns a plain JSON string
        if (result.ValueKind == JsonValueKind.String)
            return result.GetString();

        return null;
    }
#endregion

    #region GetOutstandingBills
    public async Task<List<VoucherEntryOutstandingBillDto>> GetVoucherEntryOutstandingBillsAsync(
        string accountCode, string? voucherType = null, int? voucherNumber = null)
    {
        var url = $"{VoucherEntryBase}/OutstandingBills?accountCode={Uri.EscapeDataString(accountCode)}";
        if (voucherType != null) url += $"&voucherType={Uri.EscapeDataString(voucherType)}";
        if (voucherNumber.HasValue) url += $"&voucherNumber={voucherNumber.Value}";
        return await _http.GetFromJsonAsync<List<VoucherEntryOutstandingBillDto>>(url) ?? new();
    }
    #endregion

    #region GetPartyTdsInfo
    public async Task<VoucherEntryPartyTdsInfoDto?> GetVoucherEntryPartyTdsInfoAsync(string accountCode)
        => await _http.GetFromJsonAsync<VoucherEntryPartyTdsInfoDto>(
            $"{VoucherEntryBase}/PartyTdsInfo?accountCode={Uri.EscapeDataString(accountCode)}");
    #endregion

    #region GetVoucher
    public async Task<VoucherEntryDisplayDto?> GetVoucherEntryDisplayAsync(
       string voucherType,
       int voucherNumber,
       short? dataPeriod = null)
    {
        var url = $"{VoucherEntryBase}/{Uri.EscapeDataString(voucherType)}/{voucherNumber}"
                  + (dataPeriod.HasValue ? $"?dataPeriod={dataPeriod.Value}" : "");

        var response = await _http.GetAsync(url);
        var responseText = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(
                $"GetVoucherEntryDisplay API Error: {(int)response.StatusCode} " +
                $"{response.ReasonPhrase}. Response: {responseText}");
        }

        return System.Text.Json.JsonSerializer.Deserialize<VoucherEntryDisplayDto>(
            responseText,
            new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
    }
    #endregion

    #region Validate
    public async Task<VoucherEntryValidationResultDto> ValidateVoucherEntryAsync(VoucherEntrySubmissionDto dto)
    {
        var res = await _http.PostAsJsonAsync($"{VoucherEntryBase}/Validate", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<VoucherEntryValidationResultDto>()
            ?? new VoucherEntryValidationResultDto { IsValid = false };
    }
    #endregion

    #region Save
    public async Task<VoucherEntrySaveResultDto> SaveVoucherEntryAsync(VoucherEntrySubmissionDto dto)
    {
        var res = await _http.PostAsJsonAsync($"{VoucherEntryBase}/Save", dto);
        return await res.Content.ReadFromJsonAsync<VoucherEntrySaveResultDto>()
            ?? new VoucherEntrySaveResultDto { Success = false, Message = "Empty response from API." };
    }
    #endregion
    #region GenerateSalesReceipt
    public async Task<CommonResponse> GenerateVoucherEntrySalesReceiptAsync(
        string voucherType, int voucherNumber, short dataPeriod, SalePaymentReceiptCreateDto dto)
    {
        var res = await _http.PostAsJsonAsync(
            $"{VoucherEntryBase}/GenerateSalesReceipt/{Uri.EscapeDataString(voucherType)}/{voucherNumber}/{dataPeriod}",
            dto);

        res.EnsureSuccessStatusCode();

        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response from API.", Code = "505" };
    }
    #endregion
}
