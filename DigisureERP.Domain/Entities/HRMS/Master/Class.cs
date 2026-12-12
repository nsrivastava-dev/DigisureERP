//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Domain.Entities.HRMS.Master;
public class Class
{
        public string ClCode { get; set; } = string.Empty;
        public string ClName { get; set; } = string.Empty;
        public string? ClSalaryPayableAcCode { get; set; }
        public string? ClSalaryRoundingAcCode { get; set; }
}