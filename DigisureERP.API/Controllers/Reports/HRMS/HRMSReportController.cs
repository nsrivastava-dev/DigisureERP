
using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs.Reports.HRMS;
using DigisureERP.Application.Services.Reports.HRMS;
using DigisureERP.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.Reports.HRMS
{
    [Route("api/HRMS/Reports")]
    [ApiController]
    // [HasPermission(PermissionCodes.ManageReports)]
    [Authorize]
    public class HRMSReportController : ControllerBase
    {
        private readonly HRMSReportService _service;
        public HRMSReportController(HRMSReportService service) => _service = service;


        #region Employee Register
        [HttpPost("EmployeeRegister")]
        //[RequiresPermission("MANAGE_HRMS_REPORT_EMPLOYEE_REGISTER", PermissionOp.View)]
        public async Task<IActionResult> EmployeeRegister(EmployeeRegisterReportRequestDto request) => Ok(await _service.EmployeeRegisterReportAsync(request));

        #endregion

        #region Employee CTC
        [HttpPost("EmployeeCTC")]
        //[RequiresPermission("MANAGE_HRMS_REPORT_EMPLOYEE_CTC", PermissionOp.View)]
        public async Task<IActionResult> EmployeeCTC(EmployeeRegisterReportRequestDto request) => Ok(await _service.EmployeeCTCReportAsync(request));

        #endregion


        #region Salary Register
        [HttpPost("SalaryRegsiter")]
        //[RequiresPermission("MANAGE_HRMS_REPORT_SALARY_REGISTER", PermissionOp.View)]
        public async Task<IActionResult> SalaryRegister(EmployeeRegisterReportRequestDto request) => Ok(await _service.EmployeeSalaryRegisterReportAsync(request));

        #endregion

        #region Provisional Monthly Salary Register
        [HttpPost("ProvisionalMonthlySalaryRegister")]
        //[RequiresPermission("MANAGE_HRMS_REPORT_PROVISIONAL_MONTHLY_SALARY_REGISTER", PermissionOp.View)]
        public async Task<IActionResult> ProvisionalMonthlySalaryRegister(EmployeeRegisterReportRequestDto request) => Ok(await _service.ProvisionalMonthlySalaryRegisterReportAsync(request));

        #endregion

        #region Employee Shift
        [HttpPost("EmployeeShift")]
        //[RequiresPermission("MANAGE_HRMS_REPORT_EMPLOYEE_SHIFT", PermissionOp.View)]
        public async Task<IActionResult> EmployeeShift(EmployeeRegisterReportRequestDto request) => Ok(await _service.EmployeeShiftReportAsync(request));

        #endregion

        #region Employee Basic Details
        [HttpPost("EmployeeBasicDetails")]
        //[RequiresPermission("MANAGE_HRMS_REPORT_EMPLOYEE_BASIC_DETAILS", PermissionOp.View)]
        public async Task<IActionResult> EmployeeBasicDetails(EmployeeRegisterReportRequestDto request) => Ok(await _service.EmployeeBasicDetailsReportAsync(request));

        #endregion

        #region Employee Attendance
        [HttpPost("EmployeeAttendance")]
        //[RequiresPermission("MANAGE_HRMS_REPORT_EMPLOYEE_ATTENDANCE", PermissionOp.View)]
        public async Task<IActionResult> EmployeeAttendance(EmployeeRegisterReportRequestDto request) => Ok(await _service.EmployeeAttendanceReportAsync(request));

        #endregion

        #region Employee Attendance Register
        [HttpPost("EmployeeAttendanceRegister")]
        //[RequiresPermission("MANAGE_HRMS_REPORT_EMPLOYEE_ATTENDANCE_REGISTER", PermissionOp.View)]
        public async Task<IActionResult> EmployeeAttendanceRegister(EmployeeRegisterReportRequestDto request) => Ok(await _service.EmployeeAttendanceRegisterReportAsync(request));

        #endregion

    }
}
