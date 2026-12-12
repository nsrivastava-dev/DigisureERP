using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Activities;
using DigisureERP.Application.Interfaces.HRMS.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Activities;
using Syncfusion.XlsIO;
using System.Globalization;
using System.Linq;

namespace DigisureERP.Application.Services.HRMS.Activities
{
    public class OvertimeService
    {
        private readonly IOvertimeRepository _repo;
        public OvertimeService(IOvertimeRepository repo) => _repo = repo;

        public async Task<List<HRMS_OvertimeExportRow>> GetExportDataAsync(int DataPeriod)
        {
            var data = await _repo.GetAllAsync(DataPeriod);
            return data.Select(x => new HRMS_OvertimeExportRow
            {
                OtNumber = x.OtNumber,
                OtEmployee = x.OtEmployee,
                OtStartDate = x.OtStartDate,
                OtEndDate = x.OtEndDate,
                OtDuration = x.OtDuration,
                OtApprover = x.OtApprover,
                OtCancel = x.OtCancel,
                OtType = x.OtType,
            }).ToList();
        }

        public async Task<IEnumerable<HRMS_OvertimeDtos>> GetAllAsync(int DataPeriod)
        {
            var res = await _repo.GetAllAsync(DataPeriod);
            return res.Select(MapToDto);
        }

        public async Task<HRMS_OvertimeDtos?> GetByIdAsync(int OtNumber, int DataPeriod)
        {
            var row = await _repo.GetByIdAsync(OtNumber, DataPeriod);
            return row is null ? null : MapToDto(row);
        }

        public async Task<IEnumerable<HRMS_OvertimeEmployeeLookupDto>> GetApproverLookupAsync()
            => await _repo.GetApproverLookupAsync();
        public async Task<IEnumerable<HRMS_OvertimeEmployeeLookupDto>> GetEmployeeLookupAsync()
            => await _repo.GetEmployeeLookupAsync();

