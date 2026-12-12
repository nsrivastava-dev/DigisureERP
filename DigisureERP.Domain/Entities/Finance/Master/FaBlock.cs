//==============================Domain@Entities===============================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.Domain.Entities.Finance.Master;
public class FaBlock
{
        public byte FbCode { get; set; }
        public string? FbName { get; set; }
        public decimal? FbRate1 { get; set; }
        public decimal? FbRate2 { get; set; }
        public decimal? FbRate3 { get; set; }
        public decimal? FbRate4 { get; set; }
        public decimal? FbRate5 { get; set; }
}