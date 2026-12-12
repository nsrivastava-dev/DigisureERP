//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Domain.Entities.HRMS.Master;
public class Holiday
{
        public DateTime HyDate { get; set; }
        public string HyReason { get; set; } = string.Empty;
        public string? HyNoofdays { get; set; }
        public string? HyGudgetedholiday { get; set; }
}