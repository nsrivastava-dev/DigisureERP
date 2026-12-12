using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.UI.Services.Finance.Master;
// Feature methods for "Location" — partial extension of FinanceApiClient.
public partial class FinanceApiClient
{
    #region GetFaLocationPdfAsync    
    public async Task<byte[]> GetFaLocationPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/finance/master/falocation/ReportPdf");
    }
    #endregion

    #region GetFaLocationExcelAsync    
    public async Task<byte[]> GetFaLocationExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/finance/master/falocation/ReportExcel");
    }
    #endregion

    #region GetFaLocationLookupAsync
    public async Task<List<Finance_FaLocationLookupDto>> GetFaLocationLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<Finance_FaLocationLookupDto>>("api/finance/master/falocation/GetLookup") ?? new List<Finance_FaLocationLookupDto>();
    }
    #endregion

    #region GetFaLocationAsync
    public async Task<List<Finance_FaLocationDto>> GetFaLocationAsync()
        => await _http.GetFromJsonAsync<List<Finance_FaLocationDto>>("api/finance/master/falocation") ?? new();
    #endregion


    #region GetByIdFaLocationAsync
    public async Task<Finance_FaLocationDto> GetByIdFaLoactionAsync(byte id)
    {
        var res = await _http.GetAsync($"api/finance/master/falocation/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<Finance_FaLocationDto>();

        return response ?? new Finance_FaLocationDto();
    }
    #endregion

    #region CreateFaLocationAsync

    public async Task<CommonResponse> CreateFaLocationAsync(Finance_CreateFaLocationDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/finance/master/falocation", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response from server.", Code = "500" };
    }

    #endregion

    #region UpdateFaLocationAsync
    public async Task<CommonResponse> UpdateFaLocationAsync(byte id, Finance_UpdateFaLocationDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/finance/master/falocation/{id}", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response from server.", Code = "500" };
    }
    #endregion

    #region DeleteFaLocationAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteFaLocationAsync(byte id)
    {
        var res = await _http.DeleteAsync($"api/finance/master/falocation/{id}");
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>()
            ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetFaLocationDetail

    #endregion
}