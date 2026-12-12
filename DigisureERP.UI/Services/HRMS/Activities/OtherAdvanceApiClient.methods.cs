using static System.Net.WebRequestMethods;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Activities;
using DigisureERP.Domain.Entities;

namespace DigisureERP.UI.Services.HRMS.Master
{
    public partial class HrmsApiClient
    {

        #region Get Other Advance PdfAsync
        public async Task<byte[]> GetOtherAdvancePdfAsync()
        {
            return await _http.GetByteArrayAsync($"api/hrms/activities/otheradvance/ReportPdf");
        }
        #endregion

        #region Get Other Advance ExcelAsync
        public async Task<byte[]> GetOtherAdvanceExcelAsync()
        {
            return await _http.GetByteArrayAsync($"api/hrms/activities/otheradvance/ReportExcel");
        }
        #endregion

        #region Get OtherAdvanceAsync 
        public async Task<List<HRMS_OtherAdvanceDtos>> GetOtherAdvanceAsync()
        {
            var response = await _http.GetFromJsonAsync<List<HRMS_OtherAdvanceDtos>>("api/hrms/Activities/OtherAdvance");
            if (response == null)
            {
                return new List<HRMS_OtherAdvanceDtos>();
            }

            return response;
        }
        #endregion

        #region GetById OtherAdvanceAsync 
        public async Task<HRMS_OtherAdvanceDtos?> GetByIdOtherAdvanceAsync(string OaEmployee, byte OaType, short OaYear, string OaHead, int OaMonth)
        {
            var response = await _http.GetFromJsonAsync<HRMS_OtherAdvanceDtos>(
                $"api/hrms/Activities/OtherAdvance/{OaEmployee}/{OaType}/{OaYear}/{OaHead}/{OaMonth}");
            return response;
        }
        #endregion

        #region Create OtherAdvanceAsync
        public async Task<CommonResponse> CreateOtherAdvanceAsync(HRMS_CreateOtherAdvanceDtos dto)
        {
            var res = await _http.PostAsJsonAsync("api/hrms/activities/otherAdvance", dto);
            if (!res.IsSuccessStatusCode)
            {
                var errorBody = await res.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Create failed ({(int)res.StatusCode} {res.StatusCode}): {errorBody}");
            }
            var response = await res.Content.ReadFromJsonAsync<CommonResponse>();
            return response ?? new CommonResponse
            {
                Success = false,
                Message = "Empty response received from API.",
                Code = "505"
            };
        }

        #endregion

        #region Update OtherAdvanceAsync
        public async Task<CommonResponse> UpdateOtherAdvanceAsync(string OaEmployee, byte OaType, short OaYear, string OaHead, int OaMonth, HRMS_UpdateOtherAdvanceDtos dto)
        {
            var res = await _http.PostAsJsonAsync($"api/hrms/activities/otheradvance/{OaEmployee}/{OaType}/{OaYear}/{OaHead}/{OaMonth}", dto);
            if (!res.IsSuccessStatusCode)
            {
                var errorBody = await res.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Update failed ({(int)res.StatusCode} {res.StatusCode}): {errorBody}");
            }
            var response = await res.Content.ReadFromJsonAsync<CommonResponse>();
            return response ?? new CommonResponse
            {
                Success = false,
                Message = "Empty response received from API.",
                Code = "505"
            };
        }
        #endregion

        #region Delete Other Advance Async

        public async Task<List<CheckChildRecordsResultDto>> DeleteOtherAdvaanceAsync(string OaEmployee, byte OaType, short OaYear, string OaHead, int OaMonth)
        {
            var response = await _http.DeleteAsync($"api/hrms/activities/otheradvance/{OaEmployee}/{OaType}/{OaYear}/{OaHead}/{OaMonth}");
            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Delete failed ({(int)response.StatusCode} {response.StatusCode}): {errorBody}");
            }
            var res = await response.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
            return res ?? new List<CheckChildRecordsResultDto>();
        }

        #endregion

    }
}
