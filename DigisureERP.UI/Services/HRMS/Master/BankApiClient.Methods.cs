using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Domain.Entities;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.HRMS.Master;
// Feature methods for "Bank" — partial extension of HrmsApiClient.
public partial class HrmsApiClient
{
    #region GetBankPdfAsync    
    public async Task<byte[]> GetBankPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/bank/ReportPdf");
    }
    #endregion

    #region GetBankExcelAsync    
    public async Task<byte[]> GetBankExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/bank/ReportExcel");
    }
    #endregion

    #region GetBankLookupAsync
    public async Task<List<HRMS_BankLookupDto>> GetBankLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<HRMS_BankLookupDto>>("api/hrms/master/bank/GetLookup") ?? new List<HRMS_BankLookupDto>();
    }
    #endregion

    #region GetBankAsync
    public async Task<List<HRMS_BankDto>> GetBankAsync()
        => await _http.GetFromJsonAsync<List<HRMS_BankDto>>("api/hrms/master/bank") ?? new();
    #endregion


    #region GetByIdBank
    public async Task<HRMS_BankDto> GetByIdBankAsync(short id)
    {
        var res = await _http.GetAsync($"api/hrms/master/bank/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<HRMS_BankDto>();
        return response ?? new HRMS_BankDto();
    }
    #endregion


    #region CreateBankAsync

    public async Task<CommonResponse> CreateBankAsync(HRMS_CreateBankDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/hrms/master/bank", dto);
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<CommonResponse>();
        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }

    #endregion


    #region UpdateBankAsync
    public async Task<CommonResponse> UpdateBankAsync(short id, HRMS_UpdateBankDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/hrms/master/bank/{id}", dto);
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<CommonResponse>();
        return response ?? new CommonResponse
        {
            Success = false,
            Message = "Empty response received from API.",
            Code = "505"
        };
    }
    #endregion


    #region DeleteBankAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteBankAsync(short id)
    {
        var res = await _http.DeleteAsync($"api/hrms/master/bank/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetBankDetail

    #endregion

}