using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Activities;
using DigisureERP.Domain.Entities;
using static System.Net.WebRequestMethods;

namespace DigisureERP.UI.Services.HRMS.Master
{
    public partial class HrmsApiClient
    {

        #region GetEmployeeDetailsPdfAsync
        public async Task<byte[]> GetEmployeeDetailsPdfAsync()
        {
            return await _http.GetByteArrayAsync($"api/hrms/activities/employeedetails/ReportPdf");
        }
        #endregion


        #region GetEmployeeDetailsExcelAsync
        public async Task<byte[]> GetEmployeeDetailsExcelAsync()
        {
            return await _http.GetByteArrayAsync($"api/hrms/activities/employeedetails/ReportExcel");
        }
        #endregion


        #region GetEmployeeDetailsAsync 
        public async Task<List<HRMS_EmpDetailsDto>> GetEmployeeDetailsAsync()
        {
            var response = await _http.GetFromJsonAsync<List<HRMS_EmpDetailsDto>>("api/hrms/Activities/EmployeeDetails");
            if (response == null)
            {
                return new List<HRMS_EmpDetailsDto>();
            }

            return response;
        }
        #endregion

        #region GetByIdEmployeeDetailsAsync
        public async Task<HRMS_EmpDetailsDto> GetByIdBankAsync(string edCode, string edSlHead)
        {
            var res = await _http.GetAsync($"api/hrms/activities/employeedetails/{edCode}/{edSlHead}");
            res.EnsureSuccessStatusCode();
            var response = await res.Content.ReadFromJsonAsync<HRMS_EmpDetailsDto>();
            return response ?? new HRMS_EmpDetailsDto();
        }
        #endregion


        #region CreateEmployeeDetailsAsync

        public async Task<CommonResponse> CreateEmployeeDetailsAsync(HRMS_CreateEmpDetailsDto dto)
        {
            var res = await _http.PostAsJsonAsync("api/hrms/activities/employeeDetails", dto);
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


        #region UpdateEmployeeDetailsAsync
        public async Task<CommonResponse> UpdateEmployeeDetailsAsync(string edCode, string edSlHead, HRMS_UpdateEmpDetailsDto dto)
        {
            var res = await _http.PostAsJsonAsync($"api/hrms/activities/employeedetails/{edCode}/{edSlHead}", dto);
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

        public async Task<List<CheckChildRecordsResultDto>> DeleteEmployeeDetailsAsync(string edCode, string edSlHead)
        {
            var response = await _http.DeleteAsync($"api/hrms/activities/employeedetails/{edCode}/{edSlHead}");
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
