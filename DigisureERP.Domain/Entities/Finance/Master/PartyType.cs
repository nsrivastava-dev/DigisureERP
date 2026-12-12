//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.Domain.Entities.Finance.Master;
public class PartyType_Finance
{
        public string PtCode { get; set; } = string.Empty;
        public string PtName { get; set; } = string.Empty;
        public decimal? PtCTds { get; set; }
        public decimal? PtITds { get; set; }
        public decimal? PtCSc { get; set; }
        public decimal? PtISc { get; set; }
        public string? PtTaxDeductionAccount { get; set; }
        public decimal? PtCEc { get; set; }
        public decimal? PtIEc { get; set; }
        public string? PtSection { get; set; }
        public decimal? PtCShEducationCess { get; set; }
        public decimal? PtIShEducationCess { get; set; }
}