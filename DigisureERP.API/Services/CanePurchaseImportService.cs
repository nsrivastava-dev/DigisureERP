using System.Text;
using System.Text.Json;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Application.Interfaces.Material.Master;
using Microsoft.Extensions.Configuration;

//==============================API@Services====================================
//== AUTHOR NAME : Raja
//== CREATE DATE : 31 Oct 2026
//== Calls Cane API, posts JV via repository, then locks Cane data
//============================================================================
namespace DigisureERP.API.Services;

public class CanePurchaseImportService
{
    private readonly ICanePurchaseImportRepository _repo;
    private readonly IEnquiryConfigurationRepository _enqrepo;
    private readonly HttpClient                    _http;
    private readonly string                        _apiUsername;
    private readonly string                        _apiPassword;
    private readonly string                        _apiEndpoint;

    private static readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web);

    public CanePurchaseImportService(
        ICanePurchaseImportRepository repo,
        IHttpClientFactory            httpFactory,
        IConfiguration                config,
        IEnquiryConfigurationRepository enqrepo)
    {
        _repo        = repo;
        _enqrepo = enqrepo;
        _http        = httpFactory.CreateClient("CaneApi");
        _apiEndpoint = config["CaneApi:Endpoint"]  ?? "http://45.249.132.70:56/ErpReports/ErpReports.aspx";
        _apiUsername = config["CaneApi:Username"]   ?? "Erp_Meerganj";
        _apiPassword = config["CaneApi:Password"]   ?? string.Empty;
    }

    // ── Step 1: Fetch daily purchase data from Cane API ──────────────────────
    public async Task<CanePurchaseFetchResultDto> FetchAsync(CanePurchaseFetchRequestDto req)
    {
        using var response = await CallCaneApiAsync(new { req = "DailyPurchaseData", purdate = req.PurDate, season = req.Season });

        if (!response.IsSuccessStatusCode)
            return FetchFail($"Cane API returned HTTP {(int)response.StatusCode}.");

        using var doc  = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        var root = doc.RootElement;

        var result = new CanePurchaseFetchResultDto
        {
            Success = root.TryGetProperty("success", out var s) && s.GetBoolean(),
            Locked  = root.TryGetProperty("locked",  out var l) && l.GetBoolean(),
            RefNo   = root.TryGetProperty("refNo",   out var r) ? r.GetString() : null,
            Message = root.TryGetProperty("message", out var m) ? m.GetString() : null,
            Count   = root.TryGetProperty("count",   out var c) ? c.GetInt32()  : 0,
        };

        if (root.TryGetProperty("data", out var data) && data.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in data.EnumerateArray())
            {
                result.Data.Add(new CanePurchaseLineDto
                {
                    Date     = item.TryGetProperty("date",     out var d)  ? d.GetString() ?? "" : "",
                    SapCode  = item.TryGetProperty("sap_code", out var sc) ? sc.GetString() ?? "" : "",
                    SocCd    = item.TryGetProperty("soc_Cd",   out var sd) ? sd.GetInt32()  : 0,
                    SocName  = item.TryGetProperty("soc_name", out var sn) ? sn.GetString() ?? "" : "",
                    DayQty   = item.TryGetProperty("dayqty",   out var dq) ? dq.GetDecimal() : 0,
                    DayValue = item.TryGetProperty("dayvalue", out var dv) ? dv.GetDecimal() : 0,
                });
            }
            result.Total    = result.Data.Sum(x => x.DayValue);
            result.TotalQty = result.Data.Sum(x => x.DayQty);
        }

        return result;
    }

    // ── Step 2: Post JV to ERP, then lock Cane data ──────────────────────────
    public async Task<CanePurchasePostResultDto> PostAsync(CanePurchasePostRequestDto dto, string userCode)
    {
        if (dto.Lines.Count == 0)
            return PostFail("No lines to post.");

        var total = dto.Lines.Sum(x => x.DayValue);
        if (total <= 0)
            return PostFail("Total amount must be greater than zero.");

        var dataPeriod = await _repo.GetDataPeriodAsync();

        // First line = debit ZE001 (DbCr=false=0=Debit), rest = credits (DbCr=true=1=Credit)
        //var lines = new List<CanePurchaseVoucherLineJson>
        //{
        //    new() { AcCode = "ZE001", Amount = total, Qty = 0, DbCr = false }
        //};


        //lines.AddRange(dto.Lines.Select(l => new CanePurchaseVoucherLineJson
        //{
        //    AcCode = l.SapCode,
        //    Amount = l.DayValue,
        //    Qty    = l.DayQty,
        //    DbCr   = true
        //}));

        var cfg = (await _enqrepo.GetAllAsync()).Where(x => x.IsActive).OrderByDescending(x => x.Id).FirstOrDefault();
        var debitAc = cfg?.CanePurchaseAccountCode?.Trim();
        if (string.IsNullOrWhiteSpace(debitAc))
            return PostFail("Cane Purchase account code is not set in Enquiry Configuration.");

        var lines = new List<CanePurchaseVoucherLineJson>();

        foreach (var l in dto.Lines)
        {
            var amt = Math.Round(l.DayValue, 2, MidpointRounding.AwayFromZero);
            if (amt == 0m) continue;

            // Date + Society-wise Quantity
            var narr1 = Truncate(
                $"Cane Purchase for {dto.PurDate:dd-MMM-yyyy} Qty: {l.DayQty:N2}",
                50
            );

            var narr2 = Truncate(l.SocName, 50);
            // Debit
            lines.Add(new()
            {
                AcCode = debitAc,
                Amount = amt,
                Qty = l.DayQty,
                DbCr = false,
                Narr1 = narr1,
                Narr2 = narr2
            });

            // Credit
            lines.Add(new()
            {
                AcCode = l.SapCode,
                Amount = amt,
                Qty = l.DayQty,
                DbCr = true,
                Narr1 = narr1,
                Narr2 = narr2
            });
        }

        if (lines.Count == 0)
            return PostFail("No lines with a non-zero amount to post.");

        var linesJson = JsonSerializer.Serialize(lines, _json);
        var narration = string.IsNullOrWhiteSpace(dto.Narration)
            ? $"Cane Purchase {dto.PurDate} Season {dto.Season}"
            : dto.Narration;

        var result = await _repo.PostVoucherAsync(dataPeriod, dto.VoucherDate, userCode, narration, linesJson);

        if (!result.Success)
            return result;

        result.LockMessage = await LockCaneDataAsync(dto.PurDate, dto.Season, result.VoucherNumber.ToString());
        return result;
    }
    private static string Truncate(string? s, int max)
    {
        s = (s ?? string.Empty).Trim();
        return s.Length <= max ? s : s[..max];
    }

    // ── Private helpers ───────────────────────────────────────────────────────
    private async Task<string> LockCaneDataAsync(string purDate, int season, string refNo)
    {
        try
        {
            using var response = await CallCaneApiAsync(
                new { req = "DailyPurchaseData_Lock", purdate = purDate, season, refNo });
            if (!response.IsSuccessStatusCode)
                return $"Lock failed: HTTP {(int)response.StatusCode}";

            using var doc  = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
            var root = doc.RootElement;
            return root.TryGetProperty("message", out var msg) ? msg.GetString() ?? "Locked." : "Locked.";
        }
        catch (Exception ex)
        {
            return $"Lock call failed: {ex.Message}";
        }
    }

    private async Task<HttpResponseMessage> CallCaneApiAsync(object body)
    {
        var json    = JsonSerializer.Serialize(body, _json);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var request = new HttpRequestMessage(HttpMethod.Post, _apiEndpoint) { Content = content };
        request.Headers.Add("X-Api-Username", _apiUsername);
        request.Headers.Add("X-Api-Password", _apiPassword);
        return await _http.SendAsync(request);
    } 

    private static CanePurchaseFetchResultDto FetchFail(string msg) => new() { Success = false, Message = msg };
    private static CanePurchasePostResultDto  PostFail(string msg)  => new() { Success = false, Message = msg };
}
