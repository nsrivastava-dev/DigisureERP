
using DigisureERP.Application.DTOs.Reports.HRMS;
using System.Net.Http.Json;

namespace DigisureERP.UI.Services
{
    public partial class DigisureERPApiClient
    {
        #region Employee Register
        public async Task<List<EmployeeRegisterReportResponseDto>> EmployeeRegisterReportAsync(
            EmployeeRegisterReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/HRMS/Reports/EmployeeRegister",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content
                       .ReadFromJsonAsync<List<EmployeeRegisterReportResponseDto>>()
                   ?? new List<EmployeeRegisterReportResponseDto>();
        }

        #endregion

        #region Employee CTC
        public async Task<List<EmployeeCTCReportResponseDto>> EmployeeCTCReportAsync(
            EmployeeRegisterReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/HRMS/Reports/EmployeeCTC",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content
                       .ReadFromJsonAsync<List<EmployeeCTCReportResponseDto>>()
                   ?? new List<EmployeeCTCReportResponseDto>();
        }

        #endregion

        

        #region Salary Register
        public async Task<List<SalaryRegisterReportResponseDto>> SalaryRegsiterReportAsync(
            EmployeeRegisterReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/HRMS/Reports/SalaryRegsiter",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content
                       .ReadFromJsonAsync<List<SalaryRegisterReportResponseDto>>()
                   ?? new List<SalaryRegisterReportResponseDto>();
        }

        #endregion


        #region Provisional Monthly Salary Register
        public async Task<List<ProvisionalMonthlySalaryRegisterReportResponseDto>> ProvisionalMonthlySalaryRegisterReportAsync(
            EmployeeRegisterReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/HRMS/Reports/ProvisionalMonthlySalaryRegister",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content
                       .ReadFromJsonAsync<List<ProvisionalMonthlySalaryRegisterReportResponseDto>>()
                   ?? new List<ProvisionalMonthlySalaryRegisterReportResponseDto>();
        }

        #endregion

        #region Employee Shift
        public async Task<List<EmployeeRegisterReportResponseDto>> EmployeeShiftReportAsync(
            EmployeeRegisterReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/HRMS/Reports/EmployeeShift",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content
                       .ReadFromJsonAsync<List<EmployeeRegisterReportResponseDto>>()
                   ?? new List<EmployeeRegisterReportResponseDto>();
        }

        #endregion

        #region Employee Basic Details
        public async Task<List<EmployeeRegisterReportResponseDto>> EmployeeBasicDetailsReportAsync(
            EmployeeRegisterReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/HRMS/Reports/EmployeeBasicDetails",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content
                       .ReadFromJsonAsync<List<EmployeeRegisterReportResponseDto>>()
                   ?? new List<EmployeeRegisterReportResponseDto>();
        }

        #endregion

        #region Employee Attendance
        public async Task<List<EmployeeAttendanceReportResponseDto>> EmployeeAttendanceReportAsync(
            EmployeeRegisterReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/HRMS/Reports/EmployeeAttendance",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content
                       .ReadFromJsonAsync<List<EmployeeAttendanceReportResponseDto>>()
                   ?? new List<EmployeeAttendanceReportResponseDto>();
        }

        #endregion

        #region Employee Attendance Register
        public async Task<List<EmployeeAttendanceRegisterReportResponseDto>> EmployeeAttendanceRegisterReportAsync(
            EmployeeRegisterReportRequestDto req)
        {
            var response = await _http.PostAsJsonAsync(
                "api/HRMS/Reports/EmployeeAttendanceRegister",
                req);

            response.EnsureSuccessStatusCode();

            return await response.Content
                       .ReadFromJsonAsync<List<EmployeeAttendanceRegisterReportResponseDto>>()
                   ?? new List<EmployeeAttendanceRegisterReportResponseDto>();
        }

        #endregion
    }
}

