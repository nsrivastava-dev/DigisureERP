namespace DigisureERP.Application.DTOs.HRMS.Activities
{
    public class HRMS_OvertimeDtos
    {
        public int OtNumber { get; set; }
        public string OtEmployee { get; set; } = string.Empty;
        public DateTime OtStartDate { get; set; }
        public DateTime? OtEndDate { get; set; }
        public decimal? OtDuration { get; set; }
        public string? OtApprover { get; set; }
        public bool? OtCancel { get; set; }
        public int? OtType { get; set; }
        public int? DataPeriod { get; set; }


    }

    public class HRMS_CreateOvertimeDtos
    {
        public int OtNumber { get; set; }
        public string OtEmployee { get; set; } = string.Empty;
        public DateTime OtStartDate { get; set; }
        public DateTime? OtEndDate { get; set; }
        public decimal? OtDuration { get; set; }
        public string? OtApprover { get; set; }
        public bool? OtCancel { get; set; }
        public int? OtType { get; set; }
        public int? OtSlipNo { get; set; }
        public int DataPeriod { get; set; }
    }

    public class HRMS_UpdateOvertimeDtos
    {
        public string OtEmployee { get; set; } = string.Empty;
        public DateTime OtStartDate { get; set; }
        public DateTime? OtEndDate { get; set; }
        public decimal? OtDuration { get; set; }
        public string? OtApprover { get; set; }
        public bool? OtCancel { get; set; }
        public int? OtType { get; set; }
        public int? OtSlipNo { get; set; }
        public int DataPeriod { get; set; }
    }

    public class HRMS_OvertimeExportRow
    {
        public int OtNumber { get; set; }
        public string OtEmployee { get; set; } = string.Empty;
        public DateTime OtStartDate { get; set; }
        public DateTime? OtEndDate { get; set; }
        public decimal? OtDuration { get; set; }
        public string? OtApprover { get; set; }
        public bool? OtCancel { get; set; }
        public int? OtType { get; set; }
        public int? OtSlipNo { get; set; }
        public int DataPeriod { get; set; }
    }

    public class HRMS_OvertimeEmployeeLookupDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }

    public class OvertimeImportRowDto
    {
        public string EmployeeCode { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public DateTime EndDate { get; set; }
        public TimeSpan EndTime { get; set; }
        public string ApproverCode { get; set; } = string.Empty;
        public string OvertimeType { get; set; } = string.Empty;
    }

    public class OvertimeImportDbRow
    {
        public string EmployeeCode { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public DateTime EndDate { get; set; }
        public TimeSpan EndTime { get; set; }
        public string ApproverCode { get; set; } = string.Empty;
        public int OvertimeType { get; set; }
    }

    public class OvertimeImportErrorDto
    {
        public int RowNumber { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public string ApproverCode { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
    }

    public class OvertimeImportResultDto
    {
        public int TotalRows { get; set; }
        public int InsertedCount { get; set; }
        public int InvalidCount { get; set; }
        public int MissingEmployeeCount { get; set; }
        public int MissingApproverCount { get; set; }
        public List<OvertimeImportErrorDto> Errors { get; set; } = new();
    }

    public class OvertimeImportDbResult
    {
        public bool IsSuccess { get; set; }
        public int InsertedCount { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}