using System.Net.Http.Json;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.DTOs.Sales.Master;
using DigisureERP.Domain.Entities;
//==============================UI@Services===================================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.UI.Services.Finance.Master;
// Feature methods for "Banks" — partial extension of FinanceApiClient.
public partial class FinanceApiClient
{
    #region GetBankPdfAsync    
    public async Task<byte[]> GetBankPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/finance/master/bank/ReportPdf");
    }
    #endregion

    #region GetBankExcelAsync    
    public async Task<byte[]> GetBankExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/finance/master/bank/ReportExcel");
    }
    #endregion

    #region GetBankLookupAsync
    public async Task<List<Finance_BankLookupDto>> GetBankLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<Finance_BankLookupDto>>("api/finance/master/bank/GetLookup") ?? new List<Finance_BankLookupDto>();
    }
    #endregion

    #region GetBankAsync
    public async Task<List<Finance_BankDto>> GetBankAsync()
        => await _http.GetFromJsonAsync<List<Finance_BankDto>>("api/finance/master/bank") ?? new();
    #endregion


    #region GetByIdBankAsync
    public async Task<Finance_BankDto> GetByIdBankAsync(int id)
    {
        var res = await _http.GetAsync($"api/finance/master/bank/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<Finance_BankDto>();

        return response ?? new Finance_BankDto();
    }
    #endregion

    #region CreateBankAsync

    public async Task<CommonResponse> CreateBankAsync(Finance_CreateBankDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/finance/master/bank", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response from server.", Code = "500" };
    }

    #endregion

    #region UpdateBankAsync
    public async Task<CommonResponse> UpdateBankAsync(int id, Finance_UpdateBankDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/finance/master/bank/{id}", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response from server.", Code = "500" };
    }
    #endregion

    #region DeleteBankAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteBankAsync(int id)
    {
        var res = await _http.DeleteAsync($"api/finance/master/bank/{id}");
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>()
            ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetBankDetail

    #endregion
}