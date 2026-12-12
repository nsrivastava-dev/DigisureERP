using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Activities;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Activities;
using static System.Net.WebRequestMethods;

namespace DigisureERP.UI.Services.HRMS.Master
{
    public partial class HrmsApiClient
    {

        #region GetLoansPdfAsync
        public async Task<byte[]> GetLoansPdfAsync()
        {
            return await _http.GetByteArrayAsync($"api/hrms/activities/loans/ReportPdf");
        }
        #endregion

        #region GetLoansExcelAsync
        public async Task<byte[]> GetLoansExcelAsync()
        {
            return await _http.GetByteArrayAsync($"api/hrms/activities/loans/ReportExcel");
        }
        #endregion

        #region GetLoansAsync 
        public async Task<List<HRMS_LoansDtos>> GetLoansAsync()
        {
            var response = await _http.GetFromJsonAsync<List<HRMS_LoansDtos>>("api/hrms/Activities/Loans");
            if (response == null)
            {
                return new List<HRMS_LoansDtos>();
            }

            return response;
        }
        #endregion

        #region GetLoansByIdAsync
        public async Task<HRMS_LoansDtos> GetLoansByIdAsync(int LNumber)
        {
            var res = await _http.GetAsync($"/hrms/Activities/Loans/{LNumber}");
            res.EnsureSuccessStatusCode();
            var response = await res.Content.ReadFromJsonAsync<HRMS_LoansDtos>();
            return response ?? new HRMS_LoansDtos();
        }
        #endregion

        #region CreateLoansAsync

        public async Task<CommonResponse> CreateLoansAsync(HRMS_CreateLoansDtos dto)
        {
            //var res = await _http.PostAsJsonAsync("api/hrms/activities/loans", dto);
            var res = await _http.PostAsJsonAsync("api/hrms/activities/loans", dto);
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

        
        #region UpdateLoansAsync
        public async Task<CommonResponse> UpdateLoansAsync(int lNumber, HRMS_UpdateLoansDtos dto)
        {
            var res = await _http.PostAsJsonAsync($"api/hrms/activities/loans/{lNumber}", dto);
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


        #region DeleteLoansAsync

        public async Task<List<CheckChildRecordsResultDto>> DeleteLoansAsync(int lNumber)
        {
            var response = await _http.DeleteAsync($"api/hrms/activities/loans/{lNumber}");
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
