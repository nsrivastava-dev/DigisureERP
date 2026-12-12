using Dapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Activities;
using DigisureERP.Application.Interfaces.HRMS.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Activities;
using DigisureERP.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DigisureERP.Infrastructure.Repositories.HRMS.Activities
{
    public class OvertimeRepository : IOvertimeRepository
    {
        private readonly DapperContext _ctx;
        public OvertimeRepository(DapperContext ctx) => _ctx = ctx;

        public async Task<IEnumerable<Overtime>> GetAllAsync(int DataPeriod)
        => await _ctx.Connection.QueryAsync<Overtime>(
            "[HRMS].[Overtime_GetAll]",
            new { DataPeriod = DataPeriod },
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);

        public async Task<Overtime?> GetByIdAsync(int OtNumber, int DataPeriod)
      => await _ctx.Connection.QueryFirstOrDefaultAsync<Overtime>(
          "[HRMS].[Overtime_GetById]",
          new { OtNumber, DataPeriod = DataPeriod },
          commandType: CommandType.StoredProcedure);

        public async Task<IEnumerable<HRMS_OvertimeEmployeeLookupDto>> GetEmployeeLookupAsync()
            => await _ctx.Connection.QueryAsync<HRMS_OvertimeEmployeeLookupDto>(
                "[HRMS].[Overtime_EmployeeLookup]",
                commandType: CommandType.StoredProcedure);
        public async Task<IEnumerable<HRMS_OvertimeEmployeeLookupDto>> GetApproverLookupAsync()
    => await _ctx.Connection.QueryAsync<HRMS_OvertimeEmployeeLookupDto>(
        "[HRMS].[Overtime_ApproverLookup]",
        commandType: CommandType.StoredProcedure);
        public async Task<CommonResponse> AddAsync(Overtime entity)
        {
            var response = new CommonResponse();
            try
            {
                var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                    "[HRMS].[Overtime_Insert]",
                    entity,
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction);
                if (resData != null)
                {
                    response.Code = resData.Code;
                    response.Success = resData.Success;
                    response.Message = resData.Message;
                }
            }
            catch (Exception ex)
            {
                response.Code = "999";
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<CommonResponse> UpdateAsync(Overtime entity)
        {
            var response = new CommonResponse();
            try
            {
                var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                    "[HRMS].[Overtime_Update]",
                    entity,
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction);
                if (resData != null)
                {
                    response.Code = resData.Code;
                    response.Success = resData.Success;
                    response.Message = resData.Message;
                }
            }
            catch (Exception ex)
            {
                response.Code = "999";
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(int OtNumber,int DataPeriod)
        {
            try
            {
                var pk = System.Text.Json.JsonSerializer.Serialize(new { OtNumber = Convert.ToString(OtNumber) });

                var validationResult = (await _ctx.Connection.QueryAsync<CheckChildRecordsResultDto>(
                    "dbo.CheckChildRecords",
                    new { ParentTableName = "HRMS.OVERTIME", PrimaryKeyValue = pk },
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction)).ToList();
                if (!validationResult.Any())
                {
                    return new List<CheckChildRecordsResultDto>
                    {
                        new CheckChildRecordsResultDto { Success = false, Code = "999", Message = "Unable to validate child records.", CanDelete = false }
                    };
                }

                if (validationResult.First().CanDelete == false)
                {
                    return validationResult;
                }

                var deleteResult = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
                     "[HRMS].[Overtime_Delete]",
                     new { OtNumber, DataPeriod = DataPeriod },
                     commandType: CommandType.StoredProcedure,
                     transaction: _ctx.Transaction);

                return new List<CheckChildRecordsResultDto>
                {
                    new CheckChildRecordsResultDto
                    {
                        Success = deleteResult?.Success,
                        Message = deleteResult?.Message,
                        Code = deleteResult?.Code,
                        CanDelete = true,
                        ParentTable = "HRMS.OVERTIME",
                        PrimaryKeyColumn = "OtNumber",
                        PrimaryKeyValue = pk
                    }
                };
            }
            catch (Exception ex)
            {
                return new List<CheckChildRecordsResultDto>
                {
                    new CheckChildRecordsResultDto { Success = false, Message = ex.Message, Code = "999", CanDelete = false }
                };
            }
        }

        public async Task<int> GetNextNumberAsync(int DataPeriod)
      => await _ctx.Connection.QueryFirstOrDefaultAsync<int>(
          "[HRMS].[Overtime_GetNextNumber]",
          new { DataPeriod = DataPeriod },
          commandType: CommandType.StoredProcedure);

        public async Task<HashSet<string>> GetExistingEmployeeCodesAsync(
          IEnumerable<string> employeeCodes)
        {
            var codes = employeeCodes
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            if (codes.Length == 0)
                return new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            var existing = await _ctx.Connection.QueryAsync<string>(
                @"SELECT E_CODE
              FROM HRMS.EMPLOYEE
              WHERE E_CODE IN @Codes",
                new { Codes = codes });

            return new HashSet<string>(
                existing.Select(x => x.Trim()),
                StringComparer.OrdinalIgnoreCase);
        }

        public async Task<OvertimeImportDbResult> ImportOvertimeAsync(
            List<OvertimeImportDbRow> records,
            int financialYearId)
        {
            if (records.Count == 0)
                return new OvertimeImportDbResult
                {
                    IsSuccess = true,
                    InsertedCount = 0,
                    Message = "No valid records to insert."
                };

            var table = new DataTable();

            table.Columns.Add("OT_EMPLOYEE", typeof(string));
            table.Columns.Add("OT_START_DATE", typeof(DateTime));
            table.Columns.Add("OT_START_TIME", typeof(TimeSpan));
            table.Columns.Add("OT_END_DATE", typeof(DateTime));
            table.Columns.Add("OT_END_TIME", typeof(TimeSpan));
            table.Columns.Add("OT_APPROVER", typeof(string));
            table.Columns.Add("OT_TYPE", typeof(int));

            foreach (var record in records)
            {
                table.Rows.Add(
                    record.EmployeeCode,
                    record.StartDate.Date,
                    record.StartTime,
                    record.EndDate.Date,
                    record.EndTime,
                    record.ApproverCode,
                    record.OvertimeType);
            }

            var parameters = new DynamicParameters();

            parameters.Add(
                "@OvertimeData",
                table.AsTableValuedParameter("HRMS.OVERTIME_IMPORT_TYPE"));

            parameters.Add("@OT_DATAPERIOD", financialYearId);

            return await _ctx.Connection.QuerySingleAsync<OvertimeImportDbResult>(
                "[HRMS].[OVERTIME_IMPORT]",
                parameters,
                commandType: CommandType.StoredProcedure);
        }



    }
}