
using DigisureERP.Application.DTOs.Reports.HRMS;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Reports.HRMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.Interfaces.Reports.HRMS
{
    public interface IHRMSReportRepository
    {
        #region Employee Regsiter
        Task<IEnumerable<EmployeeRegisterReportResponseDto>> EmployeeRegisterReportAsync(EmployeeRegisterReportRequestDto request);

        #endregion

        #region Employee CTC
        Task<IEnumerable<EmployeeCTCReportResponseDto>> EmployeeCTCReportAsync(EmployeeRegisterReportRequestDto request);

        #endregion

        #region Employee Salary
        Task<IEnumerable<SalaryRegisterReportResponseDto>> EmployeeSalaryRegisterReportAsync(EmployeeRegisterReportRequestDto request);

        #endregion
        #region ProvisionalMonthlySalaryRegister
        Task<IEnumerable<ProvisionalMonthlySalaryRegisterReportResponseDto>> ProvisionalMonthlySalaryRegisterReportAsync(EmployeeRegisterReportRequestDto request);

        #endregion

        #region Employee Shift
        Task<IEnumerable<EmployeeRegisterReportResponseDto>> EmployeeShiftReportAsync(EmployeeRegisterReportRequestDto request);

        #endregion

        #region Employee BasicDetails
        Task<IEnumerable<EmployeeRegisterReportResponseDto>> EmployeeBasicDetailsReportAsync(EmployeeRegisterReportRequestDto request);

        #endregion

        #region Employee Attendance Report
        Task<IEnumerable<EmployeeAttendanceReportResponseDto>> EmployeeAttendanceReportAsync(EmployeeRegisterReportRequestDto request);

        #endregion

        #region Employee Attendance Register Report
        Task<IEnumerable<EmployeeAttendanceRegisterReportResponseDto>> EmployeeAttendanceRegisterReportAsync(EmployeeRegisterReportRequestDto request);

        #endregion
    }
}
