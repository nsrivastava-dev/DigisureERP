using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.HRMS.Master;
// Feature methods for "Shift" — partial extension of HrmsApiClient.
public partial class HrmsApiClient
{
    #region GetShiftPdfAsync    
    public async Task<byte[]> GetShiftPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/shift/ReportPdf");
    }
    #endregion

    #region GetShiftExcelAsync    
    public async Task<byte[]> GetShiftExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/shift/ReportExcel");
    }
    #endregion

    #region GetShiftLookupAsync
    public async Task<List<HRMS_ShiftLookupDto>> GetShiftLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<HRMS_ShiftLookupDto>>("api/hrms/master/shift/GetLookup") ?? new List<HRMS_ShiftLookupDto>();
    }
    #endregion

    #region GetShiftAsync
    public async Task<List<HRMS_ShiftDto>> GetShiftAsync()
        => await _http.GetFromJsonAsync<List<HRMS_ShiftDto>>("api/hrms/master/shift") ?? new();
    #endregion

    #region GetByIdShiftAsync
    public async Task<HRMS_ShiftDto> GetByIdShiftAsync(string id)
    {
        var res = await _http.GetAsync($"api/hrms/master/shift/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<HRMS_ShiftDto>();
        return response ?? new HRMS_ShiftDto();
    }
    #endregion

    #region CreateShiftAsync

    public async Task<CommonResponse> CreateShiftAsync(HRMS_CreateShiftDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/hrms/master/shift", dto);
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

    #region UpdateShiftAsync
    public async Task<CommonResponse> UpdateShiftAsync(string id, HRMS_UpdateShiftDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/hrms/master/shift/{id}", dto);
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

    #region DeleteShiftAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteShiftAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/hrms/master/shift/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetShiftDetail

    #endregion
}