using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Activities;
using DigisureERP.Domain.Entities;

namespace DigisureERP.UI.Services.HRMS.Master
{
    public partial class HrmsApiClient
    {
        #region GetLeaveSlipPdfAsync
        public async Task<byte[]> GetLeaveSlipPdfAsync()
        {
            return await _http.GetByteArrayAsync($"api/hrms/activities/leaveslip/ReportPdf");
        }
        #endregion


        #region GetLeaveSlipExcelAsync
        public async Task<byte[]> GetLeaveSlipExcelAsync()
        {
            return await _http.GetByteArrayAsync($"api/hrms/activities/leaveslip/ReportExcel");
        }
        #endregion


        #region GetLeaveSlipAsync 
        public async Task<List<HRMS_LeaveSlipDtos>> GetLeaveSlipAsync()
        {
            var response = await _http.GetFromJsonAsync<List<HRMS_LeaveSlipDtos>>("api/hrms/Activities/leaveslip");
            if (response == null)
            {
                return new List<HRMS_LeaveSlipDtos>();
            }

            return response;
        }
        #endregion


        #region GetLeaveSlipByIdAsync
        public async Task<HRMS_LeaveSlipDtos> GetByIdLeaveSlipAsync(int LsNumber)
        {
            var res = await _http.GetAsync($"api/hrms/Activities/leaveslip/{LsNumber}");
            res.EnsureSuccessStatusCode();
            var response = await res.Content.ReadFromJsonAsync<HRMS_LeaveSlipDtos>();
            return response ?? new HRMS_LeaveSlipDtos();
        }
        #endregion


        #region CreateLeaveSlipAsync

        public async Task<CommonResponse> CreateLeaveSlipAsync(HRMS_CreateLeaveSlipDtos dto)
        {
            //var res = await _http.PostAsJsonAsync("api/hrms/activities/loans", dto);
            var res = await _http.PostAsJsonAsync("api/hrms/activities/leaveslip", dto);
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


        #region UpdateLeaveSlipAsync
        public async Task<CommonResponse> UpdateLeaveSlipAsync(int LsNumber, HRMS_UpdateLeaveSlipDtos dto)
        {
            var res = await _http.PostAsJsonAsync($"api/hrms/activities/leaveslip/{LsNumber}", dto);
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


        #region DeleteLeaveSlipAsync

        public async Task<List<CheckChildRecordsResultDto>> DeleteLeaveSlipAsync(int LsNumber)
        {
            var response = await _http.DeleteAsync($"api/hrms/activities/leaveslip/{LsNumber}");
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
