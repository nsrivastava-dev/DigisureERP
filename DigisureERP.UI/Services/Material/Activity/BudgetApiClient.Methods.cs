using System.Net.Http.Json;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.DTOs.MATERIAL.Activity;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;
//==============================UI@Services===================================
//== AUTHOR NAME : Nitesh Srivastava
//== CREATE DATE : 27 Aug 2026
//============================================================================
namespace DigisureERP.UI.Services.Material.Master;
// Feature methods for "budget Entry" — partial extension of MaterialApiClient.
public partial class MaterialApiClient
{
    #region GetBudgetPdfAsync    
    public async Task<byte[]> GetBudgetPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/MATERIAL/Activity/budget/ReportPdf");
    }
    #endregion

    #region GetBudgetExcelAsync    
    public async Task<byte[]> GetBudgetExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/MATERIAL/Activity/budget/ReportExcel");
    }
    #endregion

    #region GetBudgetLookupAsync
    public async Task<List<Material_BudgetLookupDto>> GetBudgetLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<Material_BudgetLookupDto>>("api/MATERIAL/Activity/budget/GetLookup")?? new List<Material_BudgetLookupDto>();
    }
    #endregion

    #region GetBudgetAsync
    public async Task<List<Material_BudgetDto>> GetBudgetAsync()
        => await _http.GetFromJsonAsync<List<Material_BudgetDto>>("api/MATERIAL/Activity/budget") ?? new();
    #endregion

    #region CreateBudgetAsync

    public async Task<CommonResponse> CreateBudgetAsync(Material_CreateBudgetDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/MATERIAL/Activity/budget", dto);
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<CommonResponse>();
        //using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }

    #endregion

    #region UpdateBudgetAsync
    public async Task<CommonResponse> UpdateBudgetAsync(short bDataperiod, string bCcentre, int bHead, int bSeason, Material_UpdateBudgetDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/MATERIAL/Activity/budget/{bDataperiod}/{bCcentre}/{bHead}/{bSeason}", dto);
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<CommonResponse>();
        //using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }
    #endregion

    #region DeleteBudgetAsync
    public async Task<CommonResponse> DeleteBudgetAsync(short bDataperiod, string bCcentre, int bHead, int bSeason)
    {
        var res = await _http.DeleteAsync($"api/MATERIAL/Activity/budget/{bDataperiod}/{bCcentre}/{bHead}/{bSeason}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<CommonResponse>();
        //using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }
    #endregion



    #region GetBudgetByIdAsync
    public async Task<Material_BudgetDto> GetBudgetByIdAsync(short bDataperiod, string bCcentre, int bHead, int bSeason)
    {
        var res = await _http.GetAsync($"api/MATERIAL/Activity/budget/{bDataperiod}/{bCcentre}/{bHead}/{bSeason}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<Material_BudgetDto>();

        return response ?? new Material_BudgetDto();

    }
    #endregion


    #region GetBudgetDetail
    public async Task<Material_BudgetDto> GetBudgetEntryByIdAsync(string id)
    {

        var parts = id.Split(
        new[] { "~~" },
        StringSplitOptions.TrimEntries
    );

        if (parts.Length != 4)
        {
            throw new ArgumentException(
                "Invalid budget ID. Expected format: bDataperiod~~bCcentre~~bHead~~bSeason"
            );
        }

        short bDataperiod = Convert.ToInt16(parts[0]);
        string bCcentre = parts[1];
        int bHead = Convert.ToInt32(parts[2]);
        int bSeason = Convert.ToInt32(parts[3]);

        var res = await _http.GetAsync($"api/Material/Activity/budget/{bDataperiod}/{Uri.EscapeDataString(bCcentre)}/{bHead}/{bSeason}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<Material_BudgetDto>();

        return response ?? new Material_BudgetDto();
    }
    #endregion
}