using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Activities;
using DigisureERP.Domain.Entities;
using static System.Net.WebRequestMethods;

namespace DigisureERP.UI.Services.HRMS.Master
{
    public partial class HrmsApiClient
    {
        #region Get Loan Recovery PdfAsync
        public async Task<byte[]> GetLoanRecoveryPdfAsync()
        {
            return await _http.GetByteArrayAsync($"api/hrms/activities/loanrecovery/ReportPdf");
        }
        #endregion


        #region Get Loan RecoveryExcelAsync
        public async Task<byte[]> GetLoanRecoveryExcelAsync()
        {
            return await _http.GetByteArrayAsync($"api/hrms/activities/loanrecovery/ReportExcel");
        }
        #endregion


        #region Get LoanRecoveryAsync 
        public async Task<List<HRMS_LoanRecoveryDtos>> GetLoanRecoveryAsync()
        {
            var response = await _http.GetFromJsonAsync<List<HRMS_LoanRecoveryDtos>>("api/hrms/Activities/LoanRecovery");
            if (response == null)
            {
                return new List<HRMS_LoanRecoveryDtos>();
            }

            return response;
        }
        #endregion

        #region GetById LoanRecoveryAsync 
        public async Task<HRMS_LoanRecoveryDtos?> GetByIdLoanRecoveryAsync(int LrNumber, byte LrInstall)
        {
            var response = await _http.GetFromJsonAsync<HRMS_LoanRecoveryDtos>(
                $"api/hrms/Activities/LoanRecovery/{LrNumber}/{LrInstall}");
            return response;
        }
        #endregion


        #region Create LoanRecoveryAsync

        public async Task<CommonResponse> CreateLoanRecoveryAsync(HRMS_CreateLoanRecoveryDtos dto)
        {
            var res = await _http.PostAsJsonAsync("api/hrms/activities/loanRecovery", dto);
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


        #region Update Loan RecoveryAsync
        public async Task<CommonResponse> UpdateLoanRecoveryAsync(int LrNumber, byte LrInstall, HRMS_UpdateLoanRecoveryDtos dto)
        {
            var res = await _http.PostAsJsonAsync($"api/hrms/activities/loanRecovery/{LrNumber}/{LrInstall}", dto);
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


        #region Delete LoanRecoveryAsync

        public async Task<List<CheckChildRecordsResultDto>> DeleteLoanRecoveryAsync(int LrNumber, byte LrInstall)
        {
            var response = await _http.DeleteAsync($"api/hrms/activities/loanRecovery/{LrNumber}/{LrInstall}");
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
