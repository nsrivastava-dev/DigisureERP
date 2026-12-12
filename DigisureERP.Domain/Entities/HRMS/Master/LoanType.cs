//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Domain.Entities.HRMS.Master;
public class LoanType
{
        public string LtCode { get; set; } = string.Empty;
        public string LtName { get; set; } = string.Empty;
        public decimal LtIntPercent { get; set; }
        public byte LtType { get; set; }
        public string? LtAcCode { get; set; }
        public string? LtSlHead { get; set; }
        public short? LtDedType { get; set; }
        public short? LtSequence { get; set; }
}