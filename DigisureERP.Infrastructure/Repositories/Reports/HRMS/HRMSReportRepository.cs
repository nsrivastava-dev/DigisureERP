using Dapper;
using DigisureERP.Application.DTOs.Reports.HRMS;
using DigisureERP.Application.Interfaces.Reports.HRMS;
using DigisureERP.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace DigisureERP.Infrastructure.Repositories.Reports.HRMS
{
    public class HRMSReportRepository : IHRMSReportRepository
    {
        private readonly DapperContext _ctx;

        public HRMSReportRepository(DapperContext ctx)
        {
            _ctx = ctx;
        }

        #region Employee Register

        public async Task<IEnumerable<EmployeeRegisterReportResponseDto>>
            EmployeeRegisterReportAsync(EmployeeRegisterReportRequestDto request)
        {
            try
            {
                return await _ctx.Connection.QueryAsync<EmployeeRegisterReportResponseDto>(
                    "ReportDB_HRMS_EmployeeRegister",
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion


        #region Employee CTC

        public async Task<IEnumerable<EmployeeCTCReportResponseDto>>
            EmployeeCTCReportAsync(EmployeeRegisterReportRequestDto request)
        {
            try
            {
                return await _ctx.Connection.QueryAsync<EmployeeCTCReportResponseDto>(
                    "ReportDB_HRMS_Employee_CTC",
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion


        #region Employee Salary Register

        public async Task<IEnumerable<SalaryRegisterReportResponseDto>>
            EmployeeSalaryRegisterReportAsync(EmployeeRegisterReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    Year = request.Year,
                    Month = request.Month
                };

                return await _ctx.Connection.QueryAsync<SalaryRegisterReportResponseDto>(
                    "ReportDB_HRMS_SalaryRegister",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion


        #region Employee Provisional Register

        public async Task<IEnumerable<ProvisionalMonthlySalaryRegisterReportResponseDto>>
            ProvisionalMonthlySalaryRegisterReportAsync(
                EmployeeRegisterReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    Year = request.Year,
                    Month = request.Month
                };

                return await _ctx.Connection.QueryAsync<ProvisionalMonthlySalaryRegisterReportResponseDto>(
                    "ReportDB_HRMS_ProvisionalMonthlySalaryRegister",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion


        #region Employee Shift

        public async Task<IEnumerable<EmployeeRegisterReportResponseDto>>
            EmployeeShiftReportAsync(EmployeeRegisterReportRequestDto request)
        {
            try
            {
                return await _ctx.Connection.QueryAsync<EmployeeRegisterReportResponseDto>(
                    "ReportDB_HRMS_EmployeeRegister",
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion


        #region Employee Basic Details

        public async Task<IEnumerable<EmployeeRegisterReportResponseDto>>
            EmployeeBasicDetailsReportAsync(EmployeeRegisterReportRequestDto request)
        {
            try
            {
                return await _ctx.Connection.QueryAsync<EmployeeRegisterReportResponseDto>(
                    "ReportDB_HRMS_EmployeeRegister",
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion


        #region Employee Attendance

        public async Task<IEnumerable<EmployeeAttendanceReportResponseDto>>
            EmployeeAttendanceReportAsync(
                EmployeeRegisterReportRequestDto request)
        {
            try
            {
                var parameters = new DynamicParameters();

                parameters.Add(
                    "@FromDate",
                    request.FromDate,
                    DbType.String,
                    size: 20);

                parameters.Add(
                    "@TillDate",
                    request.TillDate,
                    DbType.String,
                    size: 20);

                parameters.Add(
                    "@EmployeeCode",
                    string.IsNullOrWhiteSpace(request.EmployeeCode)
                        ? null
                        : request.EmployeeCode.Trim(),
                    DbType.String,
                    size: 20);

                return await _ctx.Connection.QueryAsync<EmployeeAttendanceReportResponseDto>(
                    "ReportDB_AttendanceReport",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion


        #region Employee Attendance Register

        public async Task<IEnumerable<EmployeeAttendanceRegisterReportResponseDto>>
            EmployeeAttendanceRegisterReportAsync(
                EmployeeRegisterReportRequestDto request)
        {
            try
            {
                var parameters = new DynamicParameters();

                parameters.Add(
                    "@Year",
                    request.Year,
                    DbType.String,
                    size: 20);

                parameters.Add(
                    "@Month",
                    request.Month,
                    DbType.String,
                    size: 20);

                return await _ctx.Connection.QueryAsync<EmployeeAttendanceRegisterReportResponseDto>(
                    "Report_HRMS_AttendanceRegister",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion
    }
}