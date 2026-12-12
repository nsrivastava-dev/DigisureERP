
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.DTOs.Reports.HRMS;
using DigisureERP.Application.Interfaces.Reports.HRMS;
using DigisureERP.Domain.Entities.Reports.HRMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.Services.Reports.HRMS
{
    public class HRMSReportService
    {
        private readonly IHRMSReportRepository _repo;
        public HRMSReportService(IHRMSReportRepository repo) => _repo = repo;

        #region Employee Register
        public async Task<IEnumerable<EmployeeRegisterReportResponseDto>> EmployeeRegisterReportAsync(
        EmployeeRegisterReportRequestDto request)
        {
            try
            {
                return await _repo.EmployeeRegisterReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion


        #region Employee CTC
        public async Task<IEnumerable<EmployeeCTCReportResponseDto>> EmployeeCTCReportAsync(
        EmployeeRegisterReportRequestDto request)
        {
            try
            {
                return await _repo.EmployeeCTCReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Employee Salary
        public async Task<IEnumerable<SalaryRegisterReportResponseDto>> EmployeeSalaryRegisterReportAsync(
        EmployeeRegisterReportRequestDto request)
        {
            try
            {
                return await _repo.EmployeeSalaryRegisterReportAsync(request);
            }
            catch (Exception)
            {
                throw; 
            }
        }

        #endregion

        #region Provisional Monthly Salary Register 
        public async Task<IEnumerable<ProvisionalMonthlySalaryRegisterReportResponseDto>> ProvisionalMonthlySalaryRegisterReportAsync(
        EmployeeRegisterReportRequestDto request)
        {
            try
            {
                return await _repo.ProvisionalMonthlySalaryRegisterReportAsync(request);
            }
            catch (Exception)
            {
                throw; 
            }
        }

        #endregion

        #region Employee Shift
        public async Task<IEnumerable<EmployeeRegisterReportResponseDto>> EmployeeShiftReportAsync(
        EmployeeRegisterReportRequestDto request)
        {
            try
            {
                return await _repo.EmployeeShiftReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Employee Basic Details
        public async Task<IEnumerable<EmployeeRegisterReportResponseDto>> EmployeeBasicDetailsReportAsync(
        EmployeeRegisterReportRequestDto request)
        {
            try
            {
                return await _repo.EmployeeBasicDetailsReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Employee Attendance
        public async Task<IEnumerable<EmployeeAttendanceReportResponseDto>> EmployeeAttendanceReportAsync(
        EmployeeRegisterReportRequestDto request)
        {
            try
            {
                return await _repo.EmployeeAttendanceReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Employee Attendance Register
        public async Task<IEnumerable<EmployeeAttendanceRegisterReportResponseDto>> EmployeeAttendanceRegisterReportAsync(
        EmployeeRegisterReportRequestDto request)
        {
            try
            {
                return await _repo.EmployeeAttendanceRegisterReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

    }
}
