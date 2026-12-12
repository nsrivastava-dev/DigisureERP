using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.UI.Services.Finance.Master;
public partial class FinanceApiClient
{
    #region GetNarrationsPdfAsync    
    public async Task<byte[]> GetNarrationsPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/finance/master/narrations/ReportPdf");
    }
    #endregion

    #region GetNarrationsExcelAsync    
    public async Task<byte[]> GetNarrationsExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/finance/master/narrations/ReportExcel");
    }
    #endregion

    #region GetNarrationsLookupAsync
    public async Task<List<Finance_NarrationsLookupDto>> GetNarrationsLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<Finance_NarrationsLookupDto>>("api/finance/master/narrations/GetLookup") ?? new List<Finance_NarrationsLookupDto>();
    }
    #endregion

    #region GetNarrationsAsync
    public async Task<List<Finance_NarrationsDto>> GetNarrationsAsync()
        => await _http.GetFromJsonAsync<List<Finance_NarrationsDto>>("api/finance/master/narrations") ?? new();
    #endregion

    #region GetByIdNarrationsAsync
    public async Task<Finance_NarrationsDto> GetByIdNarrationsAsync(int id)
    {
        var res = await _http.GetAsync($"api/finance/master/narrations/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<Finance_NarrationsDto>();

        return response ?? new Finance_NarrationsDto();
    }
    #endregion

    #region CreateNarrationsAsync

    public async Task<CommonResponse> CreateNarrationsAsync(Finance_CreateNarrationsDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/finance/master/narrations", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response from server.", Code = "500" };
    }

    #endregion

    #region UpdateNarrationsAsync
    public async Task<CommonResponse> UpdateNarrationsAsync(int id, Finance_UpdateNarrationsDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/finance/master/narrations/{id}", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response from server.", Code = "500" };
    }
    #endregion

    #region DeleteNarrationsAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteNarrationsAsync(int id)
    {
        var res = await _http.DeleteAsync($"api/finance/master/narrations/{id}");
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>()
            ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetNarrationsDetail

    #endregion
}