//==============================Domain@Entities===============================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.Domain.Entities.Finance.Master;
public class TransactionType_Finance
{
        public int TtCode { get; set; }
        public string TtName { get; set; } = string.Empty;
        public string TtVchType { get; set; } = string.Empty;
        public bool? TtPymtRecpt { get; set; }
}