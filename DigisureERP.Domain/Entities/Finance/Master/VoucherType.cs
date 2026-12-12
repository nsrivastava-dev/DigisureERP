//==============================Domain@Entities===============================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.Domain.Entities.Finance.Master;
public class VoucherType
{
        public string VtCode { get; set; } = string.Empty;
        public string VtName { get; set; } = string.Empty;
        public int? VtLNumber { get; set; }
        public byte? VtNature { get; set; }
        public bool? VtMonthlyNumber { get; set; }
        public bool? VtDatewiseNumber { get; set; }
}