using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Activities;
using DigisureERP.Domain.Entities;
namespace DigisureERP.UI.Services.HRMS.Master
{
    public partial class HrmsApiClient
    {

        #region Get OutDuty PdfAsync
        public async Task<byte[]> GetOutDutyPdfAsync()
        {
            return await _http.GetByteArrayAsync($"api/hrms/activities/outduty/ReportPdf");
        }
        #endregion


        #region Get OutDuty ExcelAsync
        public async Task<byte[]> GetOutDutyExcelAsync()
        {
            return await _http.GetByteArrayAsync($"api/hrms/activities/outduty/ReportExcel");
        }
        #endregion


        #region Get OutDuty Async 
        public async Task<List<HRMS_OutDutyDtos>> GetOutDutyAsync()
        {
            var response = await _http.GetFromJsonAsync<List<HRMS_OutDutyDtos>>("api/hrms/Activities/OutDuty");
            if (response == null)
            {
                return new List<HRMS_OutDutyDtos>();
            }

            return response;
        }
        #endregion

        #region GetById OutDuty Async 
        public async Task<HRMS_OutDutyDtos?> GetByIdOutDutyAsync(int OdNumber)
        {
            var response = await _http.GetFromJsonAsync<HRMS_OutDutyDtos>(
                $"api/hrms/Activities/OutDuty/{OdNumber}");
            return response;
        }
        #endregion


        #region Create OutDuty Async
        public async Task<CommonResponse> CreateOutDutyAsync(HRMS_CreateOutDutyDtos dto)
        {
            var res = await _http.PostAsJsonAsync("api/hrms/activities/OutDuty", dto);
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


        #region Update OutDuty Async
        public async Task<CommonResponse> UpdateOutDutyAsync(int OdNumber, HRMS_UpdateOutDutyDtos dto)
        {
            var res = await _http.PostAsJsonAsync($"api/hrms/activities/OutDuty/{OdNumber}", dto);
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


        #region Delete OutDuty Async
        public async Task<List<CheckChildRecordsResultDto>> DeleteOutDutyAsync(int OdNumber)
        {
            var response = await _http.DeleteAsync($"api/hrms/activities/OutDuty/{OdNumber}");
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
