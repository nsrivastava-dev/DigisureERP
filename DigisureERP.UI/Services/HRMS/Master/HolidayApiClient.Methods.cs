using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.HRMS.Master;
// Feature methods for "Holiday" — partial extension of HrmsApiClient.
public partial class HrmsApiClient
{
    #region GetHolidayPdfAsync    
    public async Task<byte[]> GetHolidayPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/holiday/ReportPdf");
    }
    #endregion

    #region GetHolidayExcelAsync    
    public async Task<byte[]> GetHolidayExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/holiday/ReportExcel");
    }
    #endregion

    #region GetHolidayLookupAsync
    public async Task<List<HRMS_HolidayLookupDto>> GetHolidayLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<HRMS_HolidayLookupDto>>("api/hrms/master/holiday/GetLookup") ?? new List<HRMS_HolidayLookupDto>();
    }
    #endregion

    #region GetHolidayAsync
    public async Task<List<HRMS_HolidayDto>> GetHolidayAsync()
        => await _http.GetFromJsonAsync<List<HRMS_HolidayDto>>("api/hrms/master/holiday") ?? new();
    #endregion


    #region GetByIdHolidayAsync
    public async Task<HRMS_HolidayDto> GetByIdHolidayAsync(string id)
    {
        var res = await _http.GetAsync($"api/hrms/master/holiday/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<HRMS_HolidayDto>();
        return response ?? new HRMS_HolidayDto();
    }
    #endregion


    #region CreateHolidayAsync
    public async Task<CommonResponse> CreateHolidayAsync(HRMS_CreateHolidayDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/hrms/master/holiday", dto);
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

    #region UpdateHolidayAsync
    public async Task<CommonResponse> UpdateHolidayAsync(string id, HRMS_UpdateHolidayDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/hrms/master/holiday/{id}", dto);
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

    #region DeleteHolidayAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteHolidayAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/hrms/master/holiday/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetHolidayDetail

    #endregion
}