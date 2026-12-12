//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Domain.Entities.HRMS.Master;
public class LeaveCategory
{
        public string LcCode { get; set; } = string.Empty;
        public string LcName { get; set; } = string.Empty;
        public bool? LcSlNotAllow { get; set; }
}