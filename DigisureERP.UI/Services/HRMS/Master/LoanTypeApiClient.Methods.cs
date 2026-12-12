using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.HRMS.Master;
// Feature methods for "Loan Type" — partial extension of HrmsApiClient.
public partial class HrmsApiClient
{

    #region GetLoanTypePdfAsync    
    public async Task<byte[]> GetLoanTypePdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/loantype/ReportPdf");
    }
    #endregion

    #region GetLoanTypeExcelAsync    
    public async Task<byte[]> GetLoanTypeExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/loantype/ReportExcel");
    }
    #endregion

    #region GetLoanTypeLookupAsync
    public async Task<List<HRMS_LoanTypeLookupDto>> GetLoanTypeLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<HRMS_LoanTypeLookupDto>>("api/hrms/master/loantype/GetLookup") ?? new List<HRMS_LoanTypeLookupDto>();
    }
    #endregion

    #region GetLoanTypeAsync
    public async Task<List<HRMS_LoanTypeDto>> GetLoanTypeAsync()
        => await _http.GetFromJsonAsync<List<HRMS_LoanTypeDto>>("api/hrms/master/loantype") ?? new();
    #endregion

    #region GetByIdLoanTypeAsync
    public async Task<HRMS_LoanTypeDto> GetByIdLoanTypeAsync(string id)
    {
        var res = await _http.GetAsync($"api/hrms/master/loantype/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<HRMS_LoanTypeDto>();
        return response ?? new HRMS_LoanTypeDto();
    }
    #endregion

    #region CreateLoanTypeAsync
    public async Task<CommonResponse> CreateLoanTypeAsync(HRMS_CreateLoanTypeDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/hrms/master/loantype", dto);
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

    #region UpdateLoanTypeAsync
    public async Task<CommonResponse> UpdateLoanTypeAsync(string id, HRMS_UpdateLoanTypeDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/hrms/master/loantype/{id}", dto);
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

    #region DeleteLoanTypeAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteLoanTypeAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/hrms/master/loantype/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetLoanTypeDetail

    #endregion
}