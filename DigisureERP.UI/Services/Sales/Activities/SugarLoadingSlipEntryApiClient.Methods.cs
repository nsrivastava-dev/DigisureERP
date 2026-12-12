using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Domain.Entities;

//==============================UI@Services===================================
//== AUTHOR NAME : GAURAV SHUKLA
//== CREATE DATE : 16 Oct 2026
//============================================================================
// NOTE: SalesApiClient ka partial hai, isliye namespace Sales.Master hi rakha hai
//       (UI controller wahi namespace use karta hai). `_http` = SalesApiClient ka HttpClient field.
namespace DigisureERP.UI.Services.Sales.Master;

public partial class SalesApiClient
{
    #region Sugar Loading Slip

    private const string SlipBase = "api/sales/activities/sugar-loading-slip";

    private static readonly JsonSerializerOptions SlipJson = new(JsonSerializerDefaults.Web);

    #region GetSugarLoadingSlipsAsync

    public async Task<List<SugarLoadingSlipListItemDto>> GetSugarLoadingSlipsAsync(SugarLoadingSlipListFilterDto filter)
        => await SlipGetAsync<List<SugarLoadingSlipListItemDto>>($"{SlipBase}?{SlipQuery(filter)}")
           ?? new List<SugarLoadingSlipListItemDto>();

    #endregion

    #region GetSugarLoadingSlipByIdAsync

    public async Task<SugarLoadingSlipDto?> GetSugarLoadingSlipByIdAsync(int productCode, long id)
        => await SlipGetAsync<SugarLoadingSlipDto>($"{SlipBase}/{productCode}/{id}", nullOn404: true);

    #endregion

    #region GetNextSugarLoadingSlipNumberAsync

    public async Task<long> GetNextSugarLoadingSlipNumberAsync(int productCode)
    {
        var res = await SlipGetAsync<JsonElement>($"{SlipBase}/next-number?productCode={productCode}");
        return res.GetProperty("nextNumber").GetInt64();
    }

    #endregion

    #region GetSugarLoadingSlipPaymentReceiptLookupAsync

    public async Task<SugarLoadingSlipPaymentReceiptLookupDto?> GetSugarLoadingSlipPaymentReceiptLookupAsync(
        int productCode, long paymentReceiptNo, int paymentReceiptDataPeriod)
        => await SlipGetAsync<SugarLoadingSlipPaymentReceiptLookupDto>(
            $"{SlipBase}/lookup/payment-receipt?productCode={productCode}" +
            $"&paymentReceiptNo={paymentReceiptNo}&paymentReceiptDataPeriod={paymentReceiptDataPeriod}",
            nullOn404: true);

    #endregion

    #region GetSugarLoadingSlipDealLookupAsync

    public async Task<SugarLoadingSlipDealLookupDto?> GetSugarLoadingSlipDealLookupAsync(long dealNo)
        => await SlipGetAsync<SugarLoadingSlipDealLookupDto>(
            $"{SlipBase}/lookup/deal?dealNo={dealNo}", nullOn404: true);

    #endregion

    #region GetSugarLoadingSlipDutiesAsync

    public async Task<List<SugarLoadingSlipDutyMasterDto>> GetSugarLoadingSlipDutiesAsync(
        int productCode, int saleType, int taxType)
        => await SlipGetAsync<List<SugarLoadingSlipDutyMasterDto>>(
            $"{SlipBase}/duties?productCode={productCode}&saleType={saleType}&taxType={taxType}")
           ?? new List<SugarLoadingSlipDutyMasterDto>();

    #endregion

    #region Lookups (parties / stocks)

    public async Task<List<SugarLoadingSlipLookupDto>> GetSugarLoadingSlipPartiesAsync()
        => await SlipGetAsync<List<SugarLoadingSlipLookupDto>>($"{SlipBase}/lookup/parties")
           ?? new List<SugarLoadingSlipLookupDto>();

    public async Task<List<SugarLoadingSlipLookupDto>> GetSugarLoadingSlipStocksAsync(int productCode, int? gradeCode)
        => await SlipGetAsync<List<SugarLoadingSlipLookupDto>>(
            $"{SlipBase}/lookup/stocks?productCode={productCode}" + (gradeCode.HasValue ? $"&gradeCode={gradeCode.Value}" : ""))
           ?? new List<SugarLoadingSlipLookupDto>();

    #endregion

    #region CreateSugarLoadingSlipAsync

    public async Task<CommonResponse> CreateSugarLoadingSlipAsync(SugarLoadingSlipCreateDto dto)
    {
        var resp = await _http.PostAsJsonAsync(SlipBase, dto, SlipJson);
        await SlipEnsureAsync(resp);
        return await resp.Content.ReadFromJsonAsync<CommonResponse>(SlipJson) ?? new CommonResponse();
    }

    #endregion

    #region UpdateSugarLoadingSlipAsync

    public async Task<CommonResponse> UpdateSugarLoadingSlipAsync(
        int productCode, long id, SugarLoadingSlipUpdateDto dto)
    {
        var resp = await _http.PostAsJsonAsync($"{SlipBase}/{productCode}/{id}", dto, SlipJson);
        await SlipEnsureAsync(resp);
        return await resp.Content.ReadFromJsonAsync<CommonResponse>(SlipJson) ?? new CommonResponse();
    }

    #endregion

    #region DeleteSugarLoadingSlipAsync

    public async Task<CommonResponse> DeleteSugarLoadingSlipAsync(int productCode, long id)
    {
        var resp = await _http.DeleteAsync($"{SlipBase}/{productCode}/{id}");
        await SlipEnsureAsync(resp);
        return await resp.Content.ReadFromJsonAsync<CommonResponse>(SlipJson) ?? new CommonResponse();
    }

    #endregion

    #region Slip Helpers

    private async Task<T?> SlipGetAsync<T>(string url, bool nullOn404 = false)
    {
        var resp = await _http.GetAsync(url);

        if (nullOn404 && resp.StatusCode == HttpStatusCode.NotFound)
            return default;

        await SlipEnsureAsync(resp);
        return await resp.Content.ReadFromJsonAsync<T>(SlipJson);
    }

    // Non-success par API ka message exception bana do, UI controller usse BadRequest(error) bana deta hai
    private static async Task SlipEnsureAsync(HttpResponseMessage resp)
    {
        if (resp.IsSuccessStatusCode) return;

        var body = await resp.Content.ReadAsStringAsync();
        throw new Exception(string.IsNullOrWhiteSpace(body)
            ? $"API error {(int)resp.StatusCode}"
            : body);
    }

    private static string SlipQuery(SugarLoadingSlipListFilterDto f)
    {
        var q = new List<string>
        {
            $"ProductCode={f.ProductCode}",
            $"PageNumber={f.PageNumber}",
            $"PageSize={f.PageSize}"
        };

        if (f.DateFrom.HasValue) q.Add($"DateFrom={f.DateFrom.Value:yyyy-MM-dd}");
        if (f.DateTo.HasValue) q.Add($"DateTo={f.DateTo.Value:yyyy-MM-dd}");
        if (f.InvoiceNumber.HasValue) q.Add($"InvoiceNumber={f.InvoiceNumber.Value}");
        if (f.PartyCode.HasValue) q.Add($"PartyCode={f.PartyCode.Value}");
        if (!string.IsNullOrWhiteSpace(f.VehicleNo)) q.Add($"VehicleNo={Uri.EscapeDataString(f.VehicleNo)}");

        return string.Join("&", q);
    }

    #endregion

    #endregion
}
