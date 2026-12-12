using System.Net.Http.Json;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Domain.Entities;
//==============================UI@Services===================================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.UI.Services.Finance.Master;
// Feature methods for "Balance Sheet" — partial extension of FinanceApiClient.
public partial class FinanceApiClient
{
    #region GetBsheetPdfAsync    
    public async Task<byte[]> GetBsheetPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/finance/master/bsheet/ReportPdf");
    }
    #endregion

    #region GetBsheetExcelAsync    
    public async Task<byte[]> GetBsheetExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/finance/master/bsheet/ReportExcel");
    }
    #endregion

    #region GetBsheetLookupAsync
    public async Task<List<Finance_BsheetLookupDto>> GetBsheetLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<Finance_BsheetLookupDto>>("api/finance/master/bsheet/GetLookup") ?? new List<Finance_BsheetLookupDto>();
    }
    #endregion

    #region GetBsheetAsync
    public async Task<List<Finance_BsheetDto>> GetBsheetAsync()
        => await _http.GetFromJsonAsync<List<Finance_BsheetDto>>("api/finance/master/bsheet") ?? new();
    #endregion

    #region GetByIdBsheetAsync
    public async Task<Finance_BsheetDto> GetByIdBsheetAsync(int id)
    {
        var res = await _http.GetAsync($"api/finance/master/bsheet/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<Finance_BsheetDto>();

        return response ?? new Finance_BsheetDto();
    }
    #endregion

    #region CreateBsheetAsync

    public async Task<CommonResponse> CreateBsheetAsync(Finance_CreateBsheetDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/finance/master/bsheet", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response from server.", Code = "500" };
    }

    #endregion

    #region UpdateBsheetAsync
    public async Task<CommonResponse> UpdateBsheetAsync(int id, Finance_UpdateBsheetDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/finance/master/bsheet/{id}", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response from server.", Code = "500" };
    }
    #endregion

    #region DeleteBsheetAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteBsheetAsync(int id)
    {
        var res = await _http.DeleteAsync($"api/finance/master/bsheet/{id}");
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>()
            ?? new List<CheckChildRecordsResultDto>(); 
    }
    #endregion

    #region GetBsheetDetail

    #endregion
}