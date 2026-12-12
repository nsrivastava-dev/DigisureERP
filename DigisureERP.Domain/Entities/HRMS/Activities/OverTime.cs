namespace DigisureERP.Domain.Entities.HRMS.Activities
{
    public class Overtime
    {
        public int OtNumber { get; set; }
        public string OtEmployee { get; set; } = string.Empty;
        public DateTime OtStartDate { get; set; }
        public DateTime? OtEndDate { get; set; }
        public decimal? OtDuration { get; set; }
        public string? OtApprover { get; set; }
        public bool? OtCancel { get; set; }
        public int? OtType { get; set; }
        public int DataPeriod { get; set; }

    }
}