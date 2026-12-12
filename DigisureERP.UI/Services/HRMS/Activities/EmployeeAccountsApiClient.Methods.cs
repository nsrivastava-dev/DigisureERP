using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.DTOs.HRMS.Activities;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Domain.Entities;
using static System.Net.WebRequestMethods;

namespace DigisureERP.UI.Services.HRMS.Master
{
    public partial class HrmsApiClient
    {

        #region GetEmployeeAccountsPdfAsync
        public async Task<byte[]> GetEmployeeAccountsPdfAsync()
        {
            return await _http.GetByteArrayAsync($"api/hrms/activities/employeeaccounts/ReportPdf");
        }
        #endregion


        #region GetEmployeeAccountsExcelAsync
        public async Task<byte[]> GetEmployeeAccountsExcelAsync()
        {
            return await _http.GetByteArrayAsync($"api/hrms/activities/employeeaccounts/ReportExcel");
        }
        #endregion


        #region GetEmployeeAccountsAsync 
        public async Task<List<HRMS_EmployeeAccountsDtos>> GetEmployeeAccountsAsync()
        {
            var response = await _http.GetFromJsonAsync<List<HRMS_EmployeeAccountsDtos>>("api/hrms/Activities/EmployeeAccounts");
            if (response == null)
            {
                return new List<HRMS_EmployeeAccountsDtos>();
            }

            return response;
        }
        #endregion


        #region GetByIdEmployeeAccount
        public async Task<HRMS_EmployeeAccountsDtos> GetByIdBankAsync(string eaCode, byte eaSrNo)
        {
            var res = await _http.GetAsync($"api/hrms/activities/employeeaccounts/{eaCode}/{eaSrNo}");
            res.EnsureSuccessStatusCode();
            var response = await res.Content.ReadFromJsonAsync<HRMS_EmployeeAccountsDtos>();
            return response ?? new HRMS_EmployeeAccountsDtos();
        }
        #endregion

        #region CreateEmployeeAccounts

        public async Task<CommonResponse> CreateEmployeeAccountsAsync(CreateHRMS_EmployeeAccountsDtos dto)
        {
            var res = await _http.PostAsJsonAsync("api/hrms/activities/employeeAccounts", dto);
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


        #region UpdateEmployeeAccounts
        public async Task<CommonResponse> UpdateEmployeeAccountsAsync(string eaCode, byte eaSrNo, UpdateHRMS_EmployeeAccountsDtos dto)
        {
            var res = await _http.PostAsJsonAsync($"api/hrms/activities/employeeaccounts/{eaCode}/{eaSrNo}", dto);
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


        #region DeleteEmployeeAccountsAsync

        public async Task<List<CheckChildRecordsResultDto>> DeleteEmployeeAccountsAsync(string eaCode, byte eaSrNo)
        {
            var response = await _http.DeleteAsync($"api/hrms/activities/employeeaccounts/{eaCode}/{eaSrNo}");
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
