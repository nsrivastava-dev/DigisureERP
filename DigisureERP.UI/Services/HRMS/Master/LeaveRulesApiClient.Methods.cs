using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Domain.Entities;
using System.Net.Http.Json;
//==============================UI@Services===================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.UI.Services.HRMS.Master;
// Feature methods for "Leave Rules" — partial extension of HrmsApiClient.
public partial class HrmsApiClient
{

    #region GetLeaveRulesPdfAsync    
    public async Task<byte[]> GetLeaveRulesPdfAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/leaverules/ReportPdf");
    }
    #endregion

    #region GetLeaveRulesExcelAsync    
    public async Task<byte[]> GetLeaveRulesExcelAsync()
    {
        return await _http.GetByteArrayAsync($"api/hrms/master/leaverules/ReportExcel");
    }
    #endregion

    #region GetLeaveRulesLookupAsync
    public async Task<List<HRMS_LeaveRulesLookupDto>> GetLeaveRulesLookupAsync()
    {
        return await _http.GetFromJsonAsync<List<HRMS_LeaveRulesLookupDto>>("api/hrms/master/leaverules/GetLookup") ?? new List<HRMS_LeaveRulesLookupDto>();
    }
    #endregion

    #region GetLeaveRulesAsync
    public async Task<List<HRMS_LeaveRulesDto>> GetLeaveRulesAsync()
        => await _http.GetFromJsonAsync<List<HRMS_LeaveRulesDto>>("api/hrms/master/leaverules") ?? new();
    #endregion


    #region GetByIdLeaveRulesAsync
    public async Task<HRMS_LeaveRulesDto> GetByIdLeaveRulesAsync(string lrCategory, string lrLeave)
    {
        var res = await _http.GetAsync($"api/hrms/master/leaverules/{lrCategory}/{lrLeave}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<HRMS_LeaveRulesDto>();
        return response ?? new HRMS_LeaveRulesDto();
    }
    #endregion

    #region CreateLeaveRulesAsync
    public async Task<CommonResponse> CreateLeaveRulesAsync(HRMS_CreateLeaveRulesDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/hrms/master/leaverules", dto);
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

    #region UpdateLeaveRulesAsync
    public async Task<CommonResponse> UpdateLeaveRulesAsync(string lrCategory, string lrLeave, HRMS_UpdateLeaveRulesDto dto)
    {
        var res = await _http.PostAsJsonAsync($"api/hrms/master/leaverules/{lrCategory}/{lrLeave}", dto);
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

    #region DeleteLeaveRulesAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteLeaveRulesAsync(string lrCategory, string lrLeave)
    {
        var res = await _http.DeleteAsync($"api/hrms/master/leaverules/{lrCategory}/{lrLeave}");
        res.EnsureSuccessStatusCode();
        var response = await res.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
        return response ?? new List<CheckChildRecordsResultDto>();
    }
    #endregion

    #region GetLeaveRulesDetail

    #endregion
}