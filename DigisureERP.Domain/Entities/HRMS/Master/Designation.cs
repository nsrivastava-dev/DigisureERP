//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 27 Jun 2026
//============================================================================
namespace DigisureERP.Domain.Entities.HRMS.Master;
public class Designation
{
        public string DgCode { get; set; } = string.Empty;
        public string DgName { get; set; } = string.Empty;
        public byte? DgClass { get; set; }
        public short? DgManpower { get; set; }
        public byte? DgExpMin { get; set; }
        public byte? DgExpIdeal { get; set; }
        public byte? DgExpPref { get; set; }
}