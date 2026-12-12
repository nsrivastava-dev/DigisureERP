//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Domain.Entities.HRMS.Master;
public class LHeads
{
        public string LhCode { get; set; } = string.Empty;
        public string LhName { get; set; } = string.Empty;
        public bool LhHalfDay { get; set; }
        public bool? LhMarkRest { get; set; }
}