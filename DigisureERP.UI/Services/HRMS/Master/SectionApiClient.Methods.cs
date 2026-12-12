using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 27 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.HRMS.Master;
// Feature methods for "Section" — partial extension of HrmsApiClient.
public partial class HrmsApiClient
{
    #region GetSectionPdfAsync    
    public async Task<byte[]> GetSectionPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/section/ReportPdf");
    }
    #endregion

    #region GetSectionExcelAsync    
    public async Task<byte[]> GetSectionExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/section/ReportExcel");
    }
    #endregion

    #region GetSectionLookupAsync
    public async Task<List<HRMS_SectionLookupDto>> GetSectionLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<HRMS_SectionLookupDto>>("api/hrms/master/section/GetLookup") ?? new List<HRMS_SectionLookupDto>();
    }
    #endregion

    #region GetSectionAsync
    public async Task<List<HRMS_SectionDto>> GetSectionAsync()
        => await _http.GetFromJsonAsync<List<HRMS_SectionDto>>("api/hrms/master/section") ?? new();
    #endregion

    #region GetByIdSectionAsync
    public async Task<HRMS_SectionDto> GetByIdSectionAsync(string id)
    {
        var res = await _http.GetAsync($"api/hrms/master/section/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<HRMS_SectionDto>();
        return response ?? new HRMS_SectionDto();
    }
    #endregion

    #region CreateSectionAsync
    public async Task<CommonResponse> CreateSectionAsync(HRMS_CreateSectionDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/hrms/master/section", dto);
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

    #region UpdateSectionAsync
    public async Task<CommonResponse> UpdateSectionAsync(string id, HRMS_UpdateSectionDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/hrms/master/section/{id}", dto);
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

    #region DeleteSectionAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteSectionAsync(string id)
    {
        var res = await _http.DeleteAsync($"api/hrms/master/section/{id}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion


    #region GetSectionDetail

    #endregion
}