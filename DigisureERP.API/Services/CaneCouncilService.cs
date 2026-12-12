using System.Globalization;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.Interfaces.Finance.Activities;
using DigisureERP.Application.Interfaces.Material.Master;
using Microsoft.Extensions.Configuration;

namespace DigisureERP.API.Services;

public class CaneCouncilService
{
    private readonly ICaneCouncilRepository _repo;
    private readonly IEnquiryConfigurationRepository _enqrepo;
    private readonly HttpClient _http;
    private readonly string _apiUsername, _apiPassword, _apiEndpoint;

    private static readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true  
    };

    public CaneCouncilService(ICaneCouncilRepository repo, IEnquiryConfigurationRepository enqrepo,
        IHttpClientFactory httpFactory, IConfiguration config)
    {
        _repo = repo;
        _enqrepo = enqrepo;
        _http = httpFactory.CreateClient("CaneApi");
        _apiEndpoint = config["CaneApi:Endpoint"] ?? "http://45.249.132.70:56/ErpReports/ErpReports.aspx";
        _apiUsername = config["CaneApi:Username"] ?? "Erp_Meerganj";
        _apiPassword = config["CaneApi:Password"] ?? string.Empty;
    }

    public async Task<CaneCouncilFetchResultDto> FetchAsync(CaneCouncilFetchRequestDto req)
    {
        using var response = await CallCaneApiAsync(new
        { req = "CouncilComisionData", fromdate = req.FromDate, todate = req.ToDate, season = req.Season });

        if (!response.IsSuccessStatusCode)
            return new() { Success = false, Message = $"Cane API returned HTTP {(int)response.StatusCode}." };

        var result = await response.Content.ReadFromJsonAsync<CaneCouncilFetchResultDto>(_json)
                     ?? new() { Success = false, Message = "Empty response from Cane." };

        result.Total = result.Data.Sum(x => Math.Round(x.ComValue, 2, MidpointRounding.AwayFromZero));
        result.TotalQty = result.Data.Sum(x => x.CaneQty);
        result.TotalTds = result.Data.Sum(x => x.TdsValue);
        return result;
    }
    public async Task<CanePurchasePostResultDto> PostAsync(CaneCouncilPostRequestDto dto, string userCode)
    {
        var cfg = (await _enqrepo.GetAllAsync()).Where(x => x.IsActive).OrderByDescending(x => x.Id).FirstOrDefault();
        var councilAc = cfg?.CouncilAccountCode?.Trim();
        if (string.IsNullOrWhiteSpace(councilAc))
            return PostFail("Council commission account code is not set in Enquiry Configuration.");

        var dataPeriod = await _repo.GetDataPeriodAsync();
        var lines = new List<CanePurchaseVoucherLineJson>();

        foreach (var l in dto.Lines)
        {
            var narr1 = Truncate($"Qty: {l.CaneQty:N2} | {dto.FromDate} to {dto.ToDate}", 50);
            var narr2 = Truncate(l.SocName, 50);
            var tdsN1 = Truncate($"TDS {l.TdsRate:P0} | {dto.FromDate} to {dto.ToDate}", 50);

            // Dr council account (config), Cr CC007
            lines.Add(new()
            { 
                AcCode = councilAc,
                Amount = l.ComValue,
                Qty = 0, 
                DbCr = false, 
                Narr1 = narr1,
                Narr2 = narr2 
            });
            lines.Add(new()
            {
                AcCode = l.ComSapCode,
                Amount = l.ComValue, 
                Qty = l.CaneQty, 
                DbCr = true,
                Narr1 = narr1,
                Narr2 = narr2 
            });
            // Dr CC007 (TDS), Cr TB038
            if (l.TdsValue > 0)
            {
                lines.Add(new() 
                { 
                    AcCode = l.ComSapCode, 
                    Amount = l.TdsValue,
                    Qty = l.CaneQty, 
                    DbCr = false, 
                    Narr1 = tdsN1,
                    Narr2 = narr2 
                });
                lines.Add(new()
                { 
                    AcCode = l.TdsSapCode,
                    Amount = l.TdsValue,
                    Qty = l.CaneQty,
                    DbCr = true, 
                    Narr1 = tdsN1, 
                    Narr2 = narr2
                });
            }
        }
        var narration = string.IsNullOrWhiteSpace(dto.Narration)
            ? $"Council Commission {dto.FromDate} to {dto.ToDate} Season {dto.Season}" : dto.Narration;

        var result = await _repo.PostVoucherAsync(dataPeriod, dto.VoucherDate, userCode, narration,
                                                  JsonSerializer.Serialize(lines, _json));
        if (!result.Success) return result;

        result.LockMessage = await LockCaneDataAsync(dto.FromDate, dto.ToDate, dto.Season, result.VoucherNumber.ToString());
        return result;
    }
    private async Task<string> LockCaneDataAsync(string from, string to, int season, string refNo)
    {
        try
        {
            using var response = await CallCaneApiAsync(
                new { req = "CouncilComisionData_Lock", fromdate = from, todate = to, season, refNo });
            if (!response.IsSuccessStatusCode)
                return $"Lock failed: HTTP {(int)response.StatusCode}";

            using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
            var root = doc.RootElement;
            var ok = root.TryGetProperty("success", out var s) && s.GetBoolean();
            var msg = root.TryGetProperty("message", out var m) ? m.GetString() : null;
            return ok ? (msg ?? "Locked.") : $"Lock failed: {msg}";
        }
        catch (Exception ex) { return $"Lock call failed: {ex.Message}"; }
    }

    private async Task<HttpResponseMessage> CallCaneApiAsync(object body)
    {
        var content = new StringContent(JsonSerializer.Serialize(body, _json), Encoding.UTF8, "application/json");
        var request = new HttpRequestMessage(HttpMethod.Post, _apiEndpoint) { Content = content };
        request.Headers.Add("X-Api-Username", _apiUsername);
        request.Headers.Add("X-Api-Password", _apiPassword);
        return await _http.SendAsync(request);
    }

    private static string Truncate(string? s, int max)
    {
        s = (s ?? "").Trim();
        return s.Length <= max ? s : s[..max];
    }
    private static CanePurchasePostResultDto PostFail(string msg) => new() { Success = false, Message = msg };
}