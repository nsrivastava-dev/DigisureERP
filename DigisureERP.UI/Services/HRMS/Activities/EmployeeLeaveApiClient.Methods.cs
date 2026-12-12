using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Activities;
using DigisureERP.Domain.Entities;
using static System.Net.WebRequestMethods;

namespace DigisureERP.UI.Services.HRMS.Master
{
    public partial class HrmsApiClient
    {

        #region GetEmployeeLeavePdfAsync
        public async Task<byte[]> GetEmployeeLeavePdfAsync()
        {
            return await _http.GetByteArrayAsync($"api/hrms/activities/employeeleave/ReportPdf");
        }
        #endregion


        #region GetEmployeeLeaveExcelAsync
        public async Task<byte[]> GetEmployeeLeaveExcelAsync()
        {
            return await _http.GetByteArrayAsync($"api/hrms/activities/employeeleave/ReportExcel");
        }
        #endregion

        #region GetEmployeeLeaveAsync 
        public async Task<List<HRMS_EmployeeLeaveDtos>> GetEmployeeLeaveAsync()
        {
            var response = await _http.GetFromJsonAsync<List<HRMS_EmployeeLeaveDtos>>("api/hrms/Activities/EmployeeLeave");
            if (response == null)
            {
                return new List<HRMS_EmployeeLeaveDtos>();
            }

            return response;
        }
        #endregion


        #region CreateEmployeeLeaveAsync

        public async Task<CommonResponse> CreateEmployeeLeaveAsync(HRMS_CreateEmployeeLeaveDtos dto)
        {
            var res = await _http.PostAsJsonAsync("api/hrms/activities/employeeLeave", dto);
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


        #region UpdateEmployeeLeaveAsync
        public async Task<CommonResponse> UpdateEmployeeLeaveAsync(string ElCode, string ElLhHead, short ElDataperiod, HRMS_UpdateEmployeeLeaveDtos dto)
        {
            var res = await _http.PostAsJsonAsync($"api/hrms/activities/employeeleave/{ElCode}/{ElLhHead}/{ElDataperiod}", dto);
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


        #region DeleteEmployeeDetailsAsync

        public async Task<List<CheckChildRecordsResultDto>> DeleteEmployeeLeaveAsync(string ElCode, string ElLhHead, short ElDataperiod)
        {
            var response = await _http.DeleteAsync($"api/hrms/activities/employeeleave/{ElCode}/{ElLhHead}/{ElDataperiod}");
            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Delete failed ({(int)response.StatusCode} {response.StatusCode}): {errorBody}");
            }
            var res = await response.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
            return res ?? new List<CheckChildRecordsResultDto>();
        }

        #endregion


        #region GetByIdEmployeeLeaveAsync
        public async Task<HRMS_EmployeeLeaveDtos> GetByIdEmployeeLeaveAsync(string ElCode, string ElLhHead, short ElDataperiod)
        {
            var res = await _http.GetAsync($"api/hrms/activities/employeeleave/{ElCode}/{ElLhHead}/{ElDataperiod}");
            res.EnsureSuccessStatusCode();
            var response = await res.Content.ReadFromJsonAsync<HRMS_EmployeeLeaveDtos>();
            return response ?? new HRMS_EmployeeLeaveDtos();
        }
        #endregion
    }
}
