using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.UI.Services.Finance.Master;
// Feature methods for "Fixed Asset Block" — partial extension of FinanceApiClient.
public partial class FinanceApiClient
{
    #region GetFaBlockPdfAsync    
    public async Task<byte[]> GetFaBlockPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/finance/master/fablock/ReportPdf");
    }
    #endregion

    #region GetFaBlockExcelAsync    
    public async Task<byte[]> GetFaBlockExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/finance/master/fablock/ReportExcel");
    }
    #endregion

    #region GetFaBlockLookupAsync
    public async Task<List<Finance_FaBlockLookupDto>> GetFaBlockLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<Finance_FaBlockLookupDto>>("api/finance/master/fablock/GetLookup") ?? new List<Finance_FaBlockLookupDto>();
    }
    #endregion

    #region GetFaBlockAsync
    public async Task<List<Finance_FaBlockDto>> GetFaBlockAsync()
        => await _http.GetFromJsonAsync<List<Finance_FaBlockDto>>("api/finance/master/fablock") ?? new();
    #endregion


    #region GetByIdFaBlockAsync
    public async Task<Finance_FaBlockDto> GetByIdFaBlockAsync(byte id)
    {
        var res = await _http.GetAsync($"api/finance/master/fablock/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<Finance_FaBlockDto>();

        return response ?? new Finance_FaBlockDto();
    }
    #endregion

    #region CreateFaBlockAsync

    public async Task<CommonResponse> CreateFaBlockAsync(Finance_CreateFaBlockDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/finance/master/fablock", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response from server.", Code = "500" };
    }

    #endregion

    #region UpdateFaBlockAsync
    public async Task<CommonResponse> UpdateFaBlockAsync(byte id, Finance_UpdateFaBlockDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/finance/master/fablock/{id}", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response from server.", Code = "500" };
    }
    #endregion

    #region DeleteFaBlockAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteFaBlockAsync(byte id)
    {
        var res = await _http.DeleteAsync($"api/finance/master/fablock/{id}");
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>()
            ?? new List<CheckChildRecordsResultDto>(); 
    }
    #endregion

    #region GetFaBlockDetail

    #endregion
}