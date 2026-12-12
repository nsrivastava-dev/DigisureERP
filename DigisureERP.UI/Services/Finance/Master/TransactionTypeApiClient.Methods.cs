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
    #region GetTransactionTypePdfAsync    
    public async Task<byte[]> GetTransactionTypePdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/finance/master/transactiontype/ReportPdf");
    }
    #endregion

    #region GetTransactionTypeExcelAsync    
    public async Task<byte[]> GetTransactionTypeExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/finance/master/transactiontype/ReportExcel");
    }
    #endregion

    #region GetTransactionTypeLookupAsync
    public async Task<List<Finance_TransactionTypeLookupDto>> GetTransactionTypeLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<Finance_TransactionTypeLookupDto>>("api/finance/master/transactiontype/GetLookup") ?? new List<Finance_TransactionTypeLookupDto>();
    }
    #endregion

    #region GetTransactionTypeAsync
    public async Task<List<Finance_TransactionTypeDto>> GetTransactionTypeAsync()
        => await _http.GetFromJsonAsync<List<Finance_TransactionTypeDto>>("api/finance/master/transactiontype") ?? new();
    #endregion

    #region GetByIdTranctionTypeAsync
    public async Task<Finance_TransactionTypeDto> GetByIdTranctionTypeAsync(int id)
    {
        var res = await _http.GetAsync($"api/finance/master/transactiontype/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<Finance_TransactionTypeDto>();

        return response ?? new Finance_TransactionTypeDto();
    }
    #endregion

    #region CreateTransactionTypeAsync

    public async Task<CommonResponse> CreateTransactionTypeAsync(Finance_CreateTransactionTypeDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/finance/master/transactiontype", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response from server.", Code = "500" };
    }

    #endregion

    #region UpdateTransactionTypeAsync
    public async Task<CommonResponse> UpdateTransactionTypeAsync(int id, Finance_UpdateTransactionTypeDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/finance/master/transactiontype/{id}", dto);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<CommonResponse>()
            ?? new CommonResponse { Success = false, Message = "Empty response from server.", Code = "500" };
    }
    #endregion

    #region DeleteTransactionTypeAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteTransactionTypeAsync(int id)
    {
        var res = await _http.DeleteAsync($"api/finance/master/transactiontype/{id}");
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>()
            ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetTransactionTypeDetail

    #endregion
}