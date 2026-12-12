using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.HRMS.Master;
// Feature methods for "Print Salary Heads" — partial extension of HrmsApiClient.
public partial class HrmsApiClient
{
    #region GetPrintSalaryHeadsPdfAsync    
    public async Task<byte[]> GetPrintSalaryHeadsPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/printsalaryheads/ReportPdf");
    }
    #endregion

    #region GetPrintSalaryHeadsExcelAsync    
    public async Task<byte[]> GetPrintSalaryHeadsExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/printsalaryheads/ReportExcel");
    }
    #endregion

    #region GetPrintSalaryHeadsLookupAsync
    public async Task<List<HRMS_PrintSalaryHeadsLookupDto>> GetPrintSalaryHeadsLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<HRMS_PrintSalaryHeadsLookupDto>>("api/hrms/master/printsalaryheads/GetLookup") ?? new List<HRMS_PrintSalaryHeadsLookupDto>();
    }
    #endregion

    #region GetPrintSalaryHeadsAsync
    public async Task<List<HRMS_PrintSalaryHeadsDto>> GetPrintSalaryHeadsAsync()
        => await _http.GetFromJsonAsync<List<HRMS_PrintSalaryHeadsDto>>("api/hrms/master/printsalaryheads") ?? new();
    #endregion

    #region GetByIdPrintSalaryHeadsAsync
    public async Task<HRMS_PrintSalaryHeadsDto> GetByIdPrintSalaryHeadsAsync(byte id)
    {
        var res = await _http.GetAsync($"api/hrms/master/printsalaryheads/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<HRMS_PrintSalaryHeadsDto>();
        return response ?? new HRMS_PrintSalaryHeadsDto();
    }
    #endregion

    #region CreatePrintSalaryHeadsAsync
    public async Task<CommonResponse> CreatePrintSalaryHeadsAsync(HRMS_CreatePrintSalaryHeadsDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/hrms/master/printsalaryheads", dto);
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

    #region UpdatePrintSalaryHeadsAsync
    public async Task<CommonResponse> UpdatePrintSalaryHeadsAsync(byte id, HRMS_UpdatePrintSalaryHeadsDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/hrms/master/printsalaryheads/{id}", dto);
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

    #region DeletePrintSalaryHeadsAsync
    public async Task<List<CheckChildRecordsResultDto>> DeletePrintSalaryHeadsAsync(byte id)
    {
        var res = await _http.DeleteAsync($"api/hrms/master/printsalaryheads/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetPrintSalaryHeadsDetail

    #endregion
}