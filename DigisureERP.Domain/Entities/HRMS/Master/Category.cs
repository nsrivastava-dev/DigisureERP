//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 27 Jun 2026
//============================================================================
namespace DigisureERP.Domain.Entities.HRMS.Master;
public class Category
{
        public string CCode { get; set; } = string.Empty;
        public string? CName { get; set; }
        public int? CManpower { get; set; }
        public byte? CExpMin { get; set; }
        public byte? CExpIdeal { get; set; }
        public byte? CExpPref { get; set; }
        public bool? CPfLimitFlag { get; set; }
        public bool? CDailyPaid { get; set; }
        public decimal? CDailyPaidRate { get; set; }
        public bool? CNoHolidayOnRest { get; set; }
        public decimal? CPfAmount { get; set; }
        public decimal? CBonusPercent { get; set; }
}