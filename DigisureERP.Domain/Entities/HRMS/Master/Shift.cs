//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Domain.Entities.HRMS.Master;
public class Shift
{
        public string StCode { get; set; } = string.Empty;
        public string StName { get; set; } = string.Empty;
        public short StStart { get; set; }
        public short StEnd { get; set; }
        public short? StBreakStart { get; set; }
        public short? StBreakEnd { get; set; }
        public bool? StGeneralShift { get; set; }
        public string? StNextShift { get; set; }
        public bool? StBreakApplicable { get; set; }
}