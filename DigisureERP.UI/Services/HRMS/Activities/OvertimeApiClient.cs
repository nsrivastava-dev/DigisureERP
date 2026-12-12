using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Activities;
using DigisureERP.Domain.Entities;
using System.Net;

namespace DigisureERP.UI.Services.HRMS.Master
{
    public partial class HrmsApiClient
    {
        public async Task<byte[]> GetOvertimePdfAsync(int DataPeriod)
        {
            return await _http.GetByteArrayAsync($"api/hrms/activities/overtime/ReportPdf?DataPeriod={DataPeriod}");
        }

        public async Task<byte[]> GetOvertimeExcelAsync(int DataPeriod)
        {
            return await _http.GetByteArrayAsync($"api/hrms/activities/overtime/ReportExcel?DataPeriod={DataPeriod}");
        }

        public async Task<List<HRMS_OvertimeDtos>> GetOvertimeAsync(int DataPeriod)
        {
            var response = await _http.GetFromJsonAsync<List<HRMS_OvertimeDtos>>($"api/hrms/activities/overtime?DataPeriod={DataPeriod}");
            return response ?? new List<HRMS_OvertimeDtos>();
        }

        public async Task<List<HRMS_OvertimeEmployeeLookupDto>> GetOvertimeEmployeeLookupAsync()
        {
            var response = await _http.GetFromJsonAsync<List<HRMS_OvertimeEmployeeLookupDto>>("api/hrms/activities/overtime/EmployeeLookup");
            return response ?? new List<HRMS_OvertimeEmployeeLookupDto>();
        }

        public async Task<List<HRMS_OvertimeEmployeeLookupDto>> GetOvertimeApproverLookupAsync()
        {
            var response = await _http.GetFromJsonAsync<List<HRMS_OvertimeEmployeeLookupDto>>("api/hrms/activities/overtime/ApproverLookup");
            return response ?? new List<HRMS_OvertimeEmployeeLookupDto>();
        }

        public async Task<int> GetOvertimeNextNumberAsync(int DataPeriod)
        {
            return await _http.GetFromJsonAsync<int>($"api/hrms/activities/overtime/NextNumber?DataPeriod={DataPeriod}");
        }

        public async Task<HRMS_OvertimeDtos?> GetByIdOvertimeAsync(int OtNumber, int DataPeriod)
        {
            var res = await _http.GetAsync($"api/hrms/activities/overtime/{OtNumber}?DataPeriod={DataPeriod}");
            if (res.StatusCode == HttpStatusCode.NotFound) return null;
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadFromJsonAsync<HRMS_OvertimeDtos>();
        }

        public async Task<CommonResponse> CreateOvertimeAsync(HRMS_CreateOvertimeDtos dto)
        {
            var res = await _http.PostAsJsonAsync("api/hrms/activities/overtime", dto);
            if (!res.IsSuccessStatusCode)
            {
                var errorBody = await res.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Create failed ({(int)res.StatusCode} {res.StatusCode}): {errorBody}");
            }
            var response = await res.Content.ReadFromJsonAsync<CommonResponse>();
            return response ?? new CommonResponse { Success = false, Message = "Empty response received from API.", Code = "505" };
        }

        public async Task<CommonResponse> UpdateOvertimeAsync(int OtNumber, HRMS_UpdateOvertimeDtos dto)
        {
            var res = await _http.PostAsJsonAsync($"api/hrms/activities/overtime/{OtNumber}", dto);
            if (!res.IsSuccessStatusCode)
            {
                var errorBody = await res.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Update failed ({(int)res.StatusCode} {res.StatusCode}): {errorBody}");
            }
            var response = await res.Content.ReadFromJsonAsync<CommonResponse>();
            return response ?? new CommonResponse { Success = false, Message = "Empty response received from API.", Code = "505" };
        }

        public async Task<List<CheckChildRecordsResultDto>> DeleteOvertimeAsync(int OtNumber, int DataPeriod)
        {
            var response = await _http.DeleteAsync($"api/hrms/activities/overtime/{OtNumber}?DataPeriod={DataPeriod}");
            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Delete failed ({(int)response.StatusCode} {response.StatusCode}): {errorBody}");
            }
            var res = await response.Content.ReadFromJsonAsync<List<CheckChildRecordsResultDto>>();
            return res ?? new List<CheckChildRecordsResultDto>();
        }

        public async Task<OvertimeImportResultDto> ImportOvertimeExcelAsync(Stream fileStream, string fileName, int financialYearId)
        {
            using var content = new MultipartFormDataContent();
            using var fileContent = new StreamContent(fileStream);

            fileContent.Headers.ContentType =
                new System.Net.Http.Headers.MediaTypeHeaderValue(
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");

            content.Add(fileContent, "file", fileName);
            content.Add(new StringContent(financialYearId.ToString()), "financialYearId");

            var response = await _http.PostAsync("api/hrms/activities/overtime/ImportExcel", content);

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Overtime import failed ({(int)response.StatusCode}): {errorBody}");
            }

            var result = await response.Content.ReadFromJsonAsync<OvertimeImportResultDto>();
            return result ?? new OvertimeImportResultDto();
        }
    }
}