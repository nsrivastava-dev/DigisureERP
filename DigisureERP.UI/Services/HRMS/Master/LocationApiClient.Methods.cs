using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Syncfusion.XlsIO.Implementation;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 26 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.HRMS.Master;
// Feature methods for "Location" — partial extension of HrmsApiClient.
public partial class HrmsApiClient
{

    #region GetLocationPdfAsync    
    public async Task<byte[]> GetLocationPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/location/ReportPdf");
    }
    #endregion

    #region GetLocationExcelAsync    
    public async Task<byte[]> GetLocationExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/location/ReportExcel");
    }
    #endregion

    #region GetLocationLookupAsync
    public async Task<List<HRMS_LocationLookupDto>> GetLocationLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<HRMS_LocationLookupDto>>("api/hrms/master/location/GetLookup") ?? new List<HRMS_LocationLookupDto>();
    }
    #endregion

    #region GetLocationAsync
    public async Task<List<HRMS_LocationDto>> GetLocationAsync()
        => await _http.GetFromJsonAsync<List<HRMS_LocationDto>>("api/hrms/master/location") ?? new();
    #endregion


    #region GetByIdLocationAsync
    public async Task<HRMS_LocationDto> GetByIdLocationAsync(int id)
    {
        var res = await _http.GetAsync($"api/hrms/master/location/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<HRMS_LocationDto>();
        return response ?? new HRMS_LocationDto();
    }
    #endregion

    #region CreateLocationAsync
    public async Task<CommonResponse> CreateLocationAsync(HRMS_CreateLocationDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/hrms/master/location", dto);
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

    #region UpdateLocationAsync
    public async Task<CommonResponse> UpdateLocationAsync(int id, HRMS_UpdateLocationDto dto)
    {
        if(dto.LCode == 0) dto.LCode = id;
        var res = await _http.PostAsJsonAsync($"api/hrms/master/location/{id}", dto);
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

    #region DeleteLocationAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteLocationAsync(int id)
    {
        var res = await _http.DeleteAsync($"api/hrms/master/location/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

}