        public async Task<CommonResponse> AddAsync(HRMS_CreateOvertimeDtos dto)
        {
            var response = new CommonResponse();
            try
            {
                var entity = new Overtime
                {
                    OtNumber = dto.OtNumber,
                    OtEmployee = dto.OtEmployee,
                    OtStartDate = dto.OtStartDate,
                    OtEndDate = dto.OtEndDate,
                    OtDuration = dto.OtDuration,
                    OtApprover = dto.OtApprover,
                    OtCancel = dto.OtCancel,
                    OtType = dto.OtType,
                    DataPeriod = dto.DataPeriod,
                };
                var resData = await _repo.AddAsync(entity);
                if (resData != null)
                {
                    response = resData;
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

        public async Task<CommonResponse> UpdateAsync(int OtNumber, HRMS_UpdateOvertimeDtos dto)
        {
            var response = new CommonResponse();
            try
            {
                var entity = await _repo.GetByIdAsync(OtNumber, dto.DataPeriod);
                if (entity == null)
                {
                    throw new InvalidOperationException("Overtime not found.");
                }
                entity.DataPeriod = dto.DataPeriod;
                entity.OtEmployee = dto.OtEmployee;
                entity.OtStartDate = dto.OtStartDate;
                entity.OtEndDate = dto.OtEndDate;
                entity.OtDuration = dto.OtDuration;
                entity.OtApprover = dto.OtApprover;
                entity.OtCancel = dto.OtCancel;
                entity.OtType = dto.OtType;

                var resData = await _repo.UpdateAsync(entity);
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

        public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(int OtNumber, int DataPeriod)
        {
            try
            {
                var resData = await _repo.DeleteAsync(OtNumber, DataPeriod);
                if (resData != null && resData.Any())
                {
                    return resData;
                }
                return new List<CheckChildRecordsResultDto>
        {
            new CheckChildRecordsResultDto { Code = "999", Success = false, Message = "No response received from repository.", CanDelete = false }
        };
            }
            catch (Exception ex)
            {
                return new List<CheckChildRecordsResultDto>
        {
            new CheckChildRecordsResultDto { Code = "999", Success = false, Message = ex.Message, CanDelete = false }
        };
            }
        }

        public async Task<int> GetNextNumberAsync(int DataPeriod)
       => await _repo.GetNextNumberAsync(DataPeriod);
        private static HRMS_OvertimeDtos MapToDto(Overtime e) => new()
        {
            OtNumber = e.OtNumber,
            OtEmployee = e.OtEmployee,
            OtStartDate = e.OtStartDate,
            OtEndDate = e.OtEndDate,
            OtDuration = e.OtDuration,
            OtApprover = e.OtApprover,
            OtCancel = e.OtCancel,
            OtType = e.OtType,
            DataPeriod = e.DataPeriod,
        };

        public async Task<OvertimeImportResultDto> ImportAsync(
       Stream stream,
       int financialYearId)
        {
            var result = new OvertimeImportResultDto();

            var parsedRows = new List<(int RowNumber, OvertimeImportRowDto Record)>();

            using var engine = new ExcelEngine();

            var application = engine.Excel;
            application.DefaultVersion = ExcelVersion.Xlsx;

            stream.Position = 0;

            var workbook = application.Workbooks.Open(stream);
            var worksheet = workbook.Worksheets[0];

            // Validate template headers
            for (int col = 1; col <= Headers.Length; col++)
            {
                var actualHeader = worksheet.Range[1, col].Text?.Trim();

                if (!string.Equals(
                    actualHeader,
                    Headers[col - 1],
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        $"Invalid template. Column {col} must be '{Headers[col - 1]}'.");
                }
            }

            int lastRow = worksheet.UsedRange.LastRow;

            // First pass: read and validate row-level fields
            for (int row = 2; row <= lastRow; row++)
            {
                var employeeCode = Convert.ToString(
      worksheet.Range[row, 1].Value2,
      CultureInfo.InvariantCulture)?.Trim() ?? "";

                var approverCode = Convert.ToString(
                    worksheet.Range[row, 6].Value2,
                    CultureInfo.InvariantCulture)?.Trim() ?? "";

                var allCells = Enumerable.Range(1, 7)
                    .Select(col => worksheet.Range[row, col].Text?.Trim() ?? "");

                if (allCells.All(string.IsNullOrWhiteSpace))
                    continue;

                result.TotalRows++;

                var errors = new List<string>();

                var record = new OvertimeImportRowDto
                {
                    EmployeeCode = employeeCode,
                    ApproverCode = approverCode,
                    OvertimeType = worksheet.Range[row, 7].Text?.Trim() ?? ""
                };

                if (string.IsNullOrWhiteSpace(employeeCode))
                    errors.Add("Employee Code is required.");
                else if (employeeCode.Length > 6)
                    errors.Add("Employee Code cannot exceed 6 characters.");

                if (string.IsNullOrWhiteSpace(approverCode))
                    errors.Add("Approver Code is required.");
                else if (approverCode.Length > 6)
                    errors.Add("Approver Code cannot exceed 6 characters.");

                if (!TryReadDate(worksheet.Range[row, 2], out var startDate))
                    errors.Add("Invalid StartDate.");
                else
                    record.StartDate = startDate.Date;

                if (!TryReadTime(worksheet.Range[row, 3], out var startTime))
                    errors.Add("Invalid StartTime.");
                else
                    record.StartTime = startTime;

                if (!TryReadDate(worksheet.Range[row, 4], out var endDate))
                    errors.Add("Invalid EndDate.");
                else
                    record.EndDate = endDate.Date;

                if (!TryReadTime(worksheet.Range[row, 5], out var endTime))
                    errors.Add("Invalid EndTime.");
                else
                    record.EndTime = endTime;

                if (!OvertimeTypes.ContainsKey(record.OvertimeType))
                    errors.Add("Overtime Type must be Extra, Replacement or Holiday.");

                if (errors.Count == 0)
                {
                    var startDateTime = record.StartDate + record.StartTime;
                    var endDateTime = record.EndDate + record.EndTime;

                    if (endDateTime <= startDateTime)
                        errors.Add("End Date-Time must be greater than Start Date-Time.");
                }

                if (errors.Count > 0)
                {
                    AddError(result, row, employeeCode, approverCode, errors);
                    continue;
                }

                parsedRows.Add((row, record));
            }

            // Detect duplicate entries within this uploaded Excel file
            var seenRows = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var uniqueRows = new List<(int RowNumber, OvertimeImportRowDto Record)>();

            foreach (var item in parsedRows)
            {
                var key = string.Join("|",
                    item.Record.EmployeeCode,
                    item.Record.StartDate.ToString("yyyyMMdd"),
                    item.Record.StartTime.ToString(),
                    item.Record.EndDate.ToString("yyyyMMdd"),
                    item.Record.EndTime.ToString(),
                    item.Record.ApproverCode,
                    item.Record.OvertimeType);

                if (!seenRows.Add(key))
                {
                    AddError(
                        result,
                        item.RowNumber,
                        item.Record.EmployeeCode,
                        item.Record.ApproverCode,
                        new List<string> { "Duplicate overtime entry in Excel file." });

                    continue;
                }

                uniqueRows.Add(item);
            }

            // Validate employee and approver codes in one database call
            var allCodes = uniqueRows
                .SelectMany(x => new[]
                {
                x.Record.EmployeeCode,
                x.Record.ApproverCode
                })
                .Distinct(StringComparer.OrdinalIgnoreCase);

            var existingCodes =
                await _repo.GetExistingEmployeeCodesAsync(allCodes);

            var validRecords = new List<OvertimeImportDbRow>();

            foreach (var item in uniqueRows)
            {
                var record = item.Record;
                var errors = new List<string>();

                if (!existingCodes.Contains(record.EmployeeCode))
                {
                    errors.Add("Employee Code does not exist.");
                    result.MissingEmployeeCount++;
                }

                if (!existingCodes.Contains(record.ApproverCode))
                {
                    errors.Add("Approver Code does not exist.");
                    result.MissingApproverCount++;
                }

                if (errors.Count > 0)
                {
                    AddError(
                        result,
                        item.RowNumber,
                        record.EmployeeCode,
                        record.ApproverCode,
                        errors);

                    continue;
                }

                validRecords.Add(new OvertimeImportDbRow
                {
                    EmployeeCode = record.EmployeeCode,
                    StartDate = record.StartDate,
                    StartTime = record.StartTime,
                    EndDate = record.EndDate,
                    EndTime = record.EndTime,
                    ApproverCode = record.ApproverCode,
                    OvertimeType = OvertimeTypes[record.OvertimeType]
                });
            }

            if (validRecords.Count > 0)
            {
                var dbResult = await _repo.ImportOvertimeAsync(
                    validRecords,
                    financialYearId);

                result.InsertedCount = dbResult.InsertedCount;
            }

            result.InvalidCount = result.TotalRows - result.InsertedCount;

            return result;
        }



        #region Helpers
        private static bool TryReadDate(IRange cell, out DateTime date)
        {
            date = default;

            object value = cell.Value2;

            if (value == null)
                return false;

            if (value is double serial)
            {
                try
                {
                    date = DateTime.FromOADate(serial).Date;
                    return true;
                }
                catch
                {
                    return false;
                }
            }

            if (value is DateTime dateValue)
            {
                date = dateValue.Date;
                return true;
            }

            string text = Convert.ToString(
                value,
                CultureInfo.InvariantCulture)?.Trim() ?? "";

            string[] formats =
            {
        "dd-MM-yyyy",
        "d-M-yyyy",
        "dd/MM/yyyy",
        "d/M/yyyy",
        "yyyy-MM-dd",
        "MM-dd-yy"
    };

            return DateTime.TryParseExact(
                text,
                formats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date);
        }

        private static bool TryReadTime(IRange cell, out TimeSpan time)
        {
            time = TimeSpan.Zero;

            object value = cell.Value2;

            if (value == null)
                value = cell.Value;

            // Excel DateTime value
            if (value is DateTime dateTime)
            {
                time = new TimeSpan(dateTime.Hour, dateTime.Minute, 0);
                return true;
            }

            // Excel numeric time serial
            if (value is double || value is float || value is decimal ||
                value is int || value is long)
            {
                try
                {
                    double serial = Convert.ToDouble(
                        value,
                        CultureInfo.InvariantCulture);

                    double fraction = serial - Math.Floor(serial);

                    time = TimeSpan.FromDays(fraction);

                    time = new TimeSpan(
                        time.Hours,
                        time.Minutes,
                        0);

                    return true;
                }
                catch
                {
                    return false;
                }
            }

            // Try reading displayed cell value
            string text = cell.Text?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(text))
                text = Convert.ToString(value, CultureInfo.InvariantCulture)?.Trim() ?? "";

            // Numeric serial represented as string
            if (double.TryParse(
                text,
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out double numericValue))
            {
                try
                {
                    double fraction = numericValue - Math.Floor(numericValue);

                    time = TimeSpan.FromDays(fraction);

                    time = new TimeSpan(
                        time.Hours,
                        time.Minutes,
                        0);

                    return true;
                }
                catch
                {
                    return false;
                }
            }

            // Normal time strings
            string[] formats =
            {
        "H:mm",
        "HH:mm",
        "h:mm tt",
        "hh:mm tt",
        "H:mm:ss",
        "HH:mm:ss"
    };

            if (DateTime.TryParseExact(
                text,
                formats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var parsed))
            {
                time = new TimeSpan(parsed.Hour, parsed.Minute, 0);
                return true;
            }

            return false;
        }

        private static void AddError(
            OvertimeImportResultDto result,
            int rowNumber,
            string employeeCode,
            string approverCode,
            List<string> errors)
        {
            result.Errors.Add(new OvertimeImportErrorDto
            {
                RowNumber = rowNumber,
                EmployeeCode = employeeCode,
                ApproverCode = approverCode,
                ErrorMessage = string.Join(" ", errors)
            });
        }

        private static readonly Dictionary<string, int> OvertimeTypes =
      new(StringComparer.OrdinalIgnoreCase)
      {
          ["Extra"] = 0,
          ["Replacement"] = 1,
          ["Holiday"] = 2
      };

        private static readonly string[] Headers =
        {
        "Employee Code",
        "StartDate",
        "StartTime",
        "EndDate",
        "EndTime",
        "Approver Code",
        "Overtime Type"
    };

        #endregion

    }
